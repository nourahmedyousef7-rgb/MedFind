using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedFind
{
    public partial class RateForm : Form
    {
        PatientController ctrl = new PatientController();
        int reservationId;
        public RateForm(int reservationId, string medicine, string pharmacy)
        {
            InitializeComponent();
            this.reservationId = reservationId;

            label1.Text = "Rate " + pharmacy + " for your " + medicine;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string comment = textBox1.Text.Trim();
            if (comment == "")
                comment = null;

            int ratingAdded = ctrl.AddRating(reservationId, (int)numStars.Value, comment);

            if (ratingAdded == 0)
                MessageBox.Show("This reservation cannot be rated.");
            else
                MessageBox.Show("Thanks, your rating was saved.");

            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
