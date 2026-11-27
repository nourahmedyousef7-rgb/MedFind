// Forms/Patient/SearchForm.cs  - Nour (Member 2)
// Search by brand or ingredient, area filter, stock per pharmacy, alternatives (guests too)
using System;
using System.Data;
using System.Threading;
using System.Windows.Forms;

namespace MedFind
{
    public partial class SearchForm : Form
    {
        PatientController ctrl = new PatientController();
        int currentMedicineId;
        string currentMedicineName;

        public SearchForm()
        {
            InitializeComponent();
            Session.Role = "Patient"; Session.UserId = 1000; Session.AreaId = 1;   // TEST ONLY, remove in week 12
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

        // Fills the lower grid (dataGridView2) with every approved pharmacy that has the
        // chosen medicine available, in the area picked in the dropdown.
        // Called when the user selects a medicine in the upper grid, and again when they
        // change the area, so the list always matches both choices.
        private void LoadStock(int medicineId, string medicineName)
        {
            currentMedicineId = medicineId;
            currentMedicineName = medicineName;
            // ---------- 1. Read the area from the dropdown ----------
            // The dropdown's first row is "All areas", whose hidden value is DBNull.
            // areaId stays null in that case, and the controller's query then skips the
            // area condition (@area IS NULL) and searches every area.
            // For a real area, SelectedValue holds its area_id, so we convert it to an int.
            int? areaId = null;
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue != DBNull.Value)
                areaId = Convert.ToInt32(comboBox1.SelectedValue);

            // ---------- 2. Get the pharmacies from the database ----------
            // One row per pharmacy, read from the PharmacyAvailability and PharmacyRating views.
            // Each row has the pharmacy's details, how many boxes are available, the cheapest
            // and most expensive batch prices (min_price, max_price), the largest single batch
            // (max_batch_available), and the average rating (avg_rating, NULL if none yet).
            DataTable stock = ctrl.GetStockForMedicine(medicineId, areaId);

            // ---------- 3. Build the price text shown to the user ----------
            // Each delivery (batch) has its own printed price, so one pharmacy may sell the
            // same medicine at two prices. We add a new text column, "price", and fill it
            // row by row: a single price when all batches cost the same ("96.00"), or a
            // range when they differ ("96.00 - 104.00").
            // This is done here in C# so the SQL query stays simple.
            stock.Columns.Add("price", typeof(string));
            foreach (DataRow r in stock.Rows)
            {
                decimal min = Convert.ToDecimal(r["min_price"]);
                decimal max = Convert.ToDecimal(r["max_price"]);
                if (min == max)
                    r["price"] = min.ToString("0.00");
                else
                    r["price"] = min.ToString("0.00") + " - " + max.ToString("0.00");
            }

            // ---------- 4. Show the table in the grid ----------
            // The grid creates one column for every column in the DataTable.
            dataGridView2.DataSource = stock;

            // ---------- 5. Hide the columns the user shouldn't see ----------
            // pharmacy_id: users never see IDs, but the row keeps it so the Reserve
            //   button can tell which pharmacy was chosen.
            // min_price / max_price: already combined into the "price" text column.
            // max_batch_available: the most boxes one reservation can take (each
            //   reservation comes from a single batch). Kept for the Reserve dialog,
            //   which uses it as the maximum quantity.
            dataGridView2.Columns["pharmacy_id"].Visible = false;
            dataGridView2.Columns["min_price"].Visible = false;
            dataGridView2.Columns["max_price"].Visible = false;
            dataGridView2.Columns["max_batch_available"].Visible = false;

            // ---------- 6. Readable column titles ----------
            // Replace the database column names with the words users see.
            dataGridView2.Columns["pharmacy"].HeaderText = "Pharmacy";
            dataGridView2.Columns["area"].HeaderText = "Area";
            dataGridView2.Columns["address"].HeaderText = "Address";
            dataGridView2.Columns["phone"].HeaderText = "Phone";
            dataGridView2.Columns["available"].HeaderText = "Available";
            dataGridView2.Columns["price"].HeaderText = "Price (EGP)";
            dataGridView2.Columns["avg_rating"].HeaderText = "Rating";

            // ---------- 7. Display tweaks ----------
            // "price" was added last, so it would appear at the far right.
            // DisplayIndex is a column's position on screen; this moves Price to sit
            // right after Available. The data itself doesn't change.
            dataGridView2.Columns["price"].DisplayIndex = dataGridView2.Columns["available"].DisplayIndex + 1;

            // The rating is already rounded in the view, but SQL Server still sends it
            // with six decimal places (4.300000). "0.0" shows exactly one: 4.3.
            dataGridView2.Columns["avg_rating"].DefaultCellStyle.Format = "0.0";

            // A pharmacy nobody has rated yet has a NULL rating, which would show as an
            // empty cell. NullValue replaces it with readable text.
            dataGridView2.Columns["avg_rating"].DefaultCellStyle.NullValue = "No ratings";

            // ---------- 8. Messages above and below the grid ----------
            // label4 names the medicine whose pharmacies are listed, e.g.
            // "Pharmacies with Concor 5 mg:".
            label4.Text = "Pharmacies with " + medicineName + ":";

            // label5 explains an empty result. The wording depends on whether an area
            // was chosen: "Notify me" only makes sense for a specific area, because an
            // alert is always for one medicine in one area.
            if (stock.Rows.Count == 0)
            {
                if (areaId.HasValue)
                    label5.Text = "Not available in this area. Check the alternatives below, or use Notify me.";
                else
                    label5.Text = "Not available in any pharmacy right now. Check the alternatives below.";
            }
            else
            {
                // Clear any message left over from the previous search.
                label5.Text = "";
            }
            notifBtn.Visible = (stock.Rows.Count == 0 && areaId != null);
        }

