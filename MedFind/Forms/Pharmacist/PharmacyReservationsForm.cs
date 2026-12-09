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

        private void PharmacyReservationsForm_Load(object sender, EventArgs e)
        {
            LoadReservations();
        }

        private void LoadReservations()
        {
            dgvReservations.DataSource = ctrl.GetActiveReservations();
            foreach (string c in new[] { "reservation_id", "medicine_id", "requires_prescription",
                                 "batch_no", "status", "shown_status" })
                dgvReservations.Columns[c].Visible = false;
            dgvReservations.Columns["patient"].HeaderText = "Patient";
            dgvReservations.Columns["phone"].HeaderText = "Phone";
            dgvReservations.Columns["medicine"].HeaderText = "Medicine";
            dgvReservations.Columns["note"].HeaderText = "Note";
            dgvReservations.Columns["batch"].HeaderText = "Batch";
            dgvReservations.Columns["quantity"].HeaderText = "Boxes";
            dgvReservations.Columns["created_at"].HeaderText = "Reserved on";
            dgvReservations.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            dgvReservations.Columns["deadline"].HeaderText = "Pick up before";
            dgvReservations.Columns["deadline"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
        }

        private void btnCollect_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null) { MessageBox.Show("Please select a reservation first."); return; }
            var r = dgvReservations.CurrentRow;
            int resId = (int)r.Cells["reservation_id"].Value;
            int medId = (int)r.Cells["medicine_id"].Value;
            int qty = (int)r.Cells["quantity"].Value;
            bool rx = (bool)r.Cells["requires_prescription"].Value;

            string doctor = null; DateTime? rxDate = null;
            if (rx)
            {
                if (txtDoctor.Text.Trim() == "") { MessageBox.Show("Please enter the doctor's name."); return; }
                doctor = txtDoctor.Text.Trim();
                rxDate = dtpPrescription.Value.Date;
            }
            if (ctrl.CollectReservation(resId, medId, qty, doctor, rxDate))
                MessageBox.Show("Reservation collected.");
            else
                MessageBox.Show("This reservation can no longer be collected.");
            LoadReservations();
      
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (dgvReservations.CurrentRow == null) { MessageBox.Show("Please select a reservation first."); return; }
            int resId = (int)dgvReservations.CurrentRow.Cells["reservation_id"].Value;
            if (ctrl.RejectReservation(resId) > 0) MessageBox.Show("Reservation rejected.");
            else MessageBox.Show("This reservation can no longer be rejected.");
            LoadReservations();
        }

        private void btnRefresh_Click(object sender, EventArgs e) { LoadReservations(); }
    }
}
