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
            
            meds.Columns.Add("notes", typeof(string));
            foreach (DataRow r in meds.Rows)
            {
                string notes = "";
                if (Convert.ToBoolean(r["requires_prescription"]))
                    notes = "Prescription required";
                if (Convert.ToBoolean(r["in_shortage"]))
                {
                    if (notes != "") notes += ", ";
                    notes += "Nationwide shortage";
                }
                r["notes"] = notes;
            }

            dataGridView1.DataSource = meds;

            dataGridView1.Columns["medicine_id"].Visible = false;
            dataGridView1.Columns["requires_prescription"].Visible = false;
            dataGridView1.Columns["in_shortage"].Visible = false;

            dataGridView1.Columns["name"].HeaderText = "Medicine";
            dataGridView1.Columns["ingredient"].HeaderText = "Active ingredient";
            dataGridView1.Columns["strength"].HeaderText = "Strength";
            dataGridView1.Columns["form"].HeaderText = "Form";
            dataGridView1.Columns["notes"].HeaderText = "Notes";

            if (meds.Rows.Count ==0)
            {
                dataGridView2.DataSource = null;         
                label4.Text = "Pharmacies with stock";
                label5.Text = "";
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

            comboBox1.DataSource = areas;
            comboBox1.DisplayMember = "name"; //tells the dropdown which column to show
            comboBox1.ValueMember = "area_id"; //Tells it which column is the hidden value.
            //When the user picks "Dokki", comboBox1.SelectedValue gives 1, not the word "Dokki".
            //For "All areas", it gives DBNull.Value.

            if (Session.AreaId.HasValue)
            {
                comboBox1.SelectedValue = Session.AreaId.Value;
                //For patients, selects their preferred area automatically,
                //so their search starts filtered to where they live
            }


        }

        private void LoadStock(int medicineId, string medicineName)
        {
            // area from the dropdown: null means "All areas"
            int? areaId = null;
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue != DBNull.Value)
                areaId = Convert.ToInt32(comboBox1.SelectedValue);

            DataTable stock = ctrl.GetStockForMedicine(medicineId, areaId);
            dataGridView2.DataSource = stock;

            dataGridView2.Columns["pharmacy_id"].Visible = false;

            dataGridView2.Columns["pharmacy"].HeaderText = "Pharmacy";
            dataGridView2.Columns["area"].HeaderText = "Area";
            dataGridView2.Columns["address"].HeaderText = "Address";
            dataGridView2.Columns["phone"].HeaderText = "Phone";
            dataGridView2.Columns["available"].HeaderText = "Available";
            dataGridView2.Columns["price"].HeaderText = "Price (EGP)";
            dataGridView2.Columns["avg_rating"].HeaderText = "Rating";

            label4.Text = "Pharmacies with " + medicineName + ":";

            if (stock.Rows.Count == 0)
            {
                if (areaId.HasValue)
                    label5.Text = "Not available in this area. Check the alternatives below, or use Notify me.";
                else
                    label5.Text = "Not available in any pharmacy right now. Check the alternatives below.";
            }
            else
            {
                label5.Text = "";      // clear the old message when there are results
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            string name = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            LoadStock(medicineId, name);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // nothing to reload until a medicine is selected
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            string name = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            LoadStock(medicineId, name);
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
