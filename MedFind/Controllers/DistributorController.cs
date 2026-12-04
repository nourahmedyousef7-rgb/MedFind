
// Controllers/DistributorController.cs  - Eyad (Member 4)
// All SQL for the distributor screens and reports R1, R3, R4, R5.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Collections.Generic;
using System.Data;

namespace MedFind
{
    public class DistributorController
    {
        // ---------- Product list ----------

        public DataTable GetMyProducts()
        {// without medicine id
            return Db.Query(
                            "SELECT M.medicine_id, M.name, M.strength, M.form, P.available_qty " +
                            "FROM DistributorProduct P, Medicine M " +
                            "WHERE P.medicine_id = M.medicine_id AND P.distributor_id = @d " +
                            "ORDER BY M.name, M.strength",
                            Db.P("@d", Session.UserId));
        }

        public DataTable GetMedicinesNotCarried()
        {
            // Medicines this distributor does not carry yet
            return Db.Query(
                "SELECT M.medicine_id, M.name + ' ' + M.strength + ' (' + M.form + ')' AS display " +
                "FROM Medicine M " +
                "WHERE NOT EXISTS (SELECT * FROM DistributorProduct P " +
                "                  WHERE P.medicine_id = M.medicine_id AND P.distributor_id = @d) " +
                "ORDER BY M.name, M.strength",
                Db.P("@d", Session.UserId));
        }
        public int AddProduct(int medicineId, int availableQty)
        {
            return Db.Execute(
                "INSERT INTO DistributorProduct (distributor_id, medicine_id, available_qty) " +
                "VALUES (@d, @m, @q)",
                Db.P("@d", Session.UserId), Db.P("@m", medicineId), Db.P("@q", availableQty));
        }
        public int UpdateProduct(int medicineId, int availableQty)
        {
            return Db.Execute(
                            "UPDATE DistributorProduct SET available_qty = @q " +
                            "WHERE distributor_id = @d AND medicine_id = @m",
                            Db.P("@q", availableQty), Db.P("@d", Session.UserId), Db.P("@m", medicineId));
        }

        // Returns 0 if the product is still in an open order or not found
        public int RemoveProduct(int medicineId)
        {
            return Db.Execute(
                           "DELETE FROM DistributorProduct " +
                           "WHERE distributor_id = @d AND medicine_id = @m " +
                           "AND NOT EXISTS (SELECT * FROM SupplyOrder O, SupplyOrderItem I " +
                           "                WHERE O.order_id = I.order_id AND O.distributor_id = @d " +
                           "                AND I.medicine_id = @m AND O.status IN ('Pending', 'Accepted'))",
                           Db.P("@d", Session.UserId), Db.P("@m", medicineId));
        }

        // ---------- Orders ----------
        // Orders waiting for this distributor: Pending (accept / reject) and Accepted (ship)

        public DataTable GetIncomingOrders()
        {
            return Db.Query(
                "SELECT O.order_id, P.name AS pharmacy, A.name AS area, O.order_date, " +
                "       O.delivery_date, O.status, " +
                "       (SELECT COUNT(*) FROM SupplyOrderItem I WHERE I.order_id = O.order_id) AS medicines " +
                "FROM SupplyOrder O, Pharmacy P, Area A " +
                "WHERE O.pharmacy_id = P.pharmacy_id AND P.area_id = A.area_id " +
                "AND O.distributor_id = @d AND O.status IN ('Pending', 'Accepted') " +
                "ORDER BY O.order_date",
                Db.P("@d", Session.UserId));
        }

        // Ordered vs available for each item. A medicine the distributor does not carry
        // shows available = 0 (second half of the UNION).
        public DataTable GetOrderItems(int orderId)
        {
            return Db.Query(
                            "SELECT M.name, M.strength, I.quantity AS ordered, D.available_qty AS available " +
                            "FROM SupplyOrder O, SupplyOrderItem I, Medicine M, DistributorProduct D " +
                            "WHERE O.order_id = @o AND O.distributor_id = @d AND I.order_id = O.order_id " +
                            "AND I.medicine_id = M.medicine_id " +
                            "AND D.distributor_id = O.distributor_id AND D.medicine_id = I.medicine_id " +
                            "UNION " +
                            "SELECT M.name, M.strength, I.quantity, 0 " +
                            "FROM SupplyOrder O, SupplyOrderItem I, Medicine M " +
                            "WHERE O.order_id = @o AND O.distributor_id = @d AND I.order_id = O.order_id " +
                            "AND I.medicine_id = M.medicine_id " +
                            "AND NOT EXISTS (SELECT * FROM DistributorProduct D " +
                            "                WHERE D.distributor_id = O.distributor_id " +
                            "                AND D.medicine_id = I.medicine_id) " +
                            "ORDER BY M.name",
                            Db.P("@o", orderId), Db.P("@d", Session.UserId));
        }
        // Pending -> Accepted, with the promised delivery date. 0 = no longer pending.

