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

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
