// Forms/Account/CatalogForm.cs  - Kareem (Member 1)
// Medicines and active ingredients; shortage flag and shortage list
using System;
using System.Data;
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

        // TODO: add event handlers here; all SQL goes in AccountController
    }
}
