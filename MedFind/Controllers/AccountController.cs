// Controllers/AccountController.cs  - Kareem (Member 1)
// All SQL for login, sign up, accounts and admin screens.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Data;
using System.Data.SqlClient;

namespace MedFind
{
    public class AccountController
    {
        // ---------- Login and accounts ----------

        // Fills Session on success; returns an error message, or null if OK
        public string Login(string username, string password)
        {
            DataTable t = Db.Query("SELECT user_id, password_hash, role, area_id, active " +
                "FROM [User] " +  
                "WHERE username = @username", Db.P("@username", username));

            if (t.Rows.Count == 0 || !PasswordHasher.Verify(password, (string)t.Rows[0]["password_hash"]))
                return "Wrong Username or Password.";

            DataRow row = t.Rows[0];
            if ((bool)row["active"] == false)
                return "This account has been deactivated";

            int userId = (int)row["user_id"];
            string role = (string)row["role"];
            int? pharmacyId = null;

            if (role == "Pharmacist")
            {
                DataTable p = Db.Query("SELECT pharmacy_id, approved FROM Pharmacist WHERE user_id = @id", Db.P("@id", userId));
                if (p.Rows.Count == 0)
                    return "Wrong Username or Password.";
                int userApproved = (int)p.Rows[0]["approved"];
                int phID = (int)p.Rows[0]["pharmacy_id"];

                object pa = Db.Scalar("SELECT approved FROM Pharmacy WHERE pharmacy_id = @id", Db.P("@id", phID));
                if (pa == null)
                    return "Wrong Username or Password.";
                if (userApproved == 2 || (int)pa == 2)
                    return "Your registration was rejected.";
                if (userApproved != 1 || (int)pa != 1)
                    return "Waiting for admin approval.";
                pharmacyId = phID;
            }
            else if(role == "Distributor")
            {
                object a = Db.Scalar("SELECT approved FROM Distributor WHERE user_id = @id", Db.P("@id", userId));
                if (a == null) return "Wrong Username or Password.";
                if ((int)a == 2) return "Your registration was rejected.";
                if ((int)a != 1) return "Waiting for admin approval.";
            }
            Session.UserId = userId;
            Session.Username = username;
            Session.Role = role;
            Session.AreaId = row["area_id"] == DBNull.Value ? (int?)null : (int)row["area_id"];
            Session.PharmacyId = pharmacyId;
            return null;
        }

        bool UsernameTaken(string username)
        {
            return (int)Db.Scalar("SELECT COUNT(*) FROM [User] WHERE username = @u", Db.P("@u", username)) > 0;
        }
        public void Logout()
        {
            throw new NotImplementedException();
        }

        public string ChangePassword(string oldPassword, string newPassword)
        {
            if (Session.IsGuest)
                return "Log in first.";
            object stored = Db.Scalar("SELECT password_hash FROM [User] WHERE user_id = @u", Db.P("@u", Session.UserId));
            if(stored == null)
            {
                return "Your account couldn't be found. Log in again.";
            }
            if (!PasswordHasher.Verify(oldPassword, (string)stored))
                return "Your current Password is wrong";
            int changed = Db.Execute("UPDATE [USER] SET password_hash = @hash WHERE user_id = @id", Db.P("@hash", PasswordHasher.Hash(newPassword)), Db.P("@id", Session.UserId));
            if (changed == 0)
                return "Your passqword couldn't be changed.";
            return null;
        }

        // ---------- Sign up (transaction) ----------

        public DataTable GetAreas()
        {
            return Db.Query("SELECT area_id, name FROM Area ORDER BY name");
        }

        public DataTable GetApprovedPharmacies()
        {
            DataTable p = Db.Query(
                "SELECT pharmacy_id, name, area_id FROM Pharmacy WHERE approved = 1 ORDER BY name");
            DataTable a = Db.Query("SELECT area_id, name FROM Area");
            p.Columns.Add("label", typeof(string));
            foreach (DataRow r in p.Rows)
                foreach (DataRow ar in a.Rows)
                    if ((int)ar["area_id"] == (int)r["area_id"])
                        r["label"] = r["name"] + " - " + ar["name"];
            return p;
        }
        public string SignUpPatient(string username, string password, int areaId,
                                  string fullName, string phone)
        {
            if (UsernameTaken(username))
                return "This username is already taken.";
            string hash = PasswordHasher.Hash(password);
            bool ok = Db.InTransaction(delegate (SqlConnection con, SqlTransaction tx)
            {
                Db.Execute(con, tx,
                    "INSERT INTO [User] (username,password_hash,role,area_id)" +
                    "VALUES (@u, @h, 'Patient', @a)",
                    Db.P("@u", username), Db.P("@h", hash), Db.P("@a", areaId));
                int id = (int)Db.Scalar(con, tx,
                    "SELECT user_id FROM [User] WHERE username = @u", Db.P("@u", username));
                Db.Execute(con, tx,
                    "INSERT INTO Patient (user_id, full_name, phone) VALUES (@id, @n, @p)",
                    Db.P("@id", id), Db.P("@n", fullName),
                    Db.P("@p", phone == "" ? null : phone));
                return true;
            });
            return ok ? null : "Sign up failed. Please try again.";
        }

