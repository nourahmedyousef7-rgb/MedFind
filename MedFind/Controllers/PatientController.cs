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
            string query = "SELECT area_id, name, city FROM Area ORDER BY name";
            return Db.Query(query);
        }

        // Search by brand or active ingredient; areaId null = all areas
        public DataTable SearchMedicine(string text)
        {
            string query = "SELECT m.medicine_id, m.name, i.name AS ingredient, m.strength, m.form," +
                           "       m.requires_prescription, m.in_shortage " +
                           "FROM Medicine m, ActiveIngredient i " +
                           "WHERE m.ingredient_id = i.ingredient_id " +
                           "AND (m.name LIKE '%' + @text + '%' OR i.name LIKE '%' + @text + '%' )" +
                           "ORDER BY m.name";
            return Db.Query(query, Db.P("@text", text));
        }

        // Pharmacies that have this medicine available
        public DataTable GetStockForMedicine(int medicineId, int? areaId)
        {
            string query = "SELECT p.pharmacy_id, p.name AS pharmacy, a.name AS area, p.address, p.phone, " +
                   "       s.available, s.price, " +
                   "       (SELECT ROUND(AVG(rt.stars * 1.0), 1) " +
                   "        FROM Rating rt, Reservation r " +
                   "        WHERE rt.reservation_id = r.reservation_id " +
                   "          AND r.pharmacy_id = p.pharmacy_id) AS avg_rating " +
                   "FROM AvailableStock s, Pharmacy p, Area a " +
                   "WHERE s.pharmacy_id = p.pharmacy_id " +
                   "  AND p.area_id = a.area_id " +
                   "  AND s.medicine_id = @medicine " +
                   "  AND (@area IS NULL OR p.area_id = @area) " +
                   "  AND p.approved = 1 " +
                   "  AND s.available > 0 " +
                   "  AND s.expiry_date > CAST(SYSDATETIME() AS DATE) " +
                   "ORDER BY s.price";
            return Db.Query(query, Db.P("@medicine", medicineId), Db.P("@area", areaId));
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
