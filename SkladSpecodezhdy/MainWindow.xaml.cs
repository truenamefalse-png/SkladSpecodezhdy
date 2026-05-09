using System.Windows;
using SkladSpecodezhdy.Pages;

namespace SkladSpecodezhdy
{
    public partial class MainWindow : Window
    {
        private string _currentRole;

        // Конструктор теперь принимает роль
        public MainWindow(string role)
        {
            InitializeComponent();
            _currentRole = role;
            ApplyRoleRestrictions();
            // Начинаем с доступного раздела
            if (_currentRole == "Employee")
                mainFrame.Navigate(new IssuePage());
            else
                mainFrame.Navigate(new ClothingPage());
        }

        // Скрыть кнопки, недоступные сотруднику
        private void ApplyRoleRestrictions()
        {
            if (_currentRole == "Employee")
            {
                btnClothing.Visibility = Visibility.Collapsed;
                btnEmployees.Visibility = Visibility.Collapsed;
                // Оставляем только "Выдача / Возврат" и "Отчёты"
            }
            // Администратор видит всё (по умолчанию видимость Visible)
        }

        // Обработчики кнопок навигации (их нужно задать в XAML)
        private void NavClothing_Click(object sender, RoutedEventArgs e) =>
            mainFrame.Navigate(new ClothingPage());

        private void NavEmployees_Click(object sender, RoutedEventArgs e) =>
            mainFrame.Navigate(new EmployeesPage());

        private void NavIssue_Click(object sender, RoutedEventArgs e) =>
            mainFrame.Navigate(new IssuePage());

        private void NavReports_Click(object sender, RoutedEventArgs e) =>
            mainFrame.Navigate(new ReportsPage());
    }
}