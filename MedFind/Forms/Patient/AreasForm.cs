// Forms/Patient/AreasForm.cs  - Nour (Member 2)
// Admin: add, edit and delete areas
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class AreasForm : Form
    {
        PatientController ctrl = new PatientController();

        public AreasForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
