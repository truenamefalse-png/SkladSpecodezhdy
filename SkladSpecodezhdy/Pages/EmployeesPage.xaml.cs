using System.Windows;
using System.Windows.Controls;
using SkladSpecodezhdy.Data;
using SkladSpecodezhdy.Models;

namespace SkladSpecodezhdy.Pages
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            dgEmployees.ItemsSource = DataStore.Employees;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }
            var emp = new Employee
            {
                FullName = txtFullName.Text,
                Position = txtPosition.Text,
                Department = txtDepartment.Text
            };
            DataStore.AddEmployee(emp);
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployees.SelectedItem as Employee;
            if (selected == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }
            selected.FullName = txtFullName.Text;
            selected.Position = txtPosition.Text;
            selected.Department = txtDepartment.Text;
            DataStore.UpdateEmployee(selected);
            dgEmployees.Items.Refresh();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgEmployees.SelectedItem as Employee;
            if (selected == null) return;
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DataStore.DeleteEmployee(selected.Id);
            }
        }

        private void dgEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = dgEmployees.SelectedItem as Employee;
            if (selected != null)
            {
                txtFullName.Text = selected.FullName;
                txtPosition.Text = selected.Position;
                txtDepartment.Text = selected.Department;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtPosition.Clear();
            txtDepartment.Clear();
            dgEmployees.SelectedItem = null;
        }
    }
}