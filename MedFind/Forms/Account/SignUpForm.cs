// Forms/Account/SignUpForm.cs  - Kareem (Member 1)
// Patient, pharmacist (with pharmacy) or distributor sign up (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class SignUpForm : Form
    {
        AccountController ctrl = new AccountController();

        public SignUpForm()
        {
            InitializeComponent();
            this.Load += SignUpForm_Load;

        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {
            cmbArea.DataSource = ctrl.GetAreas();
            cmbArea.DisplayMember = "Name";
            cmbArea.ValueMember = "area_id";

            cmbPharmacy.DataSource = ctrl.GetApprovedPharmacies();
            cmbPharmacy.DisplayMember = "label";
            cmbPharmacy.ValueMember = "pharmacy_id";

            cmbRole.SelectedIndexChanged += FieldsChanged;
            rdoNew.CheckedChanged += FieldsChanged;
            rdoJoin.CheckedChanged += FieldsChanged;
            btnSignUp.Click += btnSignUp_Click;
            btnCancel.Click += btnCancel_Click;

            cmbRole.SelectedIndex = 0;
            UpdateFields();
        }

        private void FieldsChanged(object sender, EventArgs e)
        {
            UpdateFields();
        }

        private void UpdateFields()
        {
            string role = cmbRole.Text;
            bool isPatient = role == "Patient";
            bool isPharmacist = role == "Pharmacist";
            bool isDistributor = role == "Distributor";
            bool join = isPharmacist && rdoJoin.Checked;
            bool newPharmacy = isPharmacist && rdoNew.Checked;

            lblName.Text = isDistributor ? "Company Name:" : "Full Name: ";
            pnlPhone.Visible = !join;
            pnlArea.Visible = isPatient || newPharmacy;
            pnlChoice.Visible = isPharmacist;
            pnlJoin.Visible = join;
            pnlNew.Visible = newPharmacy;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string name = txtFullName.Text.Trim();
            string role = cmbRole.Text;

            if(username == "" || txtPassword.Text == "" || name == "")
            {
                MessageBox.Show("Please fill in all the required fields.");
                return;
            }
            if(txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            bool join = role == "Pharmacist" && rdoJoin.Checked;
            bool newPharmacy = role == "Pharmacist" && rdoNew.Checked;

            if(join && cmbPharmacy.SelectedValue == null)
            {
                MessageBox.Show("There are no approved pharmacies yet. Register a new pharmacy instead.");
                return;
            }
            if(newPharmacy && (txtPharmacyName.Text.Trim() == "" || txtAddress.Text.Trim() == ""))
            {
                MessageBox.Show("Please enter the Pharmacy name and address.");
                return;
            }
            string error;
            try
            {
                if (role == "Patient")
                    error = ctrl.SignUpPatient(username, txtPassword.Text, (int)cmbArea.SelectedValue, name, txtPhone.Text.Trim());
                else if (role == "Distributor")
                    error = ctrl.SignUpDistributor(username, txtPassword.Text, name,  txtPhone.Text.Trim());
                else if (join)
                    error = ctrl.SignUpPharmacistJoin(username, txtPassword.Text, name, (int)cmbPharmacy.SelectedValue);
                else
                    error = ctrl.SignUpPharmacistNew(username, txtPassword.Text, name,
                                  txtPharmacyName.Text.Trim(), txtAddress.Text.Trim(),
                                  (int)cmbArea.SelectedValue, txtPhone.Text.Trim(),
                                  txtHours.Text.Trim());
            }
            catch
            {
                MessageBox.Show("Something went wrong while creating the account.");
                return;

            }
            if(error != null)
            {
                MessageBox.Show(error);
                return;
            }

            MessageBox.Show(role == "Patient" ? "Account Created. You can log in now" : "Account created. You can log in after admin approves.");
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
