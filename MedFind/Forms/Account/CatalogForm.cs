// Forms/Account/CatalogForm.cs  - Kareem (Member 1)
// Medicines and active ingredients; shortage flag and shortage list
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedFind
{
    public partial class CatalogForm : Form
    {
        AccountController ctrl = new AccountController();

        public CatalogForm()
        {
            InitializeComponent();
        }
        int selectedId = 0;

        void LoadIngredients()
        {
            cmbIngredient.DataSource = ctrl.GetIngredients();
        }
        void LoadMedicines()
        {
            gridMedicines.DataSource = ctrl.GetCatalog(txtSearch.Text.Trim());
            gridMedicines.Columns["id"].Visible = false; 
            gridMedicines.Columns["name"].HeaderText = "Name";
            gridMedicines.Columns["ingredient"].HeaderText = "Active Ingredient";
            gridMedicines.Columns["strength"].HeaderText = "Strength";
            gridMedicines.Columns["form"].HeaderText = "Form";
            gridMedicines.Columns["requires_prescription"].HeaderText = "Prescription required";
            gridMedicines.Columns["in_shortage"].HeaderText = "Nationwide shortage";
            gridMedicines.Columns["reorder_level"].HeaderText = "Reorder level";
        }

        void LoadShortage()
        {
            gridShortage.DataSource = ctrl.GetShortageList();
            gridShortage.Columns["medicine"].HeaderText = "Medicine";
            gridShortage.Columns["strength"].HeaderText = "Strength";
            gridShortage.Columns["pharmacies"].HeaderText = "Pharmacies with stock";
        }
        private void CatalogForm_Load(object sender, EventArgs e)
        {
            cmbIngredient.DisplayMember = "name";
            cmbIngredient.ValueMember = "ingredient_id";
            LoadIngredients();
            cmbForm.SelectedIndex = 0;
            LoadMedicines();
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabs.SelectedTab == tabShortage)
                LoadShortage();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void gridMedicines_SelectionChanged(object sender, EventArgs e)
        {
            if (gridMedicines.CurrentRow == null)
                return;
            DataGridViewRow r = gridMedicines.CurrentRow;
            selectedId = (int)r.Cells["id"].Value;
            txtName.Text = (string)r.Cells["name"].Value;
            cmbIngredient.SelectedIndex = cmbIngredient.FindStringExact((string)r.Cells["ingredient"].Value);
            txtStrength.Text = (string)r.Cells["strength"].Value;
            cmbForm.SelectedIndex = cmbForm.FindStringExact((string)r.Cells["form"].Value);
            chkPrescription.Checked = (bool)r.Cells["requires_prescription"].Value;
            chkShortage.Checked = (bool)r.Cells["in_shortage"].Value;
            numReorder.Value = (int)r.Cells["reorder_level"].Value;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            selectedId = 0;
            gridMedicines.ClearSelection();
            txtName.Clear();
            txtStrength.Clear();
            chkPrescription.Checked = false;
            chkShortage.Checked = false;
            numReorder.Value = 5;
            cmbForm.SelectedIndex = 0;
            txtName.Focus();
        }

        bool Checkinput()
        {
            if (txtName.Text.Trim() == "" || txtStrength.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the name and the strength.");
                return false;
            }
            if (cmbIngredient.SelectedValue == null || cmbForm.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose the active ingredient and the form.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Checkinput())
                return;
            try
            {
                ctrl.AddMedicine(txtName.Text.Trim(), (int)cmbIngredient.SelectedValue,
                    txtStrength.Text.Trim(), cmbForm.Text, chkPrescription.Checked, chkShortage.Checked, (int)numReorder.Value);
            }
            catch
            {
                MessageBox.Show("Could not add the medicine. Please try again.");
                return;
            }
            MessageBox.Show("Medicine added.");
            LoadMedicines();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a medicine from the list first.");
                return;
            }
            if (!Checkinput()) return;
            try
            {
                ctrl.UpdateMedicine(selectedId, txtName.Text.Trim(), (int)cmbIngredient.SelectedValue,
                    txtStrength.Text.Trim(), cmbForm.Text,
                    chkPrescription.Checked, chkShortage.Checked, (int)numReorder.Value);
            }
            catch
            {
                MessageBox.Show("Could not save the changes. Please try again.");
                return;
            }
            MessageBox.Show("Saved.");
            LoadMedicines();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select a medicine from the list first.");
                return;
            }
            if (MessageBox.Show("Delete this medicine?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                ctrl.DeleteMedicine(selectedId);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)   // foreign key violation
                    MessageBox.Show("This medicine is in use (stock, reservations, orders, alerts or alternatives), so it can't be deleted.");
                else
                    MessageBox.Show("Could not delete the medicine. Please try again.");
                return;
            }
            MessageBox.Show("Medicine deleted.");
            btnClear_Click(null, null);
            LoadMedicines();
        }

        private void btnAddIngredient_Click(object sender, EventArgs e)
        {
            string n = txtNewIngredient.Text.Trim();
            if (n == "")
            {
                MessageBox.Show("Please enter the ingredient name.");
                return;
            }
            bool added;
            try { added = ctrl.AddIngredient(n); }
            catch { MessageBox.Show("Could not add the ingredient. Please try again."); return; }

            if (!added)
            {
                MessageBox.Show("This ingredient already exists.");
                return;
            }
            txtNewIngredient.Clear();
            LoadIngredients();
            cmbIngredient.SelectedIndex = cmbIngredient.FindStringExact(n);   // pick the new one
            MessageBox.Show("Ingredient added.");
        }




        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
