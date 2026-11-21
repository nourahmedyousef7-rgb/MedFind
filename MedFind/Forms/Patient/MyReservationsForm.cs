// Forms/Patient/MyReservationsForm.cs  - Nour (Member 2)
// View reservations, cancel active ones, rate collected ones
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class MyReservationsForm : Form
    {
        PatientController ctrl = new PatientController();

        public MyReservationsForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
