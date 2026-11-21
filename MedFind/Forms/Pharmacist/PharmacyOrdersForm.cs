// Forms/Pharmacist/PharmacyOrdersForm.cs  - Mohamed (Member 3)
// My orders; confirm receipt (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class PharmacyOrdersForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public PharmacyOrdersForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PharmacistController
    }
}
