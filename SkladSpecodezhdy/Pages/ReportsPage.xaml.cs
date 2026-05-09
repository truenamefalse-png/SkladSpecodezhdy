using System.Windows.Controls;
using SkladSpecodezhdy.Data;

namespace SkladSpecodezhdy.Pages
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            dgStock.ItemsSource = DataStore.ClothingItems;
            dgHistory.ItemsSource = DataStore.IssueRecords;
        }
    }
}