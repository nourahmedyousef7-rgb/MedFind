// Forms/Distributor/ReportsForm.cs  - Eyad (Member 4)
// R1, R3, R4, R5 with charts
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MedFind
{
    public partial class ReportsForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void cboOverview_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadR5();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadR1();
            LoadR3();
            LoadR4();
            cboOverview.SelectedIndex = 0;
        }

        // Draws one series on a chart from a DataTable
        void ShowChart(Chart chart, string seriesName, SeriesChartType type,
                       DataTable t, string xColumn, string yColumn)
        {
            chart.Series.Clear();
            Series s = chart.Series.Add(seriesName);
            s.ChartType = type;
            s.IsValueShownAsLabel = true;                                // numbers on the bars
            foreach (DataRow r in t.Rows)
                s.Points.AddXY(r[xColumn], r[yColumn]);
            chart.ChartAreas[0].AxisX.Interval = 1;                      // show every name
            chart.ChartAreas[0].AxisX.IsReversed = (type == SeriesChartType.Bar);   // biggest on top
            chart.Legends[0].Enabled = (type == SeriesChartType.Pie);    // legend only for pie
        }

        // Sets the grid column titles in order
        void SetHeaders(DataGridView grid, params string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
                grid.Columns[i].HeaderText = headers[i];
        }

        // R1: medicines out of stock per area
        void LoadR1()
        {
            DataTable t = ctrl.ReportOutOfStockPerArea();
            ShowChart(chartR1, "Medicines out of stock", SeriesChartType.Bar, t, "area", "missing");
            dgvR1.DataSource = t;
            SetHeaders(dgvR1, "Area", "Medicines out of stock");
        }

        // R3: reservation completion rate per pharmacy
        void LoadR3()
        {
            DataTable t = ctrl.ReportCompletionRate();
            ShowChart(chartR3, "Completion rate (%)", SeriesChartType.Bar, t, "pharmacy", "completion_rate");
            dgvR3.DataSource = t;
            SetHeaders(dgvR3, "Pharmacy", "Reservations", "Collected", "Completion rate (%)");
        }

        // R4: on-time delivery per distributor
        void LoadR4()
        {
            DataTable t = ctrl.ReportOnTimeDelivery();
            ShowChart(chartR4, "On-time rate (%)", SeriesChartType.Column, t, "distributor", "on_time_rate");
            dgvR4.DataSource = t;
            SetHeaders(dgvR4, "Distributor", "Delivered orders", "On time", "Late", "On-time rate (%)");
        }

        // R5: system overview, one of three small reports chosen in the combo box
        void LoadR5()
        {
            if (cboOverview.SelectedIndex < 0) return;
            DataTable t;
            if (cboOverview.SelectedIndex == 0)
            {
                t = ctrl.ReportUsersPerRole();
                ShowChart(chartR5, "Users", SeriesChartType.Pie, t, "role", "users");
                dgvR5.DataSource = t;
                SetHeaders(dgvR5, "Role", "Users");
            }
            else if (cboOverview.SelectedIndex == 1)
            {
                t = ctrl.ReportPharmaciesPerArea();
                ShowChart(chartR5, "Pharmacies", SeriesChartType.Column, t, "area", "pharmacies");
                dgvR5.DataSource = t;
                SetHeaders(dgvR5, "Area", "Approved pharmacies");
            }
            else
            {
                t = ctrl.ReportReservationsPerMonth();
                ShowChart(chartR5, "Reservations", SeriesChartType.Column, t, "month", "reservations");
                dgvR5.DataSource = t;
                SetHeaders(dgvR5, "Month", "Reservations");
            }
        }
    }
}
