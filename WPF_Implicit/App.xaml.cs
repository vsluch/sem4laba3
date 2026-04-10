using System.Configuration;
using System.Data;
using System.Windows;
using MessageBox = System.Windows.MessageBox;
using Application = System.Windows.Application;


namespace WPF_Implicit
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                var mainWindow = new MainWindow(login.CurrentUser);
                mainWindow.ShowDialog();

                this.DispatcherUnhandledException += (s, e) =>
                {
                    MessageBox.Show($"Необработанное исключение: {e.Exception.Message}");
                    e.Handled = true;
                };
            }
            else
            {
                Shutdown();
            }
        }
    }

}
