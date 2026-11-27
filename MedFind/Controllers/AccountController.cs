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
            DataTable t = Db.Query("SELECT user_id,password_hash,role,area_id,active FROM User" + "WHERE username = ")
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
