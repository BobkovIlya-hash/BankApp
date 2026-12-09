using System.Linq;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class ContractsPage : Page
    {
        public ContractsPage()
        {
            InitializeComponent();
            DgContracts.ItemsSource = AppData.db.Contract.ToList();
        }
    }
}