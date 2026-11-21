// Forms/Patient/AlertsForm.cs  - Nour (Member 2)
// My availability alerts and notifications
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class AlertsForm : Form
    {
        PatientController ctrl = new PatientController();

        public AlertsForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
