using System.Linq;
using System.Windows;
using BankApp.Models;

namespace BankApp
{
    public partial class UserEditWindow : Window
    {
        private Users _user;
        private bool _isNew;

        public UserEditWindow(Users user)
        {
            InitializeComponent();
            _user = user;
            _isNew = (user == null);

            // Загрузка ролей
            CmbRole.ItemsSource = AppData.db.Role.ToList();
            CmbRole.DisplayMemberPath = "Title";
            CmbRole.SelectedIndex = 0;

            if (!_isNew)
            {
                Title = "Редактирование пользователя";
                TxbLogin.Text = _user.Login;
                TxbPassword.Password = _user.Password;
                CmbRole.SelectedValue = AppData.db.Role.FirstOrDefault(r => r.Id == _user.RoleID);
            }
            else
            {
                Title = "Новый пользователь";
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxbLogin.Text) || string.IsNullOrWhiteSpace(TxbPassword.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRole = CmbRole.SelectedItem as Role;
            if (selectedRole == null)
            {
                MessageBox.Show("Выберите роль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_isNew)
                {
                    var newUser = new Users
                    {
                        Login = TxbLogin.Text,
                        Password = TxbPassword.Password,
                        RoleID = selectedRole.Id
                    };
                    AppData.db.Users.Add(newUser);
                }
                else
                {
                    _user.Login = TxbLogin.Text;
                    _user.Password = TxbPassword.Password;
                    _user.RoleID = selectedRole.Id;
                }

                AppData.db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}