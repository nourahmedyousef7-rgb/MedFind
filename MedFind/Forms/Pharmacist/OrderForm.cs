// Forms/Pharmacist/OrderForm.cs  - Mohamed (Member 3)
// Find distributors that have a medicine and create an order (transaction)
using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;

namespace MedFind
{
    public partial class OrderForm : Form
    {
        PharmacistController ctrl = new PharmacistController();
        private DataTable cart = new DataTable();
        public OrderForm()
        {
            InitializeComponent();
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            cmbMissing.DisplayMember = "display";
            cmbMissing.ValueMember = "medicine_id";
            cmbMissing.DataSource = ctrl.GetMissingMedicines();

            cmbDistributor.DisplayMember = "company_name";
            cmbDistributor.ValueMember = "distributor_id";
            cmbDistributor.DataSource = ctrl.GetDistributors();

            cart.Columns.Add("medicine_id", typeof(int));
            cart.Columns.Add("medicine", typeof(string));
            cart.Columns.Add("quantity", typeof(int));
            dgvOrder.DataSource = cart;
            dgvOrder.Columns["medicine_id"].Visible = false;
            dgvOrder.Columns["medicine"].HeaderText = "Medicine";
            dgvOrder.Columns["quantity"].HeaderText = "Boxes";
            LoadProducts();
        }
        private void LoadProducts()
        {
            if (cmbDistributor.SelectedValue == null) return;
            dgvProducts.DataSource = ctrl.GetDistributorProducts((int)cmbDistributor.SelectedValue);
            foreach (string c in new[] { "medicine_id", "name", "strength", "form" })
                dgvProducts.Columns[c].Visible = false;
            dgvProducts.Columns["display"].HeaderText = "Medicine";
            dgvProducts.Columns["available_qty"].HeaderText = "Available";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (cmbMissing.SelectedValue == null) { MessageBox.Show("No missing medicines."); return; }
            dgvFound.DataSource = ctrl.FindDistributors((int)cmbMissing.SelectedValue);
            dgvFound.Columns["distributor_id"].Visible = false;
            dgvFound.Columns["company_name"].HeaderText = "Distributor";
            dgvFound.Columns["phone"].HeaderText = "Phone";
            dgvFound.Columns["available_qty"].HeaderText = "Available";
            if (dgvFound.Rows.Count == 0) MessageBox.Show("No distributor has this medicine in stock right now.");
        }

        private void cmbDistributor_SelectedIndexChanged(object sender, EventArgs e)
        {
            cart.Rows.Clear();
            LoadProducts();
        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) { MessageBox.Show("Please select a medicine first."); return; }
            int med = (int)dgvProducts.CurrentRow.Cells["medicine_id"].Value;
            string name = dgvProducts.CurrentRow.Cells["display"].Value.ToString();
            int qty = (int)nudQty.Value;
            foreach (DataRow r in cart.Rows)
                if ((int)r["medicine_id"] == med) { r["quantity"] = (int)r["quantity"] + qty; return; }
            cart.Rows.Add(med, name, qty);
        }

        private void btnRemoveLine_Click(object sender, EventArgs e)
        {
            if (dgvOrder.CurrentRow == null) { MessageBox.Show("Please select a line to remove."); return; }
            var v = dgvOrder.CurrentRow.DataBoundItem as DataRowView;
            if (v != null) { v.Row.Delete(); cart.AcceptChanges(); }
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (cmbDistributor.SelectedValue == null) { MessageBox.Show("Please choose a distributor."); return; }
            if (cart.Rows.Count == 0) { MessageBox.Show("Add at least one medicine to the order."); return; }
            var items = new Dictionary<int, int>();            // medicine_id -> quantity
            foreach (DataRow r in cart.Rows) items[(int)r["medicine_id"]] = (int)r["quantity"];
            try
            {
                if (ctrl.CreateOrder((int)cmbDistributor.SelectedValue, items))
                { MessageBox.Show("Order saved."); cart.Rows.Clear(); }
                else MessageBox.Show("The order could not be saved.");
            }
            catch (Exception) { MessageBox.Show("Something went wrong. Please try again."); }
        }

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbMissing_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvFound_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