        public int AcceptOrder(int orderId, DateTime deliveryDate)
        {
            return Db.Execute(
                "UPDATE SupplyOrder SET status = 'Accepted', delivery_date = @dd " +
                "WHERE order_id = @o AND distributor_id = @d AND status = 'Pending'",
                Db.P("@dd", deliveryDate.Date), Db.P("@o", orderId), Db.P("@d", Session.UserId));
        }
        // Pending -> Rejected. 0 = no longer pending.

        public int RejectOrder(int orderId)
        {
            return Db.Execute(
                           "UPDATE SupplyOrder SET status = 'Rejected' " +
                           "WHERE order_id = @o AND distributor_id = @d AND status = 'Pending'",
                           Db.P("@o", orderId), Db.P("@d", Session.UserId));
        }

        // Transaction: Accepted -> Shipped and take every item off available_qty.
        // false = nothing changed (not accepted any more, or not enough quantity for an item).
        public bool ShipOrder(int orderId)
        {

            // Step 1: read the items of this order (only if it is ours and Accepted)
            DataTable items = Db.Query(
                "SELECT I.medicine_id, I.quantity " +
                "FROM SupplyOrder O, SupplyOrderItem I " +
                "WHERE O.order_id = @o AND O.distributor_id = @d AND O.status = 'Accepted' " +
                "AND I.order_id = O.order_id",
                Db.P("@o", orderId), Db.P("@d", Session.UserId));
            if (items.Rows.Count == 0) return false;

            // Step 2: status and quantities change together or not at all
            return Db.InTransaction((con, tx) =>
            {
                int a = Db.Execute(con, tx,
                    "UPDATE SupplyOrder SET status = 'Shipped' " +
                    "WHERE order_id = @o AND distributor_id = @d AND status = 'Accepted'",
                    Db.P("@o", orderId), Db.P("@d", Session.UserId));
                if (a == 0) return false;

                foreach (DataRow r in items.Rows)
                {
                    int b = Db.Execute(con, tx,
                        "UPDATE DistributorProduct SET available_qty = available_qty - @q " +
                        "WHERE distributor_id = @d AND medicine_id = @m AND available_qty >= @q",
                        Db.P("@q", (int)r["quantity"]), Db.P("@d", Session.UserId),
                        Db.P("@m", (int)r["medicine_id"]));
                    if (b == 0) return false;            // not enough stock: roll back everything
                }
                return true;                              // commit
            });
        }
        // The 10 medicines pharmacies ordered most from this distributor (rejected orders ignored)

        public DataTable GetMostOrdered()
        {
            DataTable t = Db.Query(
                            "SELECT M.name, M.strength, M.form, SUM(I.quantity) AS total_boxes, " +
                            "       COUNT(*) AS orders " +
                            "FROM SupplyOrder O, SupplyOrderItem I, Medicine M " +
                            "WHERE O.order_id = I.order_id AND I.medicine_id = M.medicine_id " +
                            "AND O.distributor_id = @d AND O.status <> 'Rejected' " +
                            "GROUP BY M.name, M.strength, M.form " +
                            "ORDER BY SUM(I.quantity) DESC",
                            Db.P("@d", Session.UserId));
            while (t.Rows.Count > 10) t.Rows.RemoveAt(t.Rows.Count - 1);   // keep the first 10
            return t;
        }
        // Finished orders (Rejected, Shipped, Received), newest first. The form adds the
        // "On time?" column by comparing received_date with delivery_date.
        public DataTable GetOrderHistory()
        {
            return Db.Query(
                            "SELECT O.order_id, P.name AS pharmacy, O.order_date, O.delivery_date, " +
                            "       O.received_date, O.status " +
                            "FROM SupplyOrder O, Pharmacy P " +
                            "WHERE O.pharmacy_id = P.pharmacy_id AND O.distributor_id = @d " +
                            "AND O.status IN ('Rejected', 'Shipped', 'Received') " +
                            "ORDER BY O.order_date DESC",
                            Db.P("@d", Session.UserId));
        }
        // Percentage (0-100, one decimal) of Received orders that arrived on or before the
        // promised delivery day. -1 when this distributor has no received orders yet.
        public decimal GetOnTimeRate()
        {
            DataTable t = Db.Query(
                 "SELECT delivery_date, received_date FROM SupplyOrder " +
                 "WHERE distributor_id = @d AND status = 'Received' " +
                 "AND delivery_date IS NOT NULL AND received_date IS NOT NULL",
                 Db.P("@d", Session.UserId));
            if (t.Rows.Count == 0) return -1;
            int onTime = 0;
            foreach (DataRow r in t.Rows)
                if (((DateTime)r["received_date"]).Date <= ((DateTime)r["delivery_date"]).Date)
                    onTime++;
            return Math.Round(onTime * 100m / t.Rows.Count, 1);
        }

        // ---------- Reports (admin) ----------

        // R1: medicines with no available stock in any approved pharmacy, per area
        public DataTable ReportOutOfStockPerArea()
        {
            return Db.Query(
                            "SELECT A.name AS area, COUNT(*) AS missing " +
                            "FROM Area A, Medicine M " +
                            "WHERE NOT EXISTS (SELECT * FROM PharmacyAvailability S, Pharmacy P " +
                            "                  WHERE S.pharmacy_id = P.pharmacy_id AND P.area_id = A.area_id " +
                            "                  AND S.medicine_id = M.medicine_id AND P.approved = 1) " +
                            "GROUP BY A.name ORDER BY COUNT(*) DESC");
        }

