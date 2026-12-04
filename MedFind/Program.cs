using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedFind
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // TEMP: pretend the admin is logged in until Kareem finishes LoginForm. Remove before committing.
            //Session.UserId = 1;
            //Session.Username = "admin";
            //Session.Role = "Admin";

            Application.Run(new MainForm());
        }
    }
}
