// Forms/Distributor/ReportsForm.cs  - Eyad (Member 4)
// R1, R3, R4, R5 with charts
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ReportsForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public ReportsForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in DistributorController
    }
}
