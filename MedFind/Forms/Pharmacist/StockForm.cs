// Forms/Pharmacist/StockForm.cs  - Mohamed (Member 3)
// Add and update stock; reserved column; low stock and expiry warnings
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class StockForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public StockForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PharmacistController
    }
}
