using System.Configuration;
using System.Data;
using System.Windows;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;


namespace WPF_Explicit
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            this.DispatcherUnhandledException += (s, e) =>
            {
                MessageBox.Show($"Необработанное исключение: {e.Exception.Message}");
                e.Handled = true;
            };

            base.OnStartup(e);
            try
            {
                Dll_Loader.LoadDlls();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить DLL: {ex.Message}");
                Shutdown();
                return;
            }


            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                var mainWindow = new MainWindow(login.CurrentUser);
                mainWindow.ShowDialog();
            }
            else
            {
                Shutdown();
            }
        }
    }

}
