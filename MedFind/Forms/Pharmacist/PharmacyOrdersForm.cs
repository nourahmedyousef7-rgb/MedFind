// Forms/Pharmacist/PharmacyOrdersForm.cs  - Mohamed (Member 3)
// My orders; confirm receipt (transaction)
using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;

namespace MedFind
{
    public partial class PharmacyOrdersForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public PharmacyOrdersForm()
        {
            InitializeComponent();
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) { MessageBox.Show("Please select an order first."); return; }
            if (dgvOrders.CurrentRow.Cells["status"].Value.ToString() != "Shipped")
            { MessageBox.Show("Only shipped orders can be received."); return; }

            dgvItems.EndEdit();
            var list = new List<ReceivedItem>();
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                string name = Convert.ToString(row.Cells["display"].Value);
                decimal price; DateTime exp;
                string priceText = Convert.ToString(row.Cells["price"].Value).Trim().Replace(',', '.');
                if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0)
                { MessageBox.Show("Please enter a valid price for " + name + "."); return; }
                if (!DateTime.TryParseExact(Convert.ToString(row.Cells["expiry"].Value).Trim(), "dd/MM/yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out exp) || exp.Date <= DateTime.Today)
                { MessageBox.Show("Please enter a future expiry date for " + name + " as dd/MM/yyyy."); return; }
                list.Add(new ReceivedItem { MedicineId = (int)row.Cells["medicine_id"].Value, Price = price, Expiry = exp });
            }
            int orderId = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (ctrl.ReceiveOrder(orderId, list))
                MessageBox.Show("Order received. A new batch was added for each item.");
            else
                MessageBox.Show("This order could not be received.");
            LoadOrders();
        }

        private void PharmacyOrdersForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadItems()
        {
            if (dgvOrders.CurrentRow == null) { dgvItems.DataSource = null; return; }
            int id = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            DataTable t = ctrl.GetOrderItems(id);
            t.Columns.Add("price", typeof(string));       // typed by the pharmacist
            t.Columns.Add("expiry", typeof(string));      // dd/MM/yyyy
            dgvItems.DataSource = t;
            foreach (string c in new[] { "medicine_id", "name", "strength", "form" })
                dgvItems.Columns[c].Visible = false;
            dgvItems.Columns["display"].HeaderText = "Medicine";
            dgvItems.Columns["quantity"].HeaderText = "Boxes";
            dgvItems.Columns["price"].HeaderText = "Price per box (EGP)";
            dgvItems.Columns["expiry"].HeaderText = "Expiry (dd/MM/yyyy)";
            dgvItems.Columns["display"].ReadOnly = true;
            dgvItems.Columns["quantity"].ReadOnly = true;
        }
        private void LoadOrders()
        {
            dgvOrders.DataSource = ctrl.GetMyOrders();
            dgvOrders.Columns["order_id"].Visible = false;
            dgvOrders.Columns["distributor"].HeaderText = "Distributor";
            dgvOrders.Columns["order_date"].HeaderText = "Ordered on";
            dgvOrders.Columns["order_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrders.Columns["delivery_date"].HeaderText = "Delivery date";
            dgvOrders.Columns["delivery_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrders.Columns["received_date"].HeaderText = "Received on";
            dgvOrders.Columns["received_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrders.Columns["status"].HeaderText = "Status";
            LoadItems();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
