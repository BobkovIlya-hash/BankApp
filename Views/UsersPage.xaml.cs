using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class UsersPage : Page
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DgUsers.ItemsSource = AppData.db.Users.ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new UserEditWindow(null);
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgUsers.SelectedItem as Users;
            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя {selected.Login}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AppData.db.Users.Remove(selected);
                AppData.db.SaveChanges();
                LoadData();
                MessageBox.Show("Пользователь удалён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage());
        }
    }
}
