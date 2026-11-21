// Forms/Patient/ProfileForm.cs  - Nour (Member 2)
// Update name, phone and preferred area
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ProfileForm : Form
    {
        PatientController ctrl = new PatientController();

        public ProfileForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
