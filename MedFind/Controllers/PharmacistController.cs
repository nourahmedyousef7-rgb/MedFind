// Controllers/PharmacistController.cs  - Mohamed (Member 3)
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Collections.Generic;
using System.Data;

namespace MedFind
{
    public class ReceivedItem
    {
        public int MedicineId;
        public decimal Price;
        public DateTime Expiry;
    }
    public class PharmacistController
    {
        // helper functions
        DataTable GetLowStock()
        {
            return Db.Query(
                "SELECT M.name AS medicine, SUM(B.quantity) AS total, M.reorder_level " +
                "FROM BatchStock B, Medicine M " +
                "WHERE B.medicine_id = M.medicine_id AND B.pharmacy_id = @p " +
                "GROUP BY M.name, M.reorder_level " +
                "HAVING SUM(B.quantity) < M.reorder_level " +
                "ORDER BY M.name",
                Db.P("@p", PharmacyId));
        }

        DataTable GetExpiringBatches()
        {
            DataTable t = Db.Query(
                "SELECT M.name AS medicine, B.batch_no, B.quantity, B.expiry_date " +
                "FROM BatchStock B, Medicine M " +
                "WHERE B.medicine_id = M.medicine_id AND B.pharmacy_id = @p " +
                "AND B.quantity > 0 AND B.expiry_date <= @limit " +
                "ORDER BY B.expiry_date",
                Db.P("@p", PharmacyId), Db.P("@limit", DateTime.Now.AddDays(30)));
            t.Columns.Add("batch", typeof(string));
            t.Columns.Add("status", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                r["batch"] = "Batch " + r["batch_no"];
                DateTime e = (DateTime)r["expiry_date"];
                if (e <= DateTime.Now) r["status"] = "Expired";
                else r["status"] = "Expires in " + (int)Math.Ceiling((e - DateTime.Now).TotalDays) + " days";
            }
            return t;
        }



        // ---------- Stock ----------
        int PharmacyId { get { return Session.PharmacyId ?? 0; } }

        // Includes a reserved column (active reservations)
        public DataTable GetMyStock()
        {
            DataTable t = Db.Query(
                            "SELECT A.medicine_id, M.name AS medicine, A.batch_no, A.quantity, " +
                            "A.available, A.price, A.expiry_date " +
                            "FROM AvailableStock A, Medicine M " +
                            "WHERE A.medicine_id = M.medicine_id AND A.pharmacy_id = @p " +
                            "ORDER BY M.name, A.batch_no",
                            Db.P("@p", PharmacyId));

            t.Columns.Add("batch", typeof(string));
            t.Columns.Add("reserved", typeof(int));
            t.Columns.Add("status", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                r["batch"] = "Batch " + r["batch_no"];
                // boxes held by active reservations = quantity - available
                r["reserved"] = Convert.ToInt32(r["quantity"]) - Convert.ToInt32(r["available"]);
                DateTime e = (DateTime)r["expiry_date"];
                if (e <= DateTime.Now) r["status"] = "Expired";
                else if (e <= DateTime.Now.AddDays(30)) r["status"] = "Expires soon";
                else r["status"] = "";
            }
            return t;
        }

        // gets a list of all medicine offered
        public DataTable GetMedicines()
        {
            DataTable t = Db.Query(
                 "SELECT medicine_id, name, strength, form FROM Medicine ORDER BY name");
            t.Columns.Add("display", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                string s = r["name"].ToString();
                string extra = (r["strength"].ToString() + " " + r["form"].ToString()).Trim();
                r["display"] = extra == "" ? s : s + " (" + extra + ")";
            }
            return t;
        }

        public bool AddStock(int medicineId, int quantity, decimal price,
                            DateTime expiryDate, int minQty)
        {
            // constraints added that the new medicine must fulfill
            if (quantity <= 0 || price < 0 || expiryDate.Date <= DateTime.Today) return false;
            return Db.InTransaction((con, tx) =>
            {
                object last = Db.Scalar(con, tx,
                    "SELECT MAX(batch_no) FROM BatchStock " +
                    "WHERE pharmacy_id = @p AND medicine_id = @m",
                    Db.P("@p", PharmacyId), Db.P("@m", medicineId));
                int next = (last == null || last == DBNull.Value) ? 1 : Convert.ToInt32(last) + 1;
                int n = Db.Execute(con, tx,
                    "INSERT INTO BatchStock (pharmacy_id, medicine_id, batch_no, quantity, price, expiry_date) " +
                    "VALUES (@p, @m, @b, @q, @pr, @e)",
                    Db.P("@p", PharmacyId), Db.P("@m", medicineId), Db.P("@b", next),
                    Db.P("@q", quantity), Db.P("@pr", price), Db.P("@e", expiryDate.Date));
                return n == 1;
            });
        }

