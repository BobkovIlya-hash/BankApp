using System.Linq;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            DgProducts.ItemsSource = AppData.db.Product.ToList();
        }
    }
}
