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
            LoadAll();
        }

        private void LoadAll()
        {
            //back in stock: one row per alert and pharmacy that has the medicine
            
            DataTable t = ctrl.GetNotifications();
            t.Columns.Add("price", typeof(string));
            foreach (DataRow r in t.Rows)
            {
                decimal min = Convert.ToDecimal(r["min_price"]);
                decimal max = Convert.ToDecimal(r["max_price"]);
                if (min == max)
                    r["price"] = min.ToString("0.00");
                else
                    r["price"] = min.ToString("0.00") + " - " + max.ToString("0.00");
            }

            dataGridView1.DataSource = t;
            dataGridView1.Columns["alert_id"].Visible = false;
            dataGridView1.Columns["medicine_id"].Visible = false;
            dataGridView1.Columns["pharmacy_id"].Visible = false;
            dataGridView1.Columns["min_price"].Visible = false;
            dataGridView1.Columns["max_price"].Visible = false;
            dataGridView1.Columns["max_batch_available"].Visible = false;
            dataGridView1.Columns["name"].HeaderText = "Medicine";
            dataGridView1.Columns["strength"].HeaderText = "Strength";
            dataGridView1.Columns["area"].HeaderText = "Area";
            dataGridView1.Columns["pharmacy"].HeaderText = "Pharmacy";
            dataGridView1.Columns["available"].HeaderText = "Available";
            dataGridView1.Columns["price"].HeaderText = "Price (EGP)";

            //alerts that are still waiting

            //will directly put the returned datatable from GetMyAlerts() into the
            //datagrid since I dont need to add columns

            dataGridView2.DataSource = ctrl.GetMyAlerts();
            dataGridView2.Columns["alert_id"].Visible = false;
            dataGridView2.Columns["name"].HeaderText = "Medicine";
            dataGridView2.Columns["strength"].HeaderText = "Strength";
            dataGridView2.Columns["area"].HeaderText = "Area";
            dataGridView2.Columns["created_at"].HeaderText = "Asked on";
            dataGridView2.Columns["created_at"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Choose a notification first.");
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            int alertId = Convert.ToInt32(row.Cells["alert_id"].Value);
            int pharmacyId = Convert.ToInt32(row.Cells["pharmacy_id"].Value);
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            int maxQty = Convert.ToInt32(row.Cells["max_batch_available"].Value);
            string pharmacy = row.Cells["pharmacy"].Value.ToString();
            string medicine = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            ReserveForm f = new ReserveForm(pharmacyId, pharmacy, medicineId, medicine, maxQty, alertId);
            f.ShowDialog();
            LoadAll();      // after reserving the alert is closed, so it disappears
        }

        private void btnDismiss_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Choose a notification first.");
                return;
            }

            int alertId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["alert_id"].Value);
            ctrl.RemoveAlert(alertId); // sets the alert's 'active' = 0 so it doesn't show in notifications
            MessageBox.Show("Notification dismissed.");
            LoadAll();
        }

        private void btnCancelAl_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Choose an alert first.");
                return;
            }
            int alertId = Convert.ToInt32(dataGridView2.CurrentRow.Cells["alert_id"].Value);
            ctrl.RemoveAlert(alertId);
            MessageBox.Show("Alert cancelled.");
            LoadAll();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
