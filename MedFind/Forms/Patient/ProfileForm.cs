// Forms/Patient/ProfileForm.cs  - Nour (Member 2)
// Update name, phone and preferred area
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MedFind
{
    public partial class ProfileForm : Form
    {
        PatientController ctrl = new PatientController();

        public ProfileForm()
        {
            InitializeComponent();

            // area dropdown: names shown, area_id kept
            comboBox1.DataSource = ctrl.GetAreas();
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "area_id";

            // fill the boxes with the current profile
            DataTable t = ctrl.GetProfile();
            if (t.Rows.Count == 0) return;
            textBox1.Text = t.Rows[0]["full_name"].ToString();
            textBox2.Text = t.Rows[0]["phone"].ToString();
            if (t.Rows[0]["area_id"] != DBNull.Value)
                comboBox1.SelectedValue = (int)t.Rows[0]["area_id"];
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string phone = textBox2.Text.Trim();
            if (name == "")
            {
                MessageBox.Show("Enter your full name.");
                return;
            }
            if (phone == "") phone = null;          // phone is optional

            int areaId = (int)comboBox1.SelectedValue;
            if (ctrl.UpdateProfile(name, phone, areaId))
            {
                Session.AreaId = areaId;            // search now starts in the new area
                MessageBox.Show("Profile saved.");
                Close();
            }
            else
                MessageBox.Show("Your profile couldn't be saved.");
        }
    }
}
