// Forms/Patient/SearchForm.cs  - Nour (Member 2)
// Search by brand or ingredient, area filter, stock per pharmacy, alternatives (guests too)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class SearchForm : Form
    {
        PatientController ctrl = new PatientController();

        public SearchForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();
            if (text == "")
            {
                MessageBox.Show("Type a medicine name or an active ingredient.");
                return;
            }

            DataTable meds = ctrl.SearchMedicine(text);
            dataGridView1.DataSource = meds;

            dataGridView1.Columns["medicine_id"].Visible = false;
            dataGridView1.Columns["requires_prescription"].Visible = false;
            dataGridView1.Columns["in_shortage"].Visible = false;

            dataGridView1.Columns["name"].HeaderText = "Medicine";
            dataGridView1.Columns["ingredient"].HeaderText = "Active ingredient";
            dataGridView1.Columns["strength"].HeaderText = "Strength";
            dataGridView1.Columns["form"].HeaderText = "Form";

            if (meds.Rows.Count ==0)
            {
                MessageBox.Show("No medicines found.");
            }
        }

        private void SearchForm_Load(object sender, EventArgs e)
        {
            DataTable areas = ctrl.GetAreas();

            DataRow allAreasRow = areas.NewRow();
            allAreasRow["area_id"] = DBNull.Value;
            allAreasRow["name"] = "All areas";
            allAreasRow["city"] = "";

            areas.Rows.InsertAt(allAreasRow, 0);
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
