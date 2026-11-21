// Forms/Pharmacist/PharmacyReservationsForm.cs  - Mohamed (Member 3)
// Active reservations: reject, or collect with prescription (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class PharmacyReservationsForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public PharmacyReservationsForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PharmacistController
    }
}
