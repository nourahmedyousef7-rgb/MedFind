// Forms/Distributor/IncomingOrdersForm.cs  - Eyad (Member 4)
// Accept with delivery date, reject, ship (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class IncomingOrdersForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public IncomingOrdersForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in DistributorController
    }
}
