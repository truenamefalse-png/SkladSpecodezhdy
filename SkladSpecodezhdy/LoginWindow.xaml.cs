using System.Linq;
using System.Windows;

namespace SkladSpecodezhdy
{
    public partial class LoginWindow : Window
    {
        // Простая "база" пользователей
        private readonly (string Login, string Password, string Role)[] _users = new[]
        {
            ("admin", "admin123", "Admin"),
            ("user", "user123", "Employee")
        };

        public string UserRole { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password; // Используем PasswordBox

            var user = _users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != default)
            {
                UserRole = user.Role;
                DialogResult = true; // Закрывает окно с результатом true
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                txtPassword.Clear();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}