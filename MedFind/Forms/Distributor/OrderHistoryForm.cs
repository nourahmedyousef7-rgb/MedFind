// Forms/Distributor/OrderHistoryForm.cs  - Eyad (Member 4)
// History, most ordered medicines, on-time rate
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class OrderHistoryForm : Form
    {
        DistributorController ctrl = new DistributorController();

        public OrderHistoryForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in DistributorController
    }
}
