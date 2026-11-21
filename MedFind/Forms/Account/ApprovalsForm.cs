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

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
