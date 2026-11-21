// Forms/Account/SignUpForm.cs  - Kareem (Member 1)
// Patient, pharmacist (with pharmacy) or distributor sign up (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class SignUpForm : Form
    {
        AccountController ctrl = new AccountController();

        public SignUpForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