        public string SignUpPharmacistNew(string username, string password, string fullName,string pharmacyName, string address, int areaId, string phone, string hours)
        {

            if (UsernameTaken(username)) return "This username is already taken.";
            string hash = PasswordHasher.Hash(password);

            bool ok = Db.InTransaction(delegate (SqlConnection con, SqlTransaction tx)
            {
                Db.Execute(con, tx,
                    "INSERT INTO Pharmacy (name, address, area_id, phone, opening_hours) " +
                    "VALUES (@n, @ad, @a, @p, @h)",
                    Db.P("@n", pharmacyName), Db.P("@ad", address), Db.P("@a", areaId),
                    Db.P("@p", phone == "" ? null : phone),
                    Db.P("@h", hours == "" ? null : hours));
                int phId = (int)Db.Scalar(con, tx, "SELECT MAX(pharmacy_id) FROM Pharmacy");

                Db.Execute(con, tx,
                    "INSERT INTO [User] (username, password_hash, role) VALUES (@u, @h, 'Pharmacist')",
                    Db.P("@u", username), Db.P("@h", hash));
                int id = (int)Db.Scalar(con, tx,
                    "SELECT user_id FROM [User] WHERE username = @u", Db.P("@u", username));
                Db.Execute(con, tx,
                    "INSERT INTO Pharmacist (user_id, full_name, pharmacy_id) VALUES (@id, @n, @p)",
                    Db.P("@id", id), Db.P("@n", fullName), Db.P("@p", phId));
                return true;
            });
            return ok ? null : "Sign up failed. Please try again.";
        }

        public string SignUpPharmacistJoin(string username, string password, string fullName, int pharmacyId)
        {
            if (UsernameTaken(username)) return "This username is already taken.";
            string hash = PasswordHasher.Hash(password);

            bool ok = Db.InTransaction(delegate (SqlConnection con, SqlTransaction tx)
            {
                Db.Execute(con, tx,
                    "INSERT INTO [User] (username, password_hash, role) VALUES (@u, @h, 'Pharmacist')",
                    Db.P("@u", username), Db.P("@h", hash));
                int id = (int)Db.Scalar(con, tx,
                    "SELECT user_id FROM [User] WHERE username = @u", Db.P("@u", username));
                Db.Execute(con, tx,   // approved defaults to 0 (pending)
                    "INSERT INTO Pharmacist (user_id, full_name, pharmacy_id) VALUES (@id, @n, @p)",
                    Db.P("@id", id), Db.P("@n", fullName), Db.P("@p", pharmacyId));
                return true;
            });
            return ok ? null : "Sign up failed. Please try again.";
        }
        public string SignUpDistributor(string username, string password,
                                      string companyName, string phone)
        {
            if (UsernameTaken(username)) return "This username is already taken.";
            string hash = PasswordHasher.Hash(password);

            bool ok = Db.InTransaction(delegate (SqlConnection con, SqlTransaction tx)
            {
                Db.Execute(con, tx,
                    "INSERT INTO [User] (username, password_hash, role) VALUES (@u, @h, 'Distributor')",
                    Db.P("@u", username), Db.P("@h", hash));
                int id = (int)Db.Scalar(con, tx,
                    "SELECT user_id FROM [User] WHERE username = @u", Db.P("@u", username));
                Db.Execute(con, tx,   // approved defaults to 0 (pending)
                    "INSERT INTO Distributor (user_id, company_name, phone) VALUES (@id, @c, @p)",
                    Db.P("@id", id), Db.P("@c", companyName),
                    Db.P("@p", phone == "" ? null : phone));
                return true;
            });
            return ok ? null : "Sign up failed. Please try again.";
        }

        // ---------- Catalog ----------

        public DataTable GetIngredients()
        {
            throw new NotImplementedException();
        }

        public int AddIngredient(string name)
        {
            throw new NotImplementedException();
        }

        public DataTable GetCatalog()
        {
            throw new NotImplementedException();
        }

        public int AddMedicine(string name, int ingredientId, string strength,
                               string form, bool requiresPrescription)
        {
            throw new NotImplementedException();
        }

        public int UpdateMedicine(int medicineId, string name, int ingredientId,
                                  string strength, string form, bool requiresPrescription)
        {
            throw new NotImplementedException();
        }

        public int DeleteMedicine(int medicineId)
        {
            throw new NotImplementedException();
        }

        public int SetShortage(int medicineId, bool inShortage)
        {
            throw new NotImplementedException();
        }

        // Medicines in shortage with how many pharmacies still have them
        public DataTable GetShortageList()
        {
            throw new NotImplementedException();
        }

        // ---------- Approvals ----------

        public DataTable GetPendingPharmacies()
        {
            throw new NotImplementedException();
        }

        public DataTable GetPendingDistributors()
        {
            throw new NotImplementedException();
        }

        // approved: 1 = approve, 2 = reject
        public int SetPharmacyApproval(int pharmacyId, int approved)
        {
            throw new NotImplementedException();
        }

        public int SetDistributorApproval(int distributorId, int approved)
        {
            throw new NotImplementedException();
        }

        // ---------- User management ----------

        public DataTable GetUsersByRole(string role)
        {
            throw new NotImplementedException();
        }

        public bool CreateAdmin(string username, string password)
        {
            throw new NotImplementedException();
        }

        // Not allowed on the logged-in admin
        public int SetUserActive(int userId, bool active)
        {
            throw new NotImplementedException();
        }
    }
}
