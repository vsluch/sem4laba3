using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MenuLibrary;
using AuthLibrary;


namespace WPF_Implicit
{ 
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow(User user)
        {
            try
            {
                InitializeComponent();
                //_currentUser = user;
                //BuildMenu();
                //MessageBox.Show("Главное окно создано, сейчас будет показано");
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                throw;
            }
        }

    }
}
