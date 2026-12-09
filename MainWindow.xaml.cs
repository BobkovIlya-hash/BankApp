using System.Windows;
using BankApp.Views;

namespace BankApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new SignInPage());
        }
    }
}