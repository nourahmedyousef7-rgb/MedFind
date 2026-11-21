// Forms/Pharmacist/OrderForm.cs  - Mohamed (Member 3)
// Find distributors that have a medicine and create an order (transaction)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class OrderForm : Form
    {
        PharmacistController ctrl = new PharmacistController();

        public OrderForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PharmacistController
    }
}
