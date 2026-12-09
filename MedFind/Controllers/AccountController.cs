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
            return Db.Query("SELECT ingredient_id, name FROM ActiveIngredient ORDER BY name");
        }

        public bool AddIngredient(string name)
        {
            int n = (int)Db.Scalar(
                "SELECT COUNT(*) FROM ActiveIngredient WHERE name = @n", Db.P("@n", name));
            if (n > 0)
                return false;
            Db.Execute("INSERT INTO ActiveIngredient (name) VALUES (@n)", Db.P("@n", name));
            return true;
        }

        public DataTable GetCatalog(string search)
        {
            return Db.Query(
                "SELECT M.medicine_id AS id, M.name, I.name AS ingredient, M.strength, M.form," +
                 "M.requires_prescription, M.in_shortage, M.reorder_level " +
                 "FROM Medicine M, ActiveIngredient I " +
                 "WHERE M.ingredient_id = I.ingredient_id AND M.name LIKE @s " +
                 "ORDER BY M.name",
                 Db.P("@s", "%" + search + "%"));
        }

        public int AddMedicine(string name, int ingredientId, string strength,
                               string form, bool r,bool shortage, int reorder)
        {
            return Db.Execute(
                "INSERT INTO MEDICINE(name,ingredient_id,strength,form,requires_prescription," +
                "in_shortage,reorder_level) " +
                "VALUES(@n,@i,@s,@f,@r,@sh,@ro)",
                Db.P("@n", name), Db.P("@i", ingredientId), Db.P("@s", strength),
                Db.P("@f", form), Db.P("@r", r), Db.P("@sh", shortage), Db.P("@ro", reorder));
        }

        public int UpdateMedicine(int medicineId, string name, int ingredientId,
                                  string strength, string form, bool r, bool shortage, int reorder)
        {
            return Db.Execute(
               "UPDATE Medicine SET name = @n, ingredient_id = @i, strength = @s, form = @f, " +
               "requires_prescription = @rx, in_shortage = @sh, reorder_level = @r " +
               "WHERE medicine_id = @id",
               Db.P("@n", name), Db.P("@i", ingredientId), Db.P("@s", strength),
               Db.P("@f", form), Db.P("@rx", r), Db.P("@sh", shortage),
               Db.P("@r", reorder), Db.P("@id", medicineId));
        }

        public int DeleteMedicine(int medicineId)
        {
            return Db.Execute("DELETE FROM Medicine WHERE medicine_id = @id", Db.P("@id", medicineId));
        }

        // Medicines in shortage with how many pharmacies still have them
        public DataTable GetShortageList()
        {
            return Db.Query("SELECT M.name AS medicine, M.strength, COUNT(*) AS pharmacies " +
                            "FROM Medicine M, PharmacyAvailability S, Pharmacy P " +
                            "WHERE M.in_shortage = 1 AND M.medicine_id = S.medicine_id " +
                            "AND S.pharmacy_id = P.pharmacy_id AND P.approved = 1 " +
                            "GROUP BY M.medicine_id,M.name,M.strength " +
                            "UNION " +
                            "SELECT M.name, M.strength, 0 " +
                            "FROM Medicine M " +
                            "WHERE M.in_shortage = 1 AND NOT EXISTS (" +
                            "SELECT * FROM PharmacyAvailability S, Pharmacy P " +
                            "WHERE S.medicine_id = M.medicine_id AND S.pharmacy_id = P.pharmacy_id AND P.approved = 1) " +
                            "ORDER BY pharmacies,medicine");
        }

        // ---------- Approvals ----------

        public DataTable GetPendingPharmacies()
        {
            return Db.Query(
                "SELECT P.pharmacy_id AS id, P.name, P.address, A.name AS area, P.phone " +
                "FROM Pharmacy P, Area A " +
                "WHERE P.area_id = A.area_id AND P.approved = 0 " +
                "ORDER BY P.name");
        }

        public DataTable GetPendingDistributors()
        {
            return Db.Query(
                "SELECT D.user_id AS id, D.company_name, U.username, D.phone " +
                "FROM Distributor D, [User] U " +
                "WHERE D.user_id = U.user_id AND D.approved = 0 " +
                "ORDER BY D.company_name");
        }

        public DataTable GetPendingPharmacists()
        {
            return Db.Query(
                "SELECT S.user_id AS id, S.full_name, U.username, P.name AS pharmacy, A.name AS area " +
                "FROM Pharmacist S, [User] U, Pharmacy P, Area A " +
                "WHERE S.user_id = U.user_id AND S.pharmacy_id = P.pharmacy_id " +
                "AND P.area_id = A.area_id AND S.approved = 0 " +
                "ORDER BY S.full_name");
        }

        // approved: 1 = approve, 2 = reject
        public int SetPharmacyApproval(int pharmacyId, int approved)
        {
            return Db.Execute(
                "UPDATE Pharmacy SET approved = @a WHERE pharmacy_id = @id AND approved = 0",
                Db.P("@a", approved), Db.P("@id", pharmacyId));
        }

        public int SetDistributorApproval(int distributorId, int approved)
        {
            return Db.Execute(
                "UPDATE Distributor SET approved = @a WHERE user_id = @id AND approved = 0",
                Db.P("@a", approved), Db.P("@id", distributorId));
        }

        public int SetPharmacistApproval(int pharmacistId, int approved)
        {
            return Db.Execute(
                "UPDATE Pharmacist SET approved = @a WHERE user_id = @id AND approved = 0",
                Db.P("@a", approved), Db.P("@id", pharmacistId));
        }
        // ---------- User management ----------

        public DataTable GetUsersByRole()
        {
            return Db.Query(
               "SELECT U.user_id AS id, U.username, U.role, A.name AS area, U.active " +
               "FROM [User] U, Area A " +
               "WHERE U.area_id = A.area_id " +
               "UNION " +
               "SELECT U.user_id, U.username, U.role, NULL, U.active " +
               "FROM [User] U " +
               "WHERE U.area_id IS NULL " +
               "ORDER BY role, username");
        }

        public int CreateAdmin(string username, string password)
        {
            int taken = (int)Db.Scalar(
                "SELECT COUNT(*) FROM [User] WHERE username = @u", Db.P("@u", username));
            if (taken > 0) 
                return 0;

            return Db.Execute(
                "INSERT INTO [User] (username, password_hash, role) VALUES (@u, @h, 'Admin')",
                Db.P("@u", username), Db.P("@h", PasswordHasher.Hash(password)));
        }

        // Not allowed on the logged-in admin
        public int SetUserActive(int userId, bool active)
        {
            if (userId == Session.UserId)
                return 0;
            return Db.Execute(
                "UPDATE [User] SET active = @a WHERE user_id = @id", Db.P("@a", active), Db.P("@id", userId));
        }
    }
}
