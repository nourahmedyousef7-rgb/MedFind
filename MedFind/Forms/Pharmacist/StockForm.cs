// Forms/Pharmacist/StockForm.cs  - Mohamed (Member 3)
// Add and update stock; reserved column; low stock and expiry warnings
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class StockForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public StockForm()
        {
            InitializeComponent();
        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            Session.Role = "Pharmacist"; Session.PharmacyId = 1;   // test line: delete in week 12
            cmbMedicine.DisplayMember = "display";
            cmbMedicine.ValueMember = "medicine_id";
            cmbMedicine.DataSource = ctrl.GetMedicines();
            LoadStock();
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
        private void LoadStock()
        {
            dgvStock.DataSource = ctrl.GetMyStock();
            dgvStock.Columns["medicine_id"].Visible = false;
            dgvStock.Columns["batch_no"].Visible = false;
            dgvStock.Columns["medicine"].HeaderText = "Medicine";
            dgvStock.Columns["batch"].HeaderText = "Batch";
            dgvStock.Columns["quantity"].HeaderText = "In stock";
            dgvStock.Columns["reserved"].HeaderText = "Reserved";
            dgvStock.Columns["available"].HeaderText = "Available";
            dgvStock.Columns["price"].HeaderText = "Price (EGP)";
            dgvStock.Columns["price"].DefaultCellStyle.Format = "0.00";
            dgvStock.Columns["expiry_date"].HeaderText = "Expiry";
            dgvStock.Columns["expiry_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvStock.Columns["status"].HeaderText = "Status";

            dgvWarnings.DataSource = ctrl.GetWarnings();
            dgvWarnings.Columns["medicine"].HeaderText = "Medicine";
            dgvWarnings.Columns["warning"].HeaderText = "Warning";
            dgvWarnings.Columns["details"].HeaderText = "Details";
        }

        private void dtpExpiry_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStock.CurrentRow == null) return;
            var r = dgvStock.CurrentRow;
            cmbMedicine.SelectedValue = (int)r.Cells["medicine_id"].Value;
            nudQuantity.Value = Convert.ToDecimal(r.Cells["quantity"].Value);
            nudPrice.Value = Convert.ToDecimal(r.Cells["price"].Value);
            dtpExpiry.Value = (DateTime)r.Cells["expiry_date"].Value;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbMedicine.SelectedValue == null) { MessageBox.Show("Please choose a medicine."); return; }
            if (nudQuantity.Value <= 0) { MessageBox.Show("Quantity must be greater than zero."); return; }
            if (nudPrice.Value <= 0) { MessageBox.Show("Please enter the price."); return; }
            if (dtpExpiry.Value.Date <= DateTime.Today) { MessageBox.Show("The expiry date must be in the future."); return; }
            try
            {
                if (ctrl.AddStock((int)cmbMedicine.SelectedValue, (int)nudQuantity.Value, nudPrice.Value, dtpExpiry.Value, 0))
                { MessageBox.Show("Batch added."); LoadStock(); }
                else MessageBox.Show("The batch could not be added.");
            }
            catch (Exception) { MessageBox.Show("Something went wrong. Please try again."); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvStock.CurrentRow == null) { MessageBox.Show("Please select a batch first."); return; }
            int med = (int)dgvStock.CurrentRow.Cells["medicine_id"].Value;
            int batch = (int)dgvStock.CurrentRow.Cells["batch_no"].Value;
            try
            {
                int res = ctrl.UpdateStock(med, batch, (int)nudQuantity.Value, nudPrice.Value, dtpExpiry.Value, 0);
                if (res == 1) { MessageBox.Show("Batch saved."); LoadStock(); }
                else if (res == -1) MessageBox.Show("The quantity cannot be lower than the boxes already reserved.");
                else MessageBox.Show("The batch could not be saved.");
            }
            catch (Exception) { MessageBox.Show("Something went wrong. Please try again."); }
        }




    }
}