        private void LoadAlternatives(int medicineId)
        {
            int? areaId = null;
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue != DBNull.Value)
                areaId = Convert.ToInt32(comboBox1.SelectedValue);

            dataGridView3.DataSource = ctrl.GetAlternatives(medicineId, areaId);
            dataGridView3.Columns["medicine_id"].Visible = false;
            dataGridView3.Columns["name"].HeaderText = "Medicine";
            dataGridView3.Columns["strength"].HeaderText = "Strength";
            dataGridView3.Columns["form"].HeaderText = "Form";
            dataGridView3.Columns["pharmacies"].HeaderText = "Pharmacies nearby";
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            string name = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            LoadStock(medicineId, name);
            LoadAlternatives(medicineId);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // nothing to reload until a medicine is selected
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            string name = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            LoadStock(medicineId, name);
            LoadAlternatives(medicineId);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentRow == null)
            {
                MessageBox.Show("Choose an alternative first.");
                return;
            }

            DataGridViewRow row = dataGridView3.CurrentRow;
            int medicineId = Convert.ToInt32(row.Cells["medicine_id"].Value);
            string name = row.Cells["name"].Value + " " + row.Cells["strength"].Value;

            LoadStock(medicineId, name);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Session.IsGuest)
            {
                MessageBox.Show("Log in or sign up to reserve");
                return;
            }

            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Choose a pharmacy first.");
                return;
            }

            DataGridViewRow row = dataGridView2.CurrentRow;

            int pharmacyId = Convert.ToInt32(row.Cells["pharmacy_id"].Value);
            string pharmacyName = row.Cells["pharmacy"].Value.ToString();
            int maxQty = Convert.ToInt32(row.Cells["max_batch_available"].Value);

            ReserveForm f = new ReserveForm(pharmacyId, pharmacyName, currentMedicineId, currentMedicineName, maxQty, null);

            //the patient can't click anything on the search form while the Reserve window is open.
            //The code also pauses on this line until the window closes, then continues with the next line.
            f.ShowDialog();

            LoadStock(currentMedicineId, currentMedicineName); //refresh since 'available' goes down
        }

        private void button4_Click(object sender, EventArgs e) //temp test
        {
            new MyReservationsForm().ShowDialog();
        }

        private void notifBtn_Click(object sender, EventArgs e)
        {
            if (Session.IsGuest)
            {
                MessageBox.Show("Log in or sign up to get notified.");
                return;
            }
            int areaId = Convert.ToInt32(comboBox1.SelectedValue);

            int canAddAlert = ctrl.AddAlert(currentMedicineId, areaId);

            if (canAddAlert == 0)
                MessageBox.Show("You already asked to be notified about this medicine in this area.");
            else
                MessageBox.Show("Done. You'll see it under Notifications when " +
                                 currentMedicineName + " is back in stock in this area.");
        }
    }
}