        public int UpdateStock(int medicineId, int batchNo, int quantity, decimal price,
                               DateTime expiryDate, int minQty)
        {
            if (quantity < 0 || price < 0) return 0;
            DataTable t = Db.Query(
                "SELECT quantity, available FROM AvailableStock " +
                "WHERE pharmacy_id = @p AND medicine_id = @m AND batch_no = @b",
                Db.P("@p", PharmacyId), Db.P("@m", medicineId), Db.P("@b", batchNo));
            if (t.Rows.Count == 0) return 0;
            int reserved = Convert.ToInt32(t.Rows[0]["quantity"]) - Convert.ToInt32(t.Rows[0]["available"]);
            if (quantity < reserved) return -1;
            int n = Db.Execute(
                "UPDATE BatchStock SET quantity = @q, price = @pr, expiry_date = @e " +
                "WHERE pharmacy_id = @p AND medicine_id = @m AND batch_no = @b",
                Db.P("@q", quantity), Db.P("@pr", price), Db.P("@e", expiryDate.Date),
                Db.P("@p", PharmacyId), Db.P("@m", medicineId), Db.P("@b", batchNo));
            return n == 1 ? 1 : 0;
        }

        // Low stock or expiry within 30 days
        public DataTable GetWarnings()
        {
            DataTable w = new DataTable();
            w.Columns.Add("medicine", typeof(string));
            w.Columns.Add("warning", typeof(string));
            w.Columns.Add("details", typeof(string));

            foreach (DataRow r in GetLowStock().Rows)
                w.Rows.Add(r["medicine"].ToString(), "Below reorder level",
                           "In stock: " + r["total"] + ", reorder level: " + r["reorder_level"]);

            foreach (DataRow r in GetExpiringBatches().Rows)
                w.Rows.Add(r["medicine"].ToString(), r["status"].ToString(),
                           r["batch"] + ": " + r["quantity"] + " box(es), expiry " +
                           ((DateTime)r["expiry_date"]).ToString("dd/MM/yyyy"));
            return w;
        }

        // ---------- Reservations ----------

        public DataTable GetActiveReservations()
        {
            DataTable t = Db.Query(
                "SELECT R.reservation_id, R.medicine_id, P.full_name AS patient, P.phone, M.name AS medicine, " +
                "M.requires_prescription, R.batch_no, R.quantity, R.created_at, R.deadline, R.status " +
                "FROM Reservation R, Patient P, Medicine M " +
                "WHERE R.patient_id = P.user_id AND R.medicine_id = M.medicine_id " +
                "AND R.pharmacy_id = @p " +
                "AND R.status = 'Active' AND R.deadline > GETDATE() " +
                "ORDER BY R.deadline",
                Db.P("@p", PharmacyId));
            t.Columns.Add("batch", typeof(string));
            t.Columns.Add("note", typeof(string));
            t.Columns.Add("shown_status", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                r["batch"] = "Batch " + r["batch_no"];
                r["note"] = (bool)r["requires_prescription"] ? "Prescription required" : "";
                string st = r["status"].ToString();
                if (st == "Active" && (DateTime)r["deadline"] <= DateTime.Now) st = "Expired";
                r["shown_status"] = st;
            }
            return t;
        }

        public int RejectReservation(int reservationId)
        {
            return Db.Execute(
               "UPDATE Reservation SET status = 'Rejected' " +
               "WHERE reservation_id = @r AND pharmacy_id = @p " +
               "AND status = 'Active' AND deadline > GETDATE()",
               Db.P("@r", reservationId), Db.P("@p", PharmacyId));
        }

