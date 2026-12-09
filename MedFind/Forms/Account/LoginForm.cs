// Forms/Account/LoginForm.cs  - Kareem (Member 1)
// Username and password; fills Session and opens the role's menu
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class LoginForm : Form
    {
        AccountController ctrl = new AccountController();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if( username == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter your username and password");
                return;
            }
            string error;
            try
            {
                error = ctrl.Login(username, txtPassword.Text);
            }
            catch
            {
                MessageBox.Show("Could not reach the database. Please try again.");
                return;
            }

            if(error != null)
            {
                MessageBox.Show(error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
