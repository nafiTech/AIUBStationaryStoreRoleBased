using System;
using System.Windows.Forms;
using AIUBStationeryStore.Forms;
using AIUBStationeryStore.Services;

namespace AIUBStationeryStore
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Login first. The main window opens only after a successful login.
            // After "Logout" the loop shows the login screen again.
            while (true)
            {
                using (var login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return; // login window closed -> exit the application
                }

                var main = new frmMain();
                Application.Run(main);

                bool loggedOut = main.LoggedOut;
                main.Dispose();
                Session.Clear();

                if (!loggedOut)
                    return; // main window closed with the X button -> exit
            }
        }
    }
}