        // Transaction: mark collected, deduct stock, save prescription if needed
        public bool CollectReservation(int reservationId, int medicineId, int quantity,
                                       string doctorName, DateTime? prescriptionDate)
        {
            int resId = reservationId;
            string doctor = doctorName;
            DateTime? rxDate = prescriptionDate;
            // Step 1: which batch and how many boxes, and does the medicine need a prescription
            DataTable t = Db.Query(
                "SELECT R.medicine_id, R.batch_no, R.quantity, M.requires_prescription " +
                "FROM Reservation R, Medicine M " +
                "WHERE R.medicine_id = M.medicine_id " +
                "AND R.reservation_id = @r AND R.pharmacy_id = @p",
                Db.P("@r", resId), Db.P("@p", PharmacyId));
            if (t.Rows.Count == 0) return false;
            int medId = (int)t.Rows[0]["medicine_id"];
            int batch = (int)t.Rows[0]["batch_no"];
            int qty = (int)t.Rows[0]["quantity"];
            bool rx = (bool)t.Rows[0]["requires_prescription"];
            if (medId != medicineId || qty != quantity) return false;   // stale or wrong values from the form

            bool hasRx = !string.IsNullOrWhiteSpace(doctor) && rxDate.HasValue;
            if (rx && !hasRx) return false;           // cannot collect without a prescription

            // Step 2: both updates (and the prescription row) in one transaction
            return Db.InTransaction((con, tx) =>
            {
                int a = Db.Execute(con, tx,
                    "UPDATE Reservation SET status = 'Collected' " +
                    "WHERE reservation_id = @r AND status = 'Active' AND deadline > GETDATE()",
                    Db.P("@r", resId));
                int b = Db.Execute(con, tx,
                    "UPDATE BatchStock SET quantity = quantity - @q " +
                    "WHERE pharmacy_id = @p AND medicine_id = @m AND batch_no = @b " +
                    "AND quantity >= @q",
                    Db.P("@q", qty), Db.P("@p", PharmacyId), Db.P("@m", medId), Db.P("@b", batch));
                if (a == 0 || b == 0) return false;   // roll back
                if (rx)
                    Db.Execute(con, tx,
                        "INSERT INTO Prescription (reservation_id, doctor_name, prescription_date) " +
                        "VALUES (@r, @d, @dt)",
                        Db.P("@r", resId), Db.P("@d", doctor.Trim()), Db.P("@dt", rxDate.Value.Date));
                return true;                          // commit
            });
        }

        // ---------- Supply orders ----------

        // Approved distributors that have this medicine
        public DataTable FindDistributors(int medicineId)
        {
            return Db.Query(
                 "SELECT D.user_id AS distributor_id, D.company_name, D.phone, P.available_qty " +
                 "FROM Distributor D, DistributorProduct P, [User] U " +
                 "WHERE D.user_id = P.distributor_id AND D.user_id = U.user_id " +
                 "AND P.medicine_id = @m AND P.available_qty > 0 " +
                 "AND D.approved = 1 AND U.active = 1 " +
                 "ORDER BY P.available_qty DESC",
            Db.P("@m", medicineId));
        }

        // Transaction: SupplyOrder + its items. Key = medicine_id, value = quantity
        public bool CreateOrder(int distributorId, Dictionary<int, int> items)
        {
            if (items == null || items.Count == 0) return false;
            foreach (var it in items) if (it.Value <= 0) return false;

            return Db.InTransaction((con, tx) =>
            {
                Db.Execute(con, tx,
                    "INSERT INTO SupplyOrder (pharmacy_id, distributor_id, order_date, status) " +
                    "VALUES (@p, @d, GETDATE(), 'Pending')",
                    Db.P("@p", PharmacyId), Db.P("@d", distributorId));
                int newId = Convert.ToInt32(Db.Scalar(con, tx,
                    "SELECT MAX(order_id) FROM SupplyOrder WHERE pharmacy_id = @p",
                    Db.P("@p", PharmacyId)));
                foreach (var it in items)
                    Db.Execute(con, tx,
                        "INSERT INTO SupplyOrderItem (order_id, medicine_id, quantity) VALUES (@o, @m, @q)",
                        Db.P("@o", newId), Db.P("@m", it.Key), Db.P("@q", it.Value));
                return true;
            });
        }

        public DataTable GetMyOrders()
        {
            return Db.Query(
                "SELECT O.order_id, D.company_name AS distributor, O.order_date, " +
                "O.delivery_date, O.received_date, O.status " +
                "FROM SupplyOrder O, Distributor D " +
                "WHERE O.distributor_id = D.user_id AND O.pharmacy_id = @p " +
                "ORDER BY O.order_date DESC",
                Db.P("@p", PharmacyId));
        }

