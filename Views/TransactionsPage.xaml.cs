using System.Linq;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class TransactionsPage : Page
    {
        public TransactionsPage()
        {
            InitializeComponent();
            DgTransactions.ItemsSource = AppData.db.Transaction.ToList();
        }
    }
}