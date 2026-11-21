// Forms/Patient/AlternativesForm.cs  - Nour (Member 2)
// Admin: link medicines with the same ingredient and strength
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class AlternativesForm : Form
    {
        PatientController ctrl = new PatientController();

        public AlternativesForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
