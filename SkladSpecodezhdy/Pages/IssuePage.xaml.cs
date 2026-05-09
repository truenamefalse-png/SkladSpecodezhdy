using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SkladSpecodezhdy.Data;
using SkladSpecodezhdy.Models;

namespace SkladSpecodezhdy.Pages
{
    public partial class IssuePage : Page
    {
        public IssuePage()
        {
            InitializeComponent();
            // Заполняем комбобоксы
            cmbEmployee.ItemsSource = DataStore.Employees;
            cmbClothing.ItemsSource = DataStore.ClothingItems;
            dgIssues.ItemsSource = DataStore.IssueRecords;

            // Конвертер для кнопки возврата (активна, если дата возврата null)
            Resources.Add("NullToBoolConverter", new NullToBoolConverter());
        }

        private void btnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (cmbEmployee.SelectedItem == null || cmbClothing.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника и спецодежду");
                return;
            }
            if (!int.TryParse(txtIssueQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Некорректное количество");
                return;
            }

            var emp = (Employee)cmbEmployee.SelectedItem;
            var cloth = (ClothingItem)cmbClothing.SelectedItem;
            var issue = new IssueRecord
            {
                EmployeeId = emp.Id,
                ClothingItemId = cloth.Id,
                IssueDate = dpIssueDate.SelectedDate ?? DateTime.Today,
                Quantity = qty,
                EmployeeName = emp.FullName,
                ClothingName = cloth.Name
            };

            try
            {
                DataStore.AddIssue(issue);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;
            int issueId = (int)btn.Tag;
            DataStore.ReturnIssue(issueId);
            dgIssues.Items.Refresh(); // чтобы обновилась доступность кнопки
        }
    }

    // Вспомогательный конвертер: возвращает true, если значение null
    public class NullToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}