// Controllers/PatientController.cs  - Nour (Member 2)
// All SQL for the patient screens, alerts, ratings, areas, alternatives linking and R2.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Data;

namespace MedFind
{
    public class PatientController
    {
        // ---------- Search and stock (guest and patient) ----------

        public DataTable GetAreas()
        {
            throw new NotImplementedException();
        }

        // Search by brand or active ingredient; areaId null = all areas
        public DataTable SearchMedicine(string text, int? areaId)
        {
            throw new NotImplementedException();
        }

        // Pharmacies that have this medicine available
        public DataTable GetStockForMedicine(int medicineId, int? areaId)
        {
            throw new NotImplementedException();
        }

        public DataTable GetAlternatives(int medicineId)
        {
            throw new NotImplementedException();
        }

        // ---------- Reservations ----------

        // Returns rows affected: 0 = not enough available
        public int Reserve(int pharmacyId, int medicineId, int quantity)
        {
            throw new NotImplementedException();
        }

        public DataTable GetMyReservations()
        {
            throw new NotImplementedException();
        }

        public int CancelReservation(int reservationId)
        {
            throw new NotImplementedException();
        }

        // ---------- Profile ----------

        public DataTable GetProfile()
        {
            throw new NotImplementedException();
        }

        public int UpdateProfile(string fullName, string phone, int? areaId)
        {
            throw new NotImplementedException();
        }

        // ---------- Availability alerts ----------

        public int AddAlert(int medicineId, int areaId)
        {
            throw new NotImplementedException();
        }

        public DataTable GetMyAlerts()
        {
            throw new NotImplementedException();
        }

        public int RemoveAlert(int alertId)
        {
            throw new NotImplementedException();
        }

        // Active alerts whose medicine is now available in that area
        public DataTable GetNotifications()
        {
            throw new NotImplementedException();
        }

        // ---------- Ratings ----------

        // Collected reservations that have no rating yet
        public DataTable GetReservationsToRate()
        {
            throw new NotImplementedException();
        }

        public int AddRating(int reservationId, int stars, string comment)
        {
            throw new NotImplementedException();
        }

        // ---------- Areas screen (admin) ----------

        public int AddArea(string name, string city)
        {
            throw new NotImplementedException();
        }

        public int UpdateArea(int areaId, string name, string city)
        {
            throw new NotImplementedException();
        }

        public int DeleteArea(int areaId)
        {
            throw new NotImplementedException();
        }

        // ---------- Alternatives linking screen (admin) ----------

        public DataTable GetMedicines()
        {
            throw new NotImplementedException();
        }

        // Medicines with the same ingredient and strength, not yet linked
        public DataTable GetPossibleAlternatives(int medicineId)
        {
            throw new NotImplementedException();
        }

        public int LinkAlternative(int medicineId, int alternativeId)
        {
            throw new NotImplementedException();
        }

        public int UnlinkAlternative(int medicineId, int alternativeId)
        {
            throw new NotImplementedException();
        }

        // ---------- Report R2 ----------

        public DataTable GetMostReservedMedicines()
        {
            throw new NotImplementedException();
        }
    }
}
