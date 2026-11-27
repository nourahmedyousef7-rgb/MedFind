// Forms/Account/ChangePasswordForm.cs  - Kareem (Member 1)
// Check the old password, save the new one
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ChangePasswordForm : Form
    {
        AccountController ctrl = new AccountController();

        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOld.Text;
            string newPassword = txtNew.Text;
            string confirm = txtConfirm.Text;

            if(oldPassword == "" || newPassword == "" ||  confirm == "")
            {
                MessageBox.Show("Fill in all three boxes.");
                return;
            }

            if(newPassword.Length<6)
            {
                MessageBox.Show("The new password must be at least 6 characters.");
                return;
            }

            if(newPassword != confirm)
            {
                MessageBox.Show("The passwords must match.");
                txtConfirm.Clear();
                txtConfirm.Focus();
                return;
            }

            if (newPassword == oldPassword)
            {
                MessageBox.Show("The new password must be different from the current one.");
                return;
            }

            string error = ctrl.ChangePassword(oldPassword, newPassword);
            if (error != null)
            {
                MessageBox.Show(error);
                txtOld.Clear();
                txtOld.Focus();
                return;
            }

            MessageBox.Show("Password changed. Use the new one next time you log in.");
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
