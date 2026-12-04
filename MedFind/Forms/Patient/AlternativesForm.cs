// Forms/Patient/AlternativesForm.cs  - Nour (Member 2)
// Admin: link medicines with the same ingredient and strength
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class AlternativesForm : Form
    {
        PatientController ctrl = new PatientController();

        public AlternativesForm()
        {
            InitializeComponent();
            //filling the box (DataSource) instantly triggers my code, since it calls SelectedIndexChanged
            //so the box must already know which column is the value before I fill it.

            comboBox1.DisplayMember = "display";
            comboBox1.ValueMember = "medicine_id";
            comboBox1.DataSource = ctrl.GetMedicines(); //calls selectedIndexChaged which calls LoadGrids()
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        void LoadGrids()
        {
            int medId = (int)comboBox1.SelectedValue;

            dataGridView1.DataSource = ctrl.GetLinkedAlternatives(medId);
            dataGridView2.DataSource = ctrl.GetPossibleAlternatives(medId);

            SetupGrid(dataGridView1);
            SetupGrid(dataGridView2);
        }

        void SetupGrid(DataGridView g)
        {
            g.Columns["medicine_id"].Visible = false;   // hidden, but the buttons still read it
            g.Columns["name"].HeaderText = "Medicine";
            g.Columns["ingredient"].HeaderText = "Active ingredient";
            g.Columns["strength"].HeaderText = "Strength";
            g.Columns["form"].HeaderText = "Form";
            g.ClearSelection();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrids();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a medicine from the possible alternatives.");
                return;
            }
            int medId = (int)comboBox1.SelectedValue;
            int altId = (int)dataGridView2.SelectedRows[0].Cells["medicine_id"].Value;

            if (ctrl.LinkAlternative(medId, altId) == 2)  // 2 rows = both directions saved
                MessageBox.Show("Linking succeeded.");
            else
                MessageBox.Show("These medicines are already linked.");

            LoadGrids();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an alternative to unlink.");
                return;
            }

            DialogResult r = MessageBox.Show("Unlink these medicines?", "Confirm", MessageBoxButtons.YesNo);
            if (r != DialogResult.Yes)
                return;

            int medId = (int)comboBox1.SelectedValue;
            int altId = (int)dataGridView1.SelectedRows[0].Cells["medicine_id"].Value;

            if (ctrl.UnlinkAlternative(medId, altId) > 0) // > 0 rows = at least one direction removed
                MessageBox.Show("Unlinking succeeded.");
            else
                MessageBox.Show("These medicines weren't linked.");

            LoadGrids();
        }
    }
}
