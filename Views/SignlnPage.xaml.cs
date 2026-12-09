using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class SignInPage : Page
    {
        public SignInPage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = TxbLogin.Text.Trim();
            string password = TxbPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                TxtError.Text = "Заполните все поля!";
                return;
            }

            var currentUser = AppData.db.Users
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (currentUser != null)
            {
                AppData.CurrentUser = currentUser;

                if (currentUser.Role.Title == "Администратор")
                {
                    NavigationService.Navigate(new UsersPage());
                }
                else
                {
                    NavigationService.Navigate(new MainPage());
                }
            }
            else
            {
                TxtError.Text = "Неверный логин или пароль!";
            }
        }
    }
}
