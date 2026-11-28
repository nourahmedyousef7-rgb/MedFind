// Controllers/PharmacistController.cs  - Mohamed (Member 3)
// All SQL for the pharmacist screens. Uses Session.PharmacyId for the current pharmacy.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Collections.Generic;
using System.Data;

namespace MedFind
{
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
            throw new NotImplementedException();
        }

        // Transaction: mark collected, deduct stock, save prescription if needed
        public bool CollectReservation(int reservationId, int medicineId, int quantity,
                                       string doctorName, DateTime? prescriptionDate)
        {
            throw new NotImplementedException();
        }

        // ---------- Supply orders ----------

        // Approved distributors that have this medicine
        public DataTable FindDistributors(int medicineId)
        {
            throw new NotImplementedException();
        }

        // Transaction: SupplyOrder + its items. Key = medicine_id, value = quantity
        public bool CreateOrder(int distributorId, Dictionary<int, int> items)
        {
            throw new NotImplementedException();
        }

        public DataTable GetMyOrders()
        {
            throw new NotImplementedException();
        }

        // Transaction: mark received, add quantities to stock
        public bool ReceiveOrder(int orderId)
        {
            throw new NotImplementedException();
        }
    }
}
