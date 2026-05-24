using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class MainWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();
        private int userRole;
        private string userFIO;

        public MainWindow(int role, string fio)
        {
            InitializeComponent();
            userRole = role;
            userFIO = fio;

            lblUser.Text = fio;

            // Роли: 1=Админ, 2=Менеджер, 3=Клиент, 4=Гость
            if (role == 1 || role == 2)
            {
                btnOrders.Visibility = Visibility.Visible;
            }

            LoadSuppliers();
            LoadData();
        }

        private void LoadSuppliers()
        {
            try
            {
                cmbSupplier.Items.Clear();
                cmbSupplier.Items.Add("Все поставщики");
                
                DataTable dt = db.GetSuppliers();
                foreach (DataRow r in dt.Rows)
                {
                    cmbSupplier.Items.Add(r["Postavshik"].ToString());
                }
                cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки поставщиков: " + ex.Message);
            }
        }

        private void LoadData()
        {
            try
            {
                ProductsPanel.Children.Clear();
                
                string search = txtSearch.Text;
                string supplier = cmbSupplier.SelectedItem?.ToString();
                
                DataTable dt;
                if (!string.IsNullOrEmpty(search) || (supplier != null && supplier != "Все поставщики"))
                {
                    dt = db.GetProductsFiltered(search, supplier);
                }
                else
                {
                    dt = db.GetProducts();
                }

                foreach (DataRow r in dt.Rows)
                {
                    var card = new ProductCard();
                    card.SetData(r, userRole);
                    ProductsPanel.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadData();
        }

        private void Supplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadData();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow orders = new OrdersWindow();
            orders.ShowDialog();
        }
    }
}
