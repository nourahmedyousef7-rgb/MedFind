// Controllers/PatientController.cs  - Nour (Member 2)
// All SQL for the patient screens, alerts, ratings, areas, alternatives linking and R2.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Data;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using static System.Windows.Forms.LinkLabel;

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
            string query = "SELECT P.pharmacy_id, P.name AS pharmacy, A.name AS area, P.address, P.phone, " +
                   "       S.available, S.min_price, S.max_price, S.max_batch_available, R.avg_rating " +
                   "FROM PharmacyAvailability S, Pharmacy P, Area A, PharmacyRating R " +
                   "WHERE S.pharmacy_id = P.pharmacy_id " +
                   "  AND P.area_id = A.area_id " +
                   "  AND P.pharmacy_id = R.pharmacy_id " +
                   "  AND S.medicine_id = @medicine " +
                   "  AND (@area IS NULL OR P.area_id = @area) " +
                   "  AND P.approved = 1 " +
                   "ORDER BY S.min_price";
            return Db.Query(query, Db.P("@medicine", medicineId), Db.P("@area", areaId));
        }

        public DataTable GetAlternatives(int medicineId, int? areaId)
        {
            // First half: alternatives that at least one pharmacy has, counted per medicine
            string query = "SELECT M.medicine_id, M.name, M.strength, M.form, Count(*) AS pharmacies " +
                           "FROM MedicineAlternative X, Medicine M, PharmacyAvailability S, Pharmacy P " +
                           "WHERE X.alternative_id = M.medicine_id " +
                           "  AND S.medicine_id = M.medicine_id " +
                           "  AND S.pharmacy_id = P.pharmacy_id " +
                           "  AND X.medicine_id = @medicine " +
                           "  AND P.approved = 1 " +
                           "  AND (@area IS NULL OR P.area_id = @area) " +
                           "GROUP BY M.medicine_id, M.name, M.strength, M.form " +

                           "UNION " +

                           // Second half: alternatives that no pharmacy has, shown with 0
                           "SELECT M.medicine_id, M.name, M.strength, M.form, 0 " +
                           "FROM MedicineAlternative X, Medicine M " +
                           "WHERE X.alternative_id = M.medicine_id " +
                           "  AND X.medicine_id = @medicine " +
                           "  AND NOT EXISTS (SELECT * " +
                           "                  FROM PharmacyAvailability S, Pharmacy P " +
                           "                  WHERE S.pharmacy_id = P.pharmacy_id " +
                           "                    AND S.Medicine_id = M.medicine_id " +
                           "                    AND P.approved = 1 " +
                           "                    AND (@area IS NULL OR P.area_id = @area)) " +

                           "ORDER BY pharmacies DESC"; //from medicines found in most pharmacies (most available first)

            return Db.Query(query, Db.P("@medicine", medicineId), Db.P("@area", areaId));
        }

        // ---------- Reservations ----------

        // Returns rows affected: 0 = not enough available
        public int Reserve(int pharmacyId, int medicineId, int qty, int? alertId = null)
        {
            string batchSelection =
                "SELECT batch_no, price, expiry_date FROM AvailableStock " +
                "WHERE pharmacy_id = @p AND medicine_id = @m " +
                "AND available >= @q AND expiry_date > GETDATE() " +
                "ORDER BY expiry_date";

            DataTable b = Db.Query(batchSelection, Db.P("@p", pharmacyId), Db.P("@m", medicineId), Db.P("@q", qty));

            if (b.Rows.Count == 0) return 0;

            //batch number of the one with earliest expiry date
            int chosenBatch = (int)b.Rows[0]["batch_no"]; 

            int resId = 0;
            string resInsertion;
            string resIdSelection;
            string leftCountSelection;
            int left;
            string alertUpdate;
            bool ok = Db.InTransaction((con, tx) =>
            {
                //Insert the reservation then read back its ID
                resInsertion = "INSERT INTO Reservation (patient_id, pharmacy_id, medicine_id, batch_no, " +
                     "quantity, deadline) VALUES (@pat, @p, @m, @b, @q, @d)";

                Db.Execute(con, tx, resInsertion,
                    Db.P("@pat", Session.UserId), Db.P("@p", pharmacyId),
                    Db.P("@m", medicineId), Db.P("@b", chosenBatch),
                    Db.P("@q", qty), Db.P("@d", DateTime.Now.AddHours(24)));

                resIdSelection = "SELECT MAX(reservation_id) FROM Reservation " +
                                 "WHERE patient_id = @pat";

                resId = (int)Db.Scalar(con, tx, resIdSelection, Db.P("@pat", Session.UserId));

                //if someone else took the same boxes at the same moment: roll back
                leftCountSelection = "SELECT available FROM AvailableStock " +
                                     "WHERE pharmacy_id = @p AND medicine_id = @m AND batch_no = @b";

                left = (int)Db.Scalar(con, tx, leftCountSelection,
                       Db.P("@p", pharmacyId), Db.P("@m", medicineId), Db.P("@b", chosenBatch));

                if (left < 0) return false;

                //reserving from a notification (if the alert "leads to" this reservation
                if (alertId != null)
                {
                    alertUpdate = "UPDATE AvailabilityAlert SET reservation_id = @r, active = 0 " +
                                  "WHERE alert_id = @a AND patient_id = @pat";

                    Db.Execute(con, tx, alertUpdate, Db.P("@r", resId), Db.P("@a", alertId), Db.P("@pat", Session.UserId));
                }
                return true;
                });

            return ok ? resId : 0;
        }

        public DataTable GetMyReservations()
        {
            string query = "SELECT R.reservation_id, M.name AS medicine, M.strength, P.name AS pharmacy, " +
                           "       R.quantity, R.created_at, R.deadline, R.status " +
                           "FROM Reservation R, Medicine M, Pharmacy P " +
                           "WHERE R.medicine_id = M.medicine_id " +
                           "  AND R.pharmacy_id = P.pharmacy_id " +
                           "  AND R.patient_id = @pat " +
                           "ORDER BY R.created_at DESC";
            return Db.Query(query, Db.P("@pat", Session.UserId));
        }

        public int CancelReservation(int reservationId)
        {
            string query = "UPDATE Reservation SET status = 'Cancelled' " +
                           "WHERE reservation_id = @id AND patient_id = @pat " +
                           "  AND status = 'Active' AND deadline > GETDATE()";
            return Db.Execute(query, Db.P("@id", reservationId), Db.P("@pat", Session.UserId));
        }

        // ---------- Profile ----------

        public DataTable GetProfile()
        {
            string query = "SELECT P.full_name, P.phone, U.area_id " +
                   "FROM Patient P, [User] U " +
                   "WHERE P.user_id = U.user_id AND P.user_id = @pat";
            return Db.Query(query, Db.P("@pat", Session.UserId));
        }

        // Name and phone are in Patient, the area is in [User]: both change together that's why it's a transaction
        public bool UpdateProfile(string fullName, string phone, int areaId)
        {
            return Db.InTransaction((con, tx) =>
            {
                int a = Db.Execute(con, tx,
                    "UPDATE Patient SET full_name = @name, phone = @phone WHERE user_id = @pat",
                    Db.P("@name", fullName), Db.P("@phone", phone), Db.P("@pat", Session.UserId));

                int b = Db.Execute(con, tx,
                    "UPDATE [User] SET area_id = @area WHERE user_id = @pat",
                    Db.P("@area", areaId), Db.P("@pat", Session.UserId));

                return a == 1 && b == 1;      // both rows changed: commit; otherwise roll back
            });
        }

        // ---------- Availability alerts ----------

        public int AddAlert(int medicineId, int areaId)
        {
            string checkActiveAlerts = "SELECT Count(*) FROM AvailabilityAlert " +
                                       "WHERE patient_id = @pat AND medicine_id = @m AND area_id = @a AND active = 1";

            int activeAlerts = (int)Db.Scalar(checkActiveAlerts, Db.P("@pat", Session.UserId), Db.P("@m", medicineId), Db.P("@a", areaId));
            if (activeAlerts > 0) return 0; // if there is already an active alert

            string alertInsertion = "INSERT INTO AvailabilityAlert (patient_id, medicine_id, area_id) " +
                                    "VALUES (@pat, @m, @a)";
            return Db.Execute(alertInsertion, Db.P("@pat", Session.UserId), Db.P("@m", medicineId), Db.P("@a", areaId));
        }

        //get the patient user's active alerts that nothing in their area has yet, newest first
        public DataTable GetMyAlerts()
        {
            string query = "SELECT AL.alert_id, M.name, M.strength, AR.name AS area, AL.created_at " +
                           "FROM AvailabilityAlert AL, Medicine M, Area AR " +
                           "WHERE AL.medicine_id = M.Medicine_id " +
                           "  AND AL.area_id = AR.area_id " +
                           "  AND AL.patient_id = @pat AND AL.active = 1 " +
                           "  AND NOT EXISTS (SELECT * " + // nothing in their area has
                   "                  FROM PharmacyAvailability S, Pharmacy P " +
                   "                  WHERE S.pharmacy_id = P.pharmacy_id " +
                   "                    AND S.medicine_id = AL.medicine_id " +
                   "                    AND P.area_id = AL.area_id " +
                   "                    AND P.approved = 1) " +
                           "ORDER BY AL.created_at DESC";
            return Db.Query(query, Db.P("@pat", Session.UserId));
        }

        //Dismiss or cancell an alert; it stays in the table as history (inactive)
        public int RemoveAlert(int alertId)
        {
            string query = "UPDATE AvailabilityAlert SET active = 0 WHERE alert_id = @id AND patient_id = @pat";
            return Db.Execute(query, Db.P("@id", alertId), Db.P("@pat", Session.UserId));
        }

        // Active alerts whose medicine is now available in that area
        // one row per alert and pharmacy that has it
        public DataTable GetNotifications()
        {
            string query = "SELECT AL.alert_id, M.medicine_id, M.name, M.strength, AR.name AS area, " +
                           "       P.pharmacy_id, P.name AS pharmacy, S.available, " +
                           "       S.min_price, S.max_price, S.max_batch_available " +
                           "FROM AvailabilityAlert AL, Medicine M, Area AR, Pharmacy P, PharmacyAvailability S " +
                           "WHERE AL.medicine_id = M.medicine_id " +
                           "  AND AL.area_id = AR.area_id " +
                           "  AND AL.area_id = P.area_id " +
                           "  AND S.pharmacy_id = P.pharmacy_id " +
                           "  AND S.medicine_id = AL.medicine_id " +
                           "  AND AL.patient_id = @pat AND AL.active = 1 AND P.approved = 1 " +
                           "ORDER BY M.name, S.min_price";
            return Db.Query(query, Db.P("@pat", Session.UserId));
        }

        // Number of alerts currently back in stock (for "Notifications (n)" on the patient menu)
        public int GetNotificationCount()
        {
            string query = "SELECT COUNT(DISTINCT AL.alert_id) " +
                           "FROM AvailabilityAlert AL, Pharmacy P, PharmacyAvailability S " +
                           "WHERE AL.area_id = P.area_id " +
                           "  AND S.pharmacy_id = P.pharmacy_id " +
                           "  AND S.medicine_id = AL.medicine_id " +
                           "  AND AL.patient_id = @pat AND AL.active = 1 AND P.approved = 1";
            return (int)Db.Scalar(query, Db.P("@pat", Session.UserId));
        }

        // ---------- Ratings ----------

        // Collected reservations that have no rating yet
        public DataTable GetReservationsToRate()
        {
            string query = "SELECT R.reservation_id, M.name AS medicine, P.name AS pharmacy " +
                           "FROM Reservation R, Medicine M, Pharmacy P " +
                           "WHERE R.medicine_id = M.medicine_id " +
                           "  AND R.medicine_id = M.medicine_id " +
                           "  AND R.pharmacy_id = P.pharmacy_id " +
                           "  AND R.patient_id = @pat " +
                           "  AND R.status = 'Collected' " +
                           "  AND NOT EXISTS (SELECT * FROM Rating T " +
                                             "WHERE T.reservation_id = R.reservation_id)";
            return Db.Query(query, Db.P("@pat", Session.UserId));
        }

        public int AddRating(int reservationId, int stars, string comment)
        {
            string checkCanBeRated =
                "SELECT COUNT(*) FROM Reservation R " +
                "WHERE R.reservation_id = @id AND R.patient_id = @pat AND R.status = 'Collected' " +
                "  AND NOT EXISTS (SELECT * FROM Rating T WHERE T.reservation_id = R.reservation_id)";

            int allowed = (int)Db.Scalar(checkCanBeRated,
                Db.P("@id", reservationId), Db.P("@pat", Session.UserId));

            if (allowed == 0) return 0;

            string ratingInsertion =
                "INSERT INTO Rating (reservation_id, stars, comment)" +
                "VALUES (@id, @stars, @comment)";

            return Db.Execute(ratingInsertion,
                              Db.P("@id", reservationId), Db.P("@stars", stars), Db.P("@comment", comment));
        }

        // ---------- Areas screen (admin) ----------

        public DataTable GetAreaList()
        {
            string query = "SELECT area_id, name, city FROM Area ORDER BY city, name";
            return Db.Query(query);
        }
        
        public string AddArea(string name, string city) //returned string because there are several failing reasons
        {
            string countDups = "SELECT COUNT(*) FROM Area WHERE name = @nm AND city = @c";
            int dubCount = (int)Db.Scalar(countDups, Db.P("@nm", name), Db.P("@c", city));
            if (dubCount > 0)
                return "This area already exists in " + city + ".";
          
                string add = "INSERT INTO Area (name, city) VALUES (@nm, @c)";
                int rowsaffected = Db.Execute(add, Db.P("@nm", name), Db.P("@c", city));
                if (rowsaffected != 1)
                    return "Couldn't add the area.";
      
            return null;
        }

        public string UpdateArea(int areaId, string name, string city)
        {
            string countDups = "SELECT COUNT(*) FROM Area WHERE name = @nm AND city = @c AND area_id <> @a";
            int dubCount = (int)Db.Scalar(countDups, Db.P("@nm", name), Db.P("@c", city), Db.P("@a", areaId));
            if (dubCount > 0)
                return "Another area already has the same name in " + city + ".";

            string update = "UPDATE Area SET name = @n, city = @c " +
                            "WHERE area_id = @a";
            int rowsaffected = Db.Execute(update, Db.P("@n", name), Db.P("@c", city), Db.P("@a", areaId));
            if (rowsaffected != 1)
                return "Area not found.";

            return null;
        }

        public string DeleteArea(int areaId)
        {
            // an area can't be deleted while users, pharmacies or alerts still point to it
            //SQL constraints already handels that but we do this check so that the admin gets a msg instead of an exception

            int users = (int)Db.Scalar("SELECT COUNT(*) FROM [User] WHERE area_id = @a", Db.P("@a", areaId));
            int pharmacies = (int)Db.Scalar("SELECT COUNT(*) FROM Pharmacy WHERE area_id = @a", Db.P("@a", areaId));
            int alerts = (int)Db.Scalar("SELECT COUNT(*) FROM AvailabilityAlert WHERE area_id = @a", Db.P("@a", areaId));

            if (users + pharmacies + alerts > 0)
                return "This area is in use and hence cannot be deleted.";

            string deletion = "DELETE FROM Area WHERE area_id = @a";
            int rowsaffected = Db.Execute(deletion, Db.P("@a", areaId));
            if (rowsaffected != 1)
                return "Area not found.";

            return null;
        }

        public DataTable GetCities()
        {
            return Db.Query("SELECT DISTINCT city FROM Area ORDER BY city");
        }

        // ---------- Alternatives linking screen (admin) ----------

        // All medicines for the dropdown; "display" is the text the admin sees
        public DataTable GetMedicines()
        {
            string query = "SELECT M.medicine_id, M.name + ' ' + M.strength + ' (' + I.name + ')' AS display " +
                   "FROM Medicine M, ActiveIngredient I " +
                   "WHERE M.ingredient_id = I.ingredient_id " +
                   "ORDER BY M.name";
            return Db.Query(query);
        }

        // Medicines already linked as alternatives to this one (top grid)
        public DataTable GetLinkedAlternatives(int medicineId)
        {
            string query = "SELECT M.medicine_id, M.name, I.name AS ingredient, M.strength, M.form " +
                           "FROM MedicineAlternative X, Medicine M, ActiveIngredient I " +
                           "WHERE X.alternative_id = M.medicine_id " +
                           "AND M.ingredient_id = I.ingredient_id " +
                           "AND X.medicine_id = @m " +
                           "ORDER BY M.name";
            return Db.Query(query, Db.P("@m", medicineId));
        }

        // Medicines with the same ingredient and strength, not itself, not linked yet (bottom grid)
        public DataTable GetPossibleAlternatives(int medicineId)
        {
            string query = "SELECT M.medicine_id, M.name, I.name AS ingredient, M.strength, M.form " +
                           "FROM Medicine M, Medicine B, ActiveIngredient I " +
                           "WHERE B.medicine_id = @m " + // B = the chosen medicine
                           "AND M.ingredient_id = B.ingredient_id " + // same active ingredient
                           "AND M.strength = B.strength " + // same strength
                           "AND M.medicine_id <> B.medicine_id " + // not itself
                           "AND M.ingredient_id = I.ingredient_id " +
                           "AND NOT EXISTS (SELECT * " +
                                             "FROM MedicineAlternative X " +
                                             "WHERE X.medicine_id = @m " +
                                             "AND X.alternative_id = M.medicine_id) " + // not already linked
                           "ORDER BY M.name";
            return Db.Query(query, Db.P("@m", medicineId));
        }

        // Links both directions in one statement; 0 if they were already linked
        public int LinkAlternative(int medicineId, int alternativeId)
        {
            int linkedCount = (int)Db.Scalar("SELECT COUNT(*) FROM MedicineAlternative " +
                                "WHERE medicine_id = @a AND alternative_id = @b",
                                Db.P("@a", medicineId), Db.P("@b", alternativeId));

            if (linkedCount > 0)
                return 0; //no link added since already exists

            //otherwise insert 2 rows (1 for each direction)
            string insert = "INSERT INTO MedicineAlternative (medicine_id, alternative_id) " +
                   "VALUES (@a, @b), (@b, @a)";
            int rows = Db.Execute(insert, Db.P("@a", medicineId), Db.P("@b", alternativeId));
            return rows;

        }

        public int UnlinkAlternative(int medicineId, int alternativeId)
        {
            //delete both directions in one statement
            string delete = "DELETE FROM MedicineAlternative " +
                            "WHERE (medicine_id = @a AND alternative_id = @b) " +
                            "   OR (medicine_id = @b AND alternative_id = @a)";
            int rows = Db.Execute(delete, Db.P("@a", medicineId), Db.P("@b", alternativeId));
            return rows;   // = 2 means unlinked and = 0 means they weren't linked

            //In the form I check > 0 rather than == 2 for Unlink so that if
            //bad data ever left only one direction (rows = 1), that one row
            //still gets removed, and that's a success.
        }

        // ---------- Report R2 ----------

        //       19 Nov 00:00 ─────────── 19 Nov 17:30 ─────────── 20 Nov 00:00
        //    ↑                         ↑                        ↑
        //"<= 19 Nov" stops here    reservation           "< toNext" stops here

        // Top 10 medicines by number of reservations between two dates (both days included)
        public DataTable GetMostReservedMedicines(DateTime from, DateTime to)
        {
            // "to" must include that whole day, so we compare with the start of the next day
            DateTime toNext = to.Date.AddDays(1);

            string query = "SELECT M.name, M.strength, M.form, COUNT(*) AS reservations, SUM(R.quantity) AS units " +
                   "FROM Reservation R, Medicine M " +
                   "WHERE R.medicine_id = M.medicine_id " +
                   "AND R.created_at >= @from AND R.created_at < @toNext " +
                   "GROUP BY M.name, M.strength, M.form " +
                   "ORDER BY COUNT(*) DESC";
            DataTable t = Db.Query(query, Db.P("@from", from.Date), Db.P("@toNext", toNext));

            // keep only the first 10 rows
            while (t.Rows.Count > 10)
                t.Rows.RemoveAt(10); //deletes the row at position 10 which is the 11th row

            return t;
        }
    }
}
