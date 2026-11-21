// Data/Session.cs  - Kareem (Member 1)
// Who is logged in: filled at login, cleared at logout
namespace MedFind
{
    public static class Session
    {
        public static int UserId;
        public static string Username = "";
        public static string Role = "Guest";     // Guest, Patient, Pharmacist, Distributor, Admin
        public static int? AreaId;
        public static int? PharmacyId;           // pharmacists only

        public static bool IsGuest => Role == "Guest";

        public static void Clear()
        {
            UserId = 0; Username = ""; Role = "Guest"; AreaId = null; PharmacyId = null;
        }
    }
}
