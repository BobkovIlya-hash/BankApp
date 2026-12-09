using System.Linq;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class BranchesPage : Page
    {
        public BranchesPage()
        {
            InitializeComponent();
            DgBranches.ItemsSource = AppData.db.Branch.ToList();
        }
    }
}