        // Transaction: mark received, add quantities to stock
        public bool ReceiveOrder(int orderId, List<ReceivedItem> received)
        {
            if (received == null || received.Count == 0) return false;
            foreach (var r in received)
                if (r.Price < 0 || r.Expiry.Date <= DateTime.Today) return false;

            return Db.InTransaction((con, tx) =>
            {
                int a = Db.Execute(con, tx,
                    "UPDATE SupplyOrder SET status = 'Received', received_date = GETDATE() " +
                    "WHERE order_id = @o AND pharmacy_id = @p AND status = 'Shipped'",
                    Db.P("@o", orderId), Db.P("@p", PharmacyId));
                if (a == 0) return false;             // not shipped, not ours, or already received

                object count = Db.Scalar(con, tx,
                    "SELECT COUNT(*) FROM SupplyOrderItem WHERE order_id = @o", Db.P("@o", orderId));
                if (Convert.ToInt32(count) != received.Count) return false;

                foreach (var r in received)
                {
                    object q = Db.Scalar(con, tx,
                        "SELECT quantity FROM SupplyOrderItem WHERE order_id = @o AND medicine_id = @m",
                        Db.P("@o", orderId), Db.P("@m", r.MedicineId));
                    if (q == null || q == DBNull.Value) return false;   // medicine is not in this order

                    object last = Db.Scalar(con, tx,
                        "SELECT MAX(batch_no) FROM BatchStock " +
                        "WHERE pharmacy_id = @p AND medicine_id = @m",
                        Db.P("@p", PharmacyId), Db.P("@m", r.MedicineId));
                    int newBatch = (last == null || last == DBNull.Value) ? 1 : Convert.ToInt32(last) + 1;

                    int n = Db.Execute(con, tx,
                        "INSERT INTO BatchStock (pharmacy_id, medicine_id, batch_no, quantity, price, expiry_date) " +
                        "VALUES (@p, @m, @b, @q, @pr, @e)",
                        Db.P("@p", PharmacyId), Db.P("@m", r.MedicineId), Db.P("@b", newBatch),
                        Db.P("@q", Convert.ToInt32(q)), Db.P("@pr", r.Price), Db.P("@e", r.Expiry.Date));
                    if (n != 1) return false;
                }
                return true;
            });
        }
        
        // extra helper functions added
        // Medicines this pharmacy has nothing available of (feeds "Missing medicine" combo)
        public DataTable GetMissingMedicines()
        {
            DataTable t = Db.Query(
                "SELECT M.medicine_id, M.name, M.strength, M.form FROM Medicine M " +
                "WHERE NOT EXISTS (SELECT * FROM PharmacyAvailability S " +
                "WHERE S.pharmacy_id = @p AND S.medicine_id = M.medicine_id) " +
                "ORDER BY M.name",
                Db.P("@p", PharmacyId));
            t.Columns.Add("display", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                string extra = (r["strength"].ToString() + " " + r["form"].ToString()).Trim();
                r["display"] = extra == "" ? r["name"].ToString() : r["name"] + " (" + extra + ")";
            }
            return t;
        }

        // Approved, active distributors (feeds the "Distributor" combo)
        public DataTable GetDistributors()
        {
            return Db.Query(
                "SELECT D.user_id AS distributor_id, D.company_name " +
                "FROM Distributor D, [User] U " +
                "WHERE D.user_id = U.user_id AND D.approved = 1 AND U.active = 1 " +
                "ORDER BY D.company_name");
        }



        // What one distributor can supply right now
        public DataTable GetDistributorProducts(int distributorId)
        {
            DataTable t = Db.Query(
                "SELECT M.medicine_id, M.name, M.strength, M.form, P.available_qty " +
                "FROM DistributorProduct P, Medicine M " +
                "WHERE P.medicine_id = M.medicine_id AND P.distributor_id = @d " +
                "AND P.available_qty > 0 " +
                "ORDER BY M.name",
                Db.P("@d", distributorId));
            t.Columns.Add("display", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                string extra = (r["strength"].ToString() + " " + r["form"].ToString()).Trim();
                r["display"] = extra == "" ? r["name"].ToString() : r["name"] + " (" + extra + ")";
            }
            return t;
        }
        public DataTable GetOrderItems(int orderId)
        {
            DataTable t = Db.Query(
                "SELECT I.medicine_id, M.name, M.strength, M.form, I.quantity " +
                "FROM SupplyOrderItem I, Medicine M, SupplyOrder O " +
                "WHERE I.medicine_id = M.medicine_id AND I.order_id = O.order_id " +
                "AND I.order_id = @o AND O.pharmacy_id = @p " +
                "ORDER BY M.name",
                Db.P("@o", orderId), Db.P("@p", PharmacyId));
            t.Columns.Add("display", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                string extra = (r["strength"].ToString() + " " + r["form"].ToString()).Trim();
                r["display"] = extra == "" ? r["name"].ToString() : r["name"] + " (" + extra + ")";
            }
            return t;
        }
    }
}
