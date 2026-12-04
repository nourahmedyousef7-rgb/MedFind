// Forms/Account/UsersForm.cs  - Kareem (Member 1)
// List users by role, create admin, deactivate or reactivate
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class UsersForm : Form
    {
        AccountController ctrl = new AccountController();

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.AddRange(new object[] { "All", "Patient", "Pharmacist", "Distributor","Admin" });
            cmbRole.SelectedIndex = 0;
        }


        void LoadUsers()
        {
            DataTable t = ctrl.GetUsersByRole();
            t.Columns.Add("status", typeof(string));
            foreach (DataRow r in t.Rows)
                r["status"] = (bool)r["active"] ? "Active" : "Deactivated";
            DataView v = new DataView(t);
            string role = cmbRole.SelectedItem == null ? "All" : cmbRole.SelectedItem.ToString();
            if (role != "All")
                v.RowFilter = "role = '" + role + "'";
            gridUsers.DataSource = v;


            if (gridUsers.Columns.Contains("id")) gridUsers.Columns["id"].Visible = false;
            if (gridUsers.Columns.Contains("active")) gridUsers.Columns["active"].Visible = false;
            if (gridUsers.Columns.Contains("username")) gridUsers.Columns["username"].HeaderText = "Username";
            if (gridUsers.Columns.Contains("role")) gridUsers.Columns["role"].HeaderText = "Role";
            if (gridUsers.Columns.Contains("area")) gridUsers.Columns["area"].HeaderText = "Area";
            if (gridUsers.Columns.Contains("status")) gridUsers.Columns["status"].HeaderText = "Status";
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null || !gridUsers.Columns.Contains("active"))
                return;
            bool isActive = (bool)gridUsers.CurrentRow.Cells["active"].Value;
            btnToggle.Text = isActive ? "Deactivate" : "Reactivate";
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            if(gridUsers.CurrentRow == null)
            {
                MessageBox.Show("Select a user first.");
                return;
            }
            int id = (int)gridUsers.CurrentRow.Cells["id"].Value;
            if(id == Session.UserId)
            {
                MessageBox.Show("You cannot deactivate your own account.");
                return;
            }

            bool isActive = (bool)gridUsers.CurrentRow.Cells["active"].Value;
            int n;
            try
            {
                n = ctrl.SetUserActive(id, !isActive);
            }
            catch
            {
                MessageBox.Show("Something went wrong, please try again.");
                return;
            }
            if (n == 0)
            {
                MessageBox.Show("Nothing was changed");
            }
            else
                MessageBox.Show(isActive ? "User deactivated." : "User reactivated.");
            LoadUsers();
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            string user = txtNewUsername.Text.Trim();
            string pass = txtNewPassword.Text;

            if(user == "" || pass == "")
            {
                MessageBox.Show("Enter a username and password.");
                return;
            }
            if(pass != txtConfirm.Text)
            {
                MessageBox.Show("The two passwords do not match.");
                return;
            }
            int n;
            try
            {
                n = ctrl.CreateAdmin(user, pass);
            }
            catch
            {
                MessageBox.Show("Something went wrong, please try again.");
                return;
            }
            if(n==0)
            {
                MessageBox.Show("This username is already taken.");
                return;
            }
            MessageBox.Show("Admin created.");
            txtNewUsername.Clear();
            txtNewPassword.Clear();
            txtConfirm.Clear();
            LoadUsers();
        }







        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
