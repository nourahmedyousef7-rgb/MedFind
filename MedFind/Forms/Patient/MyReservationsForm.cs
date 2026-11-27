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
            LoadReservations();
        }

        private void LoadReservations()
        {
            DataTable t = ctrl.GetMyReservations();

            t.Columns.Add("shown_status", typeof(string));
            foreach(DataRow r in t.Rows)
            {
                string statusToShow = r["status"].ToString();
                if (statusToShow == "Active" && (DateTime)r["deadline"] < DateTime.Now)
                    statusToShow = "Expired";
                r["shown_status"] = statusToShow;
            }

            dataGridView1.DataSource = t;
            dataGridView1.Columns["reservation_id"].Visible = false;
            dataGridView1.Columns["status"].Visible = false;
            dataGridView1.Columns["medicine"].HeaderText = "Medicine";
            dataGridView1.Columns["strength"].HeaderText = "Strength";
            dataGridView1.Columns["pharmacy"].HeaderText = "Pharmacy";
            dataGridView1.Columns["quantity"].HeaderText = "Boxes";
            dataGridView1.Columns["created_at"].HeaderText = "Reserved on";
            dataGridView1.Columns["deadline"].HeaderText = "Pick up before";
            dataGridView1.Columns["shown_status"].HeaderText = "Status";
            dataGridView1.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            dataGridView1.Columns["deadline"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a reservation to cancel.");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["reservation_id"].Value);

            int cancelled = ctrl.CancelReservation(id);

            if (cancelled == 0)
                MessageBox.Show("This reservation can no longer be cancelled.");
            else
                MessageBox.Show("Reservation cancelled.");

            LoadReservations();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a reservation to rate.");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["reservation_id"].Value);

            // only collected reservations that haven't been rated yet
            DataTable canRate = ctrl.GetReservationsToRate();
            DataRow found = null;
            foreach (DataRow r in canRate.Rows)
                if ((int)r["reservation_id"] == id) found = r;

            if (found == null)
            {
                MessageBox.Show("You can rate a reservation once, after you've collected it.");
                return;
            }

            RateForm f = new RateForm(id, found["medicine"].ToString(), found["pharmacy"].ToString());
            f.ShowDialog();
        }
    }
}
