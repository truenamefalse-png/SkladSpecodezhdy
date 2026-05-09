using System.Windows;

namespace SkladSpecodezhdy
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Показываем окно входа
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.ShowDialog();

            if (loginWindow.DialogResult == true)
            {
                // Успешный вход – создаём главное окно
                MainWindow mainWindow = new MainWindow(loginWindow.UserRole);

                // Назначаем его главным окном приложения и показываем
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();

                // Возвращаем стандартное поведение: при закрытии главного окна приложение завершится
                Application.Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            else
            {
                // Если пользователь отказался от входа — завершаем приложение
                Application.Current.Shutdown();
            }
        }
    }
}