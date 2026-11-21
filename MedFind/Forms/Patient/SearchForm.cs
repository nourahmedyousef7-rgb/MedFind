// Forms/Patient/SearchForm.cs  - Nour (Member 2)
// Search by brand or ingredient, area filter, stock per pharmacy, alternatives (guests too)
using System;
using System.Data;
using System.Windows.Forms;

namespace MedFind
{
    public partial class SearchForm : Form
    {
        PatientController ctrl = new PatientController();

        public SearchForm()
        {
            InitializeComponent();
        }

        // TODO: add event handlers here; all SQL goes in PatientController
    }
}
