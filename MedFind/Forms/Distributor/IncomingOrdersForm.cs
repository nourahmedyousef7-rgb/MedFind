// Forms/Distributor/IncomingOrdersForm.cs  - Eyad (Member 4)
// Accept with delivery date, reject, ship (transaction)
using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace MedFind
{
    public partial class IncomingOrdersForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public IncomingOrdersForm()
        {
            InitializeComponent();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void IncomingOrdersForm_Load(object sender, EventArgs e)
        {
            dtpDelivery.MinDate = DateTime.Today;
            dtpDelivery.Value = DateTime.Today.AddDays(2);
            LoadOrders();
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Select an order first.", "Accept order");
                return;
            }
            if (HasShortage())
            {
                if (MessageBox.Show("Some items are more than your available quantity. Accept anyway?",
                        "Accept order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            }
            int orderId = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (ctrl.AcceptOrder(orderId, dtpDelivery.Value) == 0)
                MessageBox.Show("This order is no longer pending.", "Accept order");
            else
                MessageBox.Show("Order accepted. Promised delivery: " +
                                dtpDelivery.Value.ToString("dd/MM/yyyy"), "Accept order");
            LoadOrders();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Select an order first.", "Reject order");
                return;
            }
            if (MessageBox.Show("Reject this order?", "Reject order",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int orderId = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (ctrl.RejectOrder(orderId) == 0)
                MessageBox.Show("Only pending orders can be rejected.", "Reject order");
            LoadOrders();
        }

        private void btnShip_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Select an order first.", "Ship order");
                return;
            }
            if (dgvOrders.CurrentRow.Cells["status"].Value.ToString() != "Accepted")
            {
                MessageBox.Show("Only accepted orders can be shipped.", "Ship order");
                return;
            }
            int orderId = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            if (ctrl.ShipOrder(orderId))
                MessageBox.Show("Order shipped. The quantities were taken from your stock.", "Ship order");
            else
                MessageBox.Show("Cannot ship: not enough quantity for one of the items (red rows).", "Ship order");
            LoadOrders();
        }

        void LoadOrders()
        {
            dgvOrders.DataSource = ctrl.GetIncomingOrders();
            dgvOrders.Columns["order_id"].Visible = false;               // no IDs for users
            dgvOrders.Columns["pharmacy"].HeaderText = "Pharmacy";
            dgvOrders.Columns["area"].HeaderText = "Area";
            dgvOrders.Columns["order_date"].HeaderText = "Order date";
            dgvOrders.Columns["order_date"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            dgvOrders.Columns["delivery_date"].HeaderText = "Promised delivery";
            dgvOrders.Columns["delivery_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvOrders.Columns["status"].HeaderText = "Status";
            dgvOrders.Columns["medicines"].HeaderText = "Medicines";
            LoadItems();
        }

        void LoadItems()
        {
            if (dgvOrders.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int orderId = (int)dgvOrders.CurrentRow.Cells["order_id"].Value;
            dgvItems.DataSource = ctrl.GetOrderItems(orderId);
            dgvItems.Columns["name"].HeaderText = "Medicine";
            dgvItems.Columns["strength"].HeaderText = "Strength";
            dgvItems.Columns["ordered"].HeaderText = "Ordered";
            dgvItems.Columns["available"].HeaderText = "Available";
            foreach (DataGridViewRow r in dgvItems.Rows)                 // red = not enough stock
                if ((int)r.Cells["available"].Value < (int)r.Cells["ordered"].Value)
                    r.DefaultCellStyle.BackColor = Color.MistyRose;
        }

        bool HasShortage()
        {
            foreach (DataGridViewRow r in dgvItems.Rows)
                if ((int)r.Cells["available"].Value < (int)r.Cells["ordered"].Value)
                    return true;
            return false;
        }
    }
}
