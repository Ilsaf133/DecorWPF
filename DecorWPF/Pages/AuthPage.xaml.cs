using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DecorWPF.DB;

namespace DecorWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App.currentUser = DBClass.connect.User.ToList().FirstOrDefault(x => x.Login == tbLogin.Text && x.Password == psbPass.Password);
                if (App.currentUser != null)
                {
                    MessageBox.Show($"Добро пожаловать, {App.currentUser.First_Name} {App.currentUser.Name} {App.currentUser.Patronumic}");
                    NavigationService.Navigate(new ProductListPage());
                }
                else
                {
                    MessageBox.Show("Неправильный логин или пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

