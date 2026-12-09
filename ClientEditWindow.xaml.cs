using BankApp.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BankApp  // ← ВАЖНО: namespace должен быть BankApp, а не BankApp.Views
{
    public partial class ClientEditWindow : Window
    {
        private Client _client;
        private bool _isNew;

        public ClientEditWindow(Client client)
        {
            InitializeComponent();
            _client = client;
            _isNew = (client == null);

            if (!_isNew)
            {
                TxtTitle.Text = "Редактирование клиента";

                string type = _client.Type;
                if (type == "VIP") CmbType.SelectedIndex = 1;
                else if (type == "LEGAL") CmbType.SelectedIndex = 2;
                else CmbType.SelectedIndex = 0;

                TxbData.Text = _client.Personal_data;
            }
            else
            {
                TxtTitle.Text = "Новый клиент";
                CmbType.SelectedIndex = 0;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxbData.Text))
            {
                MessageBox.Show("Заполните персональные данные!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string type = ((ComboBoxItem)CmbType.SelectedItem).Content.ToString();

                if (_isNew)
                {
                    var newClient = new Client
                    {
                        Type = type,
                        Status = "ACTIVE",
                        Personal_data = TxbData.Text
                    };
                    AppData.db.Client.Add(newClient);
                }
                else
                {
                    _client.Type = type;
                    _client.Personal_data = TxbData.Text;
                }

                AppData.db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}