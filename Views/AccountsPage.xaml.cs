using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class AccountsPage : Page
    {
        public AccountsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DgAccounts.ItemsSource = AppData.db.Account.ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}