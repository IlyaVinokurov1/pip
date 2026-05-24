using System.Data;
using System.Windows;

namespace NaMySql
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseHelper _db = new();

        public LoginWindow() => InitializeComponent();

        private void log_Click(object sender, RoutedEventArgs e)
        {
            var dt = _db.Login(txtLogin.Text, txtPassword.Password);
            if (dt.Rows.Count > 0)
            {
                new MainWindow(Convert.ToInt32(dt.Rows[0]["Role"]), dt.Rows[0]["FIO"].ToString()).Show();
                Close();
            }
            else MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void log1_Click(object sender, RoutedEventArgs e) { new MainWindow(3, "Гость").Show(); Close(); }
    }
}