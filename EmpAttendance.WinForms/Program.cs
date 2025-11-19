using System;
using System.Windows.Forms;
using EmpAttendance.WinForms.Login;


namespace EmpAttendance.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            using (var login = new LoginForm())
            {
                var dlg = login.ShowDialog();
                if (dlg != DialogResult.OK)
                    return;
            }


            var role = AppServices.Auth.PrimaryRole?.ToLowerInvariant() ?? "worker";

            switch (role)
            {
                case "admin":
                    MessageBox.Show("¬ход выполнен! Admin");
                    Application.Run(new Form1());                // отдельна€ форма дл€ админа
                    break;

                case "manager":
                    MessageBox.Show("¬ход выполнен! Manager");
                    Application.Run(new Form1());     // обща€ форма, но с правами менеджера
                    break;

                default: // worker или что-то неизвестное
                    MessageBox.Show("¬ход выполнен! Worker");
                    Application.Run(new Form1());    // обща€ форма, урезанные права
                    break;
            }

            //var role = AppServices.Auth.PrimaryRole ?? "Worker";
            //if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            //{
            //    MessageBox.Show("¬ход выполнен! Admin");
            //    Application.Run(new Form1());
            //}
            //else
            //{
            //    MessageBox.Show("¬ход выполнен! Manager");
            //    var isManager = role.Equals("Manager", StringComparison.OrdinalIgnoreCase);
            //    Application.Run(new Form1());
            //}
            // Application.Run(new Form1());
        }
    }
}