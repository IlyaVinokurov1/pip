using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NaMySql
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void log_Click(object sender, RoutedEventArgs e)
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

        private void log1_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow(3, "Гость");
            main.Show();
            this.Close();
        }
    }
}