using System.Windows;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            LoadUserData();
            ContentFrame.Navigate(new ClientsPage());
        }

        private void LoadUserData()
        {
            if (AppData.CurrentUser != null)
            {
                TxtUserName.Text = AppData.CurrentUser.Login;
                TxtUserRole.Text = AppData.CurrentUser.Role.Title;
            }
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new ClientsPage());
        private void BtnAccounts_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new AccountsPage());
        private void BtnCards_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new CardsPage());
        private void BtnTransactions_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new TransactionsPage());
        private void BtnContracts_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new ContractsPage());
        private void BtnProducts_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new ProductsPage());
        private void BtnEmployees_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new EmployeesPage());
        private void BtnBranches_Click(object sender, RoutedEventArgs e) => ContentFrame.Navigate(new BranchesPage());

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из системы?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                AppData.CurrentUser = null;
                NavigationService.Navigate(new SignInPage());
            }
        }
    }
}
