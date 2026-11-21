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

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
