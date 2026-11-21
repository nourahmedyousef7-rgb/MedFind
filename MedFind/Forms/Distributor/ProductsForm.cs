// Forms/Distributor/ProductsForm.cs  - Eyad (Member 4)
// Product list with available quantities
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class ProductsForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public ProductsForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in DistributorController
    }
}
