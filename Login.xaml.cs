using System.Windows;

namespace Project_UP
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class Login : Window
    {
        public string CbrrentUser;
        public Login()
        {
            
            InitializeComponent();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (txtLogin.Text.Trim() == "seller" && txtPassword.Text.Trim() == "fashion2026")
            {
                string log = txtLogin.Text;
                MainWindow window = new MainWindow(log);

                window.Show();

                Close();
            }
        }
    }
}

