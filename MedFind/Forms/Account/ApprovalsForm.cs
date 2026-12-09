// Forms/Account/ApprovalsForm.cs  - Kareem (Member 1)
// Pending pharmacies and distributors: approve or reject
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ApprovalsForm : Form
    {
        AccountController ctrl = new AccountController();

        public ApprovalsForm()
        {
            InitializeComponent();
        }

        void LoadLists()
        {
            gridPharmacies.DataSource = ctrl.GetPendingPharmacies();
            gridPharmacists.DataSource = ctrl.GetPendingPharmacists();
            gridDistributors.DataSource = ctrl.GetPendingDistributors();

            gridPharmacies.Columns["id"].Visible = false;
            gridPharmacists.Columns["id"].Visible = false;
            gridDistributors.Columns["id"].Visible = false;

            gridPharmacies.Columns["name"].HeaderText = "Pharmacy";
            gridPharmacies.Columns["address"].HeaderText = "Address";
            gridPharmacies.Columns["area"].HeaderText = "Area";
            gridPharmacies.Columns["phone"].HeaderText = "Phone";

            gridPharmacists.Columns["full_name"].HeaderText = "Full Name";
            gridPharmacists.Columns["username"].HeaderText = "Username";
            gridPharmacists.Columns["pharmacy"].HeaderText = "Pharmacy";
            gridPharmacists.Columns["area"].HeaderText = "Area";

            gridDistributors.Columns["company_name"].HeaderText = "Company";
            gridDistributors.Columns["username"].HeaderText = "Username";
            gridDistributors.Columns["phone"].HeaderText = "Phone";
        }

        private void ApprovalsForm_Load(object sender, EventArgs e)
        {
            LoadLists();
        }


        void Decide(int status)
        {
            DataGridView g;
            if (tabs.SelectedTab == tabPharmacies)
                g = gridPharmacies;
            else if (tabs.SelectedTab == tabPharmacists)
                g = gridPharmacists;
            else 
                g= gridDistributors;
            if(g.CurrentRow == null)
            {
                MessageBox.Show("Select a row first.");
                return;
            }
            int id = (int)g.CurrentRow.Cells["id"].Value;
            int n;
            try
            {
                if (g == gridPharmacies)
                    n = ctrl.SetPharmacyApproval(id, status);
                else if (g == gridPharmacists)
                    n = ctrl.SetPharmacistApproval(id, status);
                else
                    n = ctrl.SetDistributorApproval(id, status);
            }
            catch
            {
                MessageBox.Show("Something went wrong, Please try again.");
                return;
            }
            if (n == 0)
                MessageBox.Show("This request was already handled.");
            else if (status == 1)
                MessageBox.Show("Approved.");
            else
                MessageBox.Show("Rejected.");

            LoadLists();
        }
        private void btnApprove_Click(object sender, EventArgs e)
        {
            Decide(1);
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            Decide(2);
        }
        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
