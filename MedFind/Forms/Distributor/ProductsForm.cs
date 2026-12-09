// Forms/Distributor/ProductsForm.cs  - Eyad (Member 4)
// Product list with available quantities
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ProductsForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public ProductsForm()
        {
            InitializeComponent();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadMedicines();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            object q = dgvProducts.CurrentRow.Cells["available_qty"].Value;
            if (q == null || q == DBNull.Value) return;
            numQty.Value = Convert.ToDecimal(q);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboMedicine.SelectedValue == null)
            {
                MessageBox.Show("Choose a medicine first.", "Add product");
                return;
            }
            ctrl.AddProduct((int)cboMedicine.SelectedValue, (int)numQty.Value);
            LoadProducts();
            LoadMedicines();
            MessageBox.Show("Product added.", "Add product");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product in the list first.", "Update quantity");
                return;
            }
            int medicineId = (int)dgvProducts.CurrentRow.Cells["medicine_id"].Value;
            ctrl.UpdateProduct(medicineId, (int)numQty.Value);
            LoadProducts();
            MessageBox.Show("Quantity updated.", "Update quantity");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product in the list first.", "Remove product");
                return;
            }
            if (MessageBox.Show("Remove this product from your list?", "Remove product",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int medicineId = (int)dgvProducts.CurrentRow.Cells["medicine_id"].Value;
            if (ctrl.RemoveProduct(medicineId) == 0)
            {
                MessageBox.Show("This product is in an open order (Pending or Accepted), so it cannot be removed yet.",
                                "Remove product");
                return;
            }
            LoadProducts();
            LoadMedicines();
        }

        void LoadProducts()
        {
            dgvProducts.DataSource = ctrl.GetMyProducts();
            dgvProducts.Columns["medicine_id"].Visible = false;
            dgvProducts.Columns["name"].HeaderText = "Medicine";
            dgvProducts.Columns["strength"].HeaderText = "Strength";
            dgvProducts.Columns["form"].HeaderText = "Form";
            dgvProducts.Columns["available_qty"].HeaderText = "Available boxes";
        }

        void LoadMedicines()
        {
            cboMedicine.DisplayMember = "display";
            cboMedicine.ValueMember = "medicine_id";
            cboMedicine.DataSource = ctrl.GetMedicinesNotCarried();
            cboMedicine.SelectedIndex = -1;
        }
    }
}
