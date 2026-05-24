using System.Data;
using System.Windows;

namespace NaMySql
{
    /// <summary>Окно авторизации пользователя</summary>
    public partial class LoginWindow : Window
    {
        private readonly DatabaseHelper _db = new();

        /// <summary>Инициализирует окно авторизации</summary>
        public LoginWindow() => InitializeComponent();

        /// <summary>Обработчик кнопки входа с проверкой логина и пароля</summary>
        private void log_Click(object sender, RoutedEventArgs e)
        {
            var dt = _db.Login(txtLogin.Text, txtPassword.Password);
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                new MainWindow((int)row["Role"], row["FIO"].ToString()).Show();
                Close();
            }
            else MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>Обработчик кнопки входа в режиме гостя</summary>
        private void log1_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(3, "Гость").Show();
            Close();
        }
    }
}