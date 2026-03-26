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
using AuthLibrary;
using Authorization = AuthLibrary.Authorization;

namespace WPF_Implicit
{
    public partial class LoginWindow : Window
    {
        public User CurrentUser { get; private set; }   // извлечение при авторизации и передеча в основное меню

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            string username = txtLogin.Text;
            string password = txtPassword.Password;

            Authorization authorization = new Authorization();
            User user = authorization.Autentificate(username, password);
            if (user != null)
            {
                CurrentUser = user;
                DialogResult = true;
                Close();
            }
            else
            {
                txtError.Text = "Ошибка! Неверный логин или пароль";
            }
        }


        private void BtnCansel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
