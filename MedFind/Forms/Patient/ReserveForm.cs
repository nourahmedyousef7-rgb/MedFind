// Forms/Patient/ReserveForm.cs  - Nour (Member 2)
// Choose quantity and reserve at the selected pharmacy
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ReserveForm : Form
    {
        PatientController ctrl = new PatientController();

        public ReserveForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
