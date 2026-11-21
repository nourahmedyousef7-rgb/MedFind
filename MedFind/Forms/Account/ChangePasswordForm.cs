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

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
