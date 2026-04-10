using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Forms;
using System.Diagnostics.Metrics;

namespace WPF_Explicit
{
    public partial class LoginWindow : Window
    {
        public object CurrentUser { get; private set; }   // извлечение при авторизации и передеча в основное меню

        public LoginWindow()
        {
            InitializeComponent();

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Tick += (s, e) => UpdateStatus();
            timer.Interval = TimeSpan.FromMilliseconds(200);
            timer.Start();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string username = txtLogin.Text;
            string password = txtPassword.Password;

            try
            {
                object authorization = Dll_Loader.CreateAuthorization();
                object user = Dll_Loader.Authenticate(authorization, username, password);
                if (user != null)
                {
                    CurrentUser = user;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    txtError.Text = "Ошибка, неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                txtError.Text = $"Ошибка: {ex.Message}";
            }

        }


        private void BtnCansel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }



        private void UpdateStatus()
        {
            string capsStatus = Console.CapsLock ? "нажата" : "не нажата";

            var currentLayout = InputLanguage.CurrentInputLanguage.Culture.TwoLetterISOLanguageName;
            string langStatus = currentLayout.Equals("en", StringComparison.InvariantCultureIgnoreCase)
                ? "английский" : "русский";

            StatusLanguage.Text = $"Язык ввода {langStatus}";
            StatusCaps.Text = $"Клавиша CapsLock {capsStatus}";

        }
    }
}
