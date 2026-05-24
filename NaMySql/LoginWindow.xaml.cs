using System.Data;
using System.Windows;

namespace NaMySql
{
    public partial class LoginWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txtLogin.Text;
                string password = txtPassword.Password;

                DataTable dt = db.Login(login, password);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int role = Convert.ToInt32(row["Role"]);
                    string fio = row["FIO"].ToString();

                    MainWindow main = new MainWindow(role, fio);
                    main.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(4, "Гость");
            main.Show();
            this.Close();
        }
    }
}
