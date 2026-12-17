using System;
using System.Windows.Forms;
using Nove.DataAccess;
using Nove.Forms.Auth;
using Nove.Helpers;
using Nove.Services;

namespace Nove
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => Ui.Error("Unexpected problem:\n" + e.Exception.Message, "Nove");

            // start-up check: can we reach the database?
            while (true)
            {
                string error;
                if (Db.TryPing(out error)) break;
                DialogResult r = MessageBox.Show(
                    "Nove cannot connect to the database.\n\n" + error +
                    "\n\nCheck that SQL Server is running, that Database\\01_schema_and_seed.sql has been executed, and that the " +
                    "connection string in App.config is correct.\n\nRetry?",
                    "Nove - database", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (r == DialogResult.Cancel) return;
            }

            // login -> role window -> (logout) -> login ... until the login window is closed
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK || SessionContext.CurrentUser == null) break;
                }

                using (Form shell = SessionContext.CurrentUser.CreateShell())   // polymorphism: each role builds its own window
                {
                    Application.Run(shell);
                    var role = shell as Nove.AbstractClasses.RoleShellForm;
                    if (role == null || !role.LoggedOut) break;                 // window closed with X = leave the program
                }
            }
        }
    }
}
