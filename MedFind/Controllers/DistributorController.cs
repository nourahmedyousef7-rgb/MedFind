// Controllers/DistributorController.cs  - Eyad (Member 4)
// All SQL for the distributor screens and reports R1, R3, R4, R5.
// Forms call these methods; this class talks to the database only through Db.
using System;
using System.Data;

namespace MedFind
{
    public class DistributorController
    {
        // ---------- Product list ----------

        public DataTable GetMyProducts()
        {
            throw new NotImplementedException();
        }

        public int AddProduct(int medicineId, int availableQty)
        {
            throw new NotImplementedException();
        }

        public int UpdateProduct(int medicineId, int availableQty)
        {
            throw new NotImplementedException();
        }

        public int RemoveProduct(int medicineId)
        {
            throw new NotImplementedException();
        }

        // ---------- Orders ----------

        public DataTable GetIncomingOrders()
        {
            throw new NotImplementedException();
        }

        public DataTable GetOrderItems(int orderId)
        {
            throw new NotImplementedException();
        }

        public int AcceptOrder(int orderId, DateTime deliveryDate)
        {
            throw new NotImplementedException();
        }

        public int RejectOrder(int orderId)
        {
            throw new NotImplementedException();
        }

        // Transaction: mark shipped, deduct available quantities
        public bool ShipOrder(int orderId)
        {
            throw new NotImplementedException();
        }

        public DataTable GetMostOrdered()
        {
            throw new NotImplementedException();
        }

        public DataTable GetOrderHistory()
        {
            throw new NotImplementedException();
        }

        public decimal GetOnTimeRate()
        {
            throw new NotImplementedException();
        }

        // ---------- Reports (admin) ----------

        // R1: medicines out of stock per area
        public DataTable ReportOutOfStockPerArea()
        {
            throw new NotImplementedException();
        }

        // R3: reservation completion rate per pharmacy
        public DataTable ReportCompletionRate()
        {
            throw new NotImplementedException();
        }

        // R4: distributor on-time delivery
        public DataTable ReportOnTimeDelivery()
        {
            throw new NotImplementedException();
        }

        // R5: system overview
        public DataTable ReportUsersPerRole()
        {
            throw new NotImplementedException();
        }

        public DataTable ReportPharmaciesPerArea()
        {
            throw new NotImplementedException();
        }

        public DataTable ReportReservationsPerMonth()
        {
            throw new NotImplementedException();
        }
    }
}
