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
        int PharmacyId, mediicineId;
        int? alertId;
        public ReserveForm(int pharmacyId, string pharmacyName, int medicineId,
                       string medicineName, int maxQty, int? alertId)
        {
            InitializeComponent();

        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
