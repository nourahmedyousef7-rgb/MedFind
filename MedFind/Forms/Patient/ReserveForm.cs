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
        int pharmacyId, medicineId;
        int? alertId;

        private void button1_Click(object sender, EventArgs e)
        {
            int resId = ctrl.Reserve(pharmacyId, medicineId, (int)numQty.Value, alertId);

            if (resId ==0)
            {
                MessageBox.Show("Not enough available. Someone may have just reserved it");
                return;
            }

            MessageBox.Show("Reserved " + numQty.Value + " boxes. Pick up before " +
                            DateTime.Now.AddHours(24).ToString("dd/MM/yyyy hh:mm tt") + ".");

            Close();
        }

        public ReserveForm(int pharmacyId, string pharmacyName, int medicineId,
                       string medicineName, int maxQty, int? alertId)
        {
            InitializeComponent();
            this.pharmacyId = pharmacyId;
            this.medicineId = medicineId;
            this.alertId = alertId;

            label1.Text = "Reserve " + medicineName + " at " + pharmacyName;

            numQty.Minimum = 1;
            numQty.Maximum = maxQty;
            numQty.Value = 1; //default qty

            label3.Text = "You can reserve up to " + maxQty + " boxes in one reservation. " +
               "Pick up within 24 hours.";
        }



        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
