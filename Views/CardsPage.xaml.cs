using System.Linq;
using System.Windows.Controls;
using BankApp.Models;

namespace BankApp.Views
{
    public partial class CardsPage : Page
    {
        public CardsPage()
        {
            InitializeComponent();
            DgCards.ItemsSource = AppData.db.Card.ToList();
        }
    }
}