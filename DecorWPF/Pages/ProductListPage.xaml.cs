using DecorWPF.DB;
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

namespace DecorWPF.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        public ProductListPage()
        {
            InitializeComponent();
            lvProduct.ItemsSource = DB.DBClass.connect.Products.ToList();

        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var prod = new Products();
            NavigationService.Navigate(new AddAndEditPage(prod));
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selProduct = lvProduct.SelectedItem as Products;
            if (selProduct != null)
            {
               NavigationService.Navigate(new AddAndEditPage(selProduct));
            }
            else
            {
                MessageBox.Show("Выберите продукт для редактирования");
            }
        }
    }
}


 
