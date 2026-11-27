// Controllers/AccountController.cs  - Kareem (Member 1)
// All SQL for login, sign up, accounts and admin screens.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Data;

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

        public void Logout()
        {
            throw new NotImplementedException();
        }

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        // ---------- Sign up (transaction) ----------

        public bool SignUpPatient(string username, string password, int areaId,
                                  string fullName, string phone)
        {
            throw new NotImplementedException();
        }

        public bool SignUpPharmacist(string username, string password, int areaId,
                                     string fullName, string pharmacyName,
                                     string address, string phone, string openingHours)
        {
            throw new NotImplementedException();
        }

        public bool SignUpDistributor(string username, string password, int areaId,
                                      string companyName, string phone)
        {
            throw new NotImplementedException();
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