        // R3: share of decided reservations that were collected, per pharmacy.
        // Decided = not Active, or Active but past its deadline (expired).

        public DataTable ReportCompletionRate()
        {
            DataTable decided = Db.Query(
                 "SELECT P.pharmacy_id, P.name, COUNT(*) AS n " +
                 "FROM Reservation R, Pharmacy P " +
                 "WHERE R.pharmacy_id = P.pharmacy_id " +
                 "AND (R.status <> 'Active' OR R.deadline <= GETDATE()) " +
                 "GROUP BY P.pharmacy_id, P.name");
            DataTable collected = Db.Query(
                "SELECT P.pharmacy_id, COUNT(*) AS n " +
                "FROM Reservation R, Pharmacy P " +
                "WHERE R.pharmacy_id = P.pharmacy_id AND R.status = 'Collected' " +
                "GROUP BY P.pharmacy_id");
            var got = new Dictionary<int, int>();
            foreach (DataRow r in collected.Rows) got[(int)r["pharmacy_id"]] = (int)r["n"];

            DataTable result = new DataTable();
            result.Columns.Add("pharmacy", typeof(string));
            result.Columns.Add("reservations", typeof(int));
            result.Columns.Add("collected", typeof(int));
            result.Columns.Add("completion_rate", typeof(decimal));     // percent
            foreach (DataRow r in decided.Rows)
            {
                int total = (int)r["n"];
                int c = got.ContainsKey((int)r["pharmacy_id"]) ? got[(int)r["pharmacy_id"]] : 0;
                result.Rows.Add((string)r["name"], total, c, Math.Round(c * 100m / total, 1));
            }
            DataView v = result.DefaultView;
            v.Sort = "completion_rate DESC, reservations DESC";
            return v.ToTable();
        }

        // R4: on-time delivery per distributor (Received orders only)
        public DataTable ReportOnTimeDelivery()
        {
                DataTable t = Db.Query(
                            "SELECT D.user_id, D.company_name, O.delivery_date, O.received_date " +
                            "FROM Distributor D, SupplyOrder O " +
                            "WHERE O.distributor_id = D.user_id AND O.status = 'Received' " +
                            "AND O.delivery_date IS NOT NULL AND O.received_date IS NOT NULL");
            var names = new Dictionary<int, string>();
            var total = new Dictionary<int, int>();
            var onTime = new Dictionary<int, int>();
            foreach (DataRow r in t.Rows)
            {
                int id = (int)r["user_id"];
                if (!total.ContainsKey(id)) { names[id] = (string)r["company_name"]; total[id] = 0; onTime[id] = 0; }
                total[id]++;
                if (((DateTime)r["received_date"]).Date <= ((DateTime)r["delivery_date"]).Date) onTime[id]++;
            }
            DataTable result = new DataTable();
            result.Columns.Add("distributor", typeof(string));
            result.Columns.Add("delivered", typeof(int));
            result.Columns.Add("on_time", typeof(int));
            result.Columns.Add("late", typeof(int));
            result.Columns.Add("on_time_rate", typeof(decimal));         // percent
            foreach (int id in total.Keys)
                result.Rows.Add(names[id], total[id], onTime[id], total[id] - onTime[id],
                                Math.Round(onTime[id] * 100m / total[id], 1));
            DataView v = result.DefaultView;
            v.Sort = "on_time_rate DESC, delivered DESC";
            return v.ToTable();
        }

        // R5: system overview (three small tables / charts)
        public DataTable ReportUsersPerRole()
        {
            return Db.Query(
                           "SELECT role, COUNT(*) AS users FROM [User] " +
                           "GROUP BY role ORDER BY COUNT(*) DESC");
        }

        public DataTable ReportPharmaciesPerArea()
        {
            return Db.Query(
                            "SELECT A.name AS area, COUNT(*) AS pharmacies " +
                            "FROM Area A, Pharmacy P " +
                            "WHERE P.area_id = A.area_id AND P.approved = 1 " +
                            "GROUP BY A.name ORDER BY COUNT(*) DESC");
        }
        // Reservations per month, oldest first (months are grouped in C#)

        public DataTable ReportReservationsPerMonth()
        {
            DataTable t = Db.Query("SELECT created_at FROM Reservation ORDER BY created_at");
            var counts = new SortedDictionary<DateTime, int>();
            foreach (DataRow r in t.Rows)
            {
                DateTime d = (DateTime)r["created_at"];
                DateTime month = new DateTime(d.Year, d.Month, 1);
                counts[month] = counts.ContainsKey(month) ? counts[month] + 1 : 1;
            }
            DataTable result = new DataTable();
            result.Columns.Add("month", typeof(string));
            result.Columns.Add("reservations", typeof(int));
            foreach (var kv in counts) result.Rows.Add(kv.Key.ToString("MMM yyyy"), kv.Value);
            return result;
        }
    }
}
