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
    public partial class MainForm : Form
    {
        public static MainForm Instance;
        Form current;
        bool closing;
        public MainForm()
        {
            InitializeComponent();
            Instance = this;
            this.FormClosing += MainForm_FormClosing;
            RefreshShell();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            DoLogin();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            DoSignup();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            DoChangePassword();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DoLogout();
        }

        void ShowForm(Form f)
        {
            Form old = current;
            current = null;
            if(old != null)
            {
                old.FormClosed -= OnPrevClosed;
                old.Close();
                old.Dispose();
            }
            current = f;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            f.AutoScroll = true;          //Scrollbars appear if the screen is bigger than the panel
            f.FormClosed += OnPrevClosed;
            pnlContent.Controls.Add(f);
            f.Show();
        }

        void OnPrevClosed(object sender, FormClosedEventArgs e)
        {
            if (closing || IsDisposed || sender != current)
                return;
            current = null;
            ShowHome();
        }

        void ShowHome()
        {
            switch (Session.Role)
            {
                case "Pharmacist": ShowForm(new StockForm());
                    break;
                case "Distributor": ShowForm(new IncomingOrdersForm()); 
                    break;
                case "Admin": ShowForm(new ApprovalsForm());
                    break;
                default: ShowForm(new SearchForm());
                    break;
            }
        }

        public void RefreshShell(bool gohome = true)
        {

            bool guest = Session.IsGuest;
            btnLogin.Visible = btnSignUp.Visible = guest;
            btnChangePassword.Visible = btnLogout.Visible = !guest;

            lblUser.Text = guest? "Guest": Session.Username + " (" + Session.Role + ")";

            BuildMenu();
            pnlMenu.Visible = !guest;
            if(gohome) 
                ShowHome();
        }

        void AddMenu(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.Width = 175;
            b.Height = 40;
            b.Margin = new Padding(0, 0, 0, 10);
            b.Click += MenuButton_Click;
            pnlMenu.Controls.Add(b);
        }

        Form CreateForm(string text)
        {
            switch (text)
            {
                // patient
                case "Search": return new SearchForm();
                case "My Reservations": return new MyReservationsForm();
                case "My Alerts": return new AlertsForm();
                case "Alternatives": return new AlternativesForm();
                case "Profile": return new ProfileForm();

                // pharmacist
                case "Stock": return new StockForm();
                case "Reservations": return new PharmacyReservationsForm();
                case "New Order": return new OrderForm();
                case "My Orders": return new PharmacyOrdersForm();

                // distributor
                case "Incoming Orders": return new IncomingOrdersForm();
                case "Products": return new ProductsForm();
                case "Order History": return new OrderHistoryForm();
                case "Reports": return new ReportsForm();

                // admin
                case "Approvals": return new ApprovalsForm();
                case "Users": return new UsersForm();
                case "Catalog": return new CatalogForm();
                case "Areas": return new AreasForm();
                case "Reports R1,R3-R5": return new ReportsForm();
                case "Report R2": return new ReportR2Form();
            }
            return null;
        }
        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            Form f = CreateForm(b.Text);
            if(f != null)
            {
                ShowForm(f);
            }
        }

        void BuildMenu() //this just adds buttons depending on the role
        {
            pnlMenu.Controls.Clear(); //removing the buttons of the previous user

            switch (Session.Role)
            {
                case "Patient":
                    AddMenu("Search");
                    AddMenu("My Reservations");
                    AddMenu("My Alerts");
                    AddMenu("Alternatives");
                    AddMenu("Profile");
                    break;

                case "Pharmacist":
                    AddMenu("Stock");
                    AddMenu("Reservations");
                    AddMenu("New Order");
                    AddMenu("My Orders");
                    break;

                case "Distributor":
                    AddMenu("Incoming Orders");
                    AddMenu("Products");
                    AddMenu("Order History");
                    AddMenu("Reports");
                    break;

                case "Admin":
                    AddMenu("Approvals");
                    AddMenu("Users");
                    AddMenu("Catalog");
                    AddMenu("Areas");
                    AddMenu("Alternatives");
                    AddMenu("Reports R1,R3-R5");
                    AddMenu("Report R2");
                    break;
            }
        }

        void DoLogin(bool gohome = true)
        {
            using(LoginForm f = new LoginForm())
            {
                f.ShowDialog(this);
            }
            if (!Session.IsGuest)
                RefreshShell(gohome);
        }

        void DoSignup()
        {
            using(SignUpForm f = new SignUpForm())
            {
                f.ShowDialog(this);
            }
        }

        void DoChangePassword()
        {
            using(ChangePasswordForm f = new ChangePasswordForm())
            {
                f.ShowDialog(this);
            }
        }

        void DoLogout()
        {
            Session.Clear();
            RefreshShell();
        }

        public static bool RequireLogin()
        {
            if (!Session.IsGuest)
                return true;
            Instance.DoLogin(false);
            return Session.Role == "Patient";
        }
    }
}
