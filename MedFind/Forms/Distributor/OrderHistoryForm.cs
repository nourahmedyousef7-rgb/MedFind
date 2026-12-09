// Forms/Distributor/OrderHistoryForm.cs  - Eyad (Member 4)
// History, most ordered medicines, on-time rate
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MedFind
{
    public partial class OrderHistoryForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public OrderHistoryForm()
        {
            InitializeComponent();
        }

        private void OrderHistoryForm_Load(object sender, EventArgs e)
        {
            LoadHistory();
            LoadMostOrdered();
            ShowRate();
        }

        void LoadHistory()
        {
            DataTable t = ctrl.GetOrderHistory();
            t.Columns.Add("on_time", typeof(string));                    // the "On time?" column
            foreach (DataRow r in t.Rows)
            {
                if (r["status"].ToString() != "Received"
                    || r["received_date"] == DBNull.Value || r["delivery_date"] == DBNull.Value)
                    r["on_time"] = "-";
                else if (((DateTime)r["received_date"]).Date <= ((DateTime)r["delivery_date"]).Date)
                    r["on_time"] = "On time";
                else
                    r["on_time"] = "Late";
            }

            dgvHistory.DataSource = t;
            dgvHistory.Columns["order_id"].Visible = false;              // no IDs for users
            dgvHistory.Columns["pharmacy"].HeaderText = "Pharmacy";
            dgvHistory.Columns["order_date"].HeaderText = "Order date";
            dgvHistory.Columns["order_date"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            dgvHistory.Columns["delivery_date"].HeaderText = "Promised delivery";
            dgvHistory.Columns["delivery_date"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvHistory.Columns["received_date"].HeaderText = "Received";
            dgvHistory.Columns["received_date"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
            dgvHistory.Columns["status"].HeaderText = "Status";
            dgvHistory.Columns["on_time"].HeaderText = "On time?";

            foreach (DataGridViewRow row in dgvHistory.Rows)             // late orders in red
                if (row.Cells["on_time"].Value.ToString() == "Late")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
        }

        void LoadMostOrdered()
        {
            dgvMostOrdered.DataSource = ctrl.GetMostOrdered();
            dgvMostOrdered.Columns["name"].HeaderText = "Medicine";
            dgvMostOrdered.Columns["strength"].HeaderText = "Strength";
            dgvMostOrdered.Columns["form"].HeaderText = "Form";
            dgvMostOrdered.Columns["total_boxes"].HeaderText = "Total boxes ordered";
            dgvMostOrdered.Columns["orders"].HeaderText = "Orders";
        }

        void ShowRate()
        {
            decimal rate = ctrl.GetOnTimeRate();                         // -1 = no received orders yet
            if (rate < 0)
                lblRate.Text = "On-time delivery rate: no delivered orders yet";
            else
                lblRate.Text = "On-time delivery rate: " + rate + "%";
        }
    }
}
