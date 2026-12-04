// Forms/Patient/AreasForm.cs  - Nour (Member 2)
// Admin: add, edit and delete areas
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MedFind
{
    public partial class AreasForm : Form
    {
        PatientController ctrl = new PatientController();
        int selectedAreaId = 0;

        public AreasForm()
        {
            InitializeComponent();
            LoadAreas();
        }

        void LoadAreas()
        {
            DataTable t = ctrl.GetAreaList();
            dataGridView1.DataSource = t;
            dataGridView1.Columns["area_id"].Visible = false;
            dataGridView1.Columns["name"].HeaderText = "Area";
            dataGridView1.Columns["city"].HeaderText = "City";

            DataTable dt = ctrl.GetCities();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "city";
            //the list of cities grows since an admin can add an area in a city
            //that didnt exist before, once that happens that city appears in the 
            //dropdown next time

            dataGridView1.ClearSelection();
            selectedAreaId = 0;
            textBox1.Text = "";
            comboBox1.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //filling the boxes with the clicked selection
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            selectedAreaId = Convert.ToInt32(row.Cells["area_id"].Value);
            textBox1.Text = row.Cells["name"].Value.ToString();
            comboBox1.Text = row.Cells["city"].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Trim() == "" || comboBox1.Text.Trim() == "")
            {
                MessageBox.Show("Enter the area name and the city.");
                return;
            }

            string err = ctrl.AddArea(textBox1.Text.Trim(), comboBox1.Text.Trim());
            if (err != null)
            {
                MessageBox.Show(err);
                return;
            }

            MessageBox.Show("Area added.");
            LoadAreas();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedAreaId == 0)
            {
                MessageBox.Show("Select an area first.");
                return;
            }
            if (textBox1.Text.Trim() == "" || comboBox1.Text.Trim() == "")
            {
                MessageBox.Show("Enter the area name and the city.");
                return;
            }

            string err = ctrl.UpdateArea(selectedAreaId, textBox1.Text.Trim(), comboBox1.Text.Trim());
            if (err != null)
            {
                MessageBox.Show(err);
                return;
            }

            MessageBox.Show("Area updated.");
            LoadAreas();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedAreaId == 0)
            {
                MessageBox.Show("Select an area first.");
                return;
            }

            DialogResult r = MessageBox.Show("Delete this area?", "Confirm", MessageBoxButtons.YesNo);

            if (r != DialogResult.Yes)
                return;

            string err = ctrl.DeleteArea(selectedAreaId);
            if (err != null)
            {
                MessageBox.Show(err);
                return;
            }

            MessageBox.Show("Area deleted.");
            LoadAreas();
        }
    }
}
