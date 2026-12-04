// Forms/Patient/ReportR2Form.cs  - Nour (Member 2)
// Report R2
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MedFind
{
    public partial class ReportR2Form : Form
    {
        PatientController ctrl = new PatientController();

        public ReportR2Form()
        {
            InitializeComponent();
            dateTimePicker1.Value = DateTime.Today.AddMonths(-6);   // default range: last 6 months
            dateTimePicker2.Value = DateTime.Today;
            LoadReport();
        }

        // fills the table and the chart for the chosen date range
        void LoadReport()
        {
            if (dateTimePicker1.Value.Date > dateTimePicker2.Value.Date)
            {
                MessageBox.Show("The start date must be before the end date.");
                return;
            }

            DataTable t = ctrl.GetMostReservedMedicines(dateTimePicker1.Value, dateTimePicker2.Value);

            if (t.Rows.Count == 0)
            {
                dataGridView1.DataSource = null; 
                chart1.Series.Clear();        
                MessageBox.Show("No reservations in this date range.");
                return;
            }

            //tazbeet el table
            dataGridView1.DataSource = t;
            dataGridView1.Columns["name"].HeaderText = "Medicine";
            dataGridView1.Columns["strength"].HeaderText = "Strength";
            dataGridView1.Columns["form"].HeaderText = "Form";
            dataGridView1.Columns["reservations"].HeaderText = "Reservations";
            dataGridView1.Columns["units"].HeaderText = "Boxes reserved";
            dataGridView1.ClearSelection();

            //tazbeet el chart

            //remove old bars
            chart1.Series.Clear();

            //one set of bars "series" for this report
            Series s = new Series("Reservations");
            s.ChartType = SeriesChartType.Column;   //Column -> vertical bars
            s.IsVisibleInLegend = false;            //no color key since there's only one set of bars

            //one bar per row: label under the bar, height = number of reservations
            foreach (DataRow r in t.Rows)
                s.Points.AddXY( (r["name"] + " " + r["strength"] + " " + r["form"]) , r["reservations"]);
            chart1.Series.Add(s);

            chart1.ChartAreas[0].AxisX.Interval = 1;            //show every medicine name
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;  //tilt names so they fit

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}
