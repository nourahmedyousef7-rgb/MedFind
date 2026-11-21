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
        // ---------- Stock ----------

        // Includes a reserved column (active reservations)
        public DataTable GetMyStock()
        {
            throw new NotImplementedException();
        }

        public int AddStock(int medicineId, int quantity, decimal price,
                            DateTime expiryDate, int minQty)
        {
            throw new NotImplementedException();
        }

        public int UpdateStock(int medicineId, int quantity, decimal price,
                               DateTime expiryDate, int minQty)
        {
            throw new NotImplementedException();
        }

        // Low stock or expiry within 30 days
        public DataTable GetWarnings()
        {
            throw new NotImplementedException();
        }

        // ---------- Reservations ----------

        public DataTable GetActiveReservations()
        {
            throw new NotImplementedException();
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
