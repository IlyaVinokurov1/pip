using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace NaMySql
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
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

            TitleBlock.Text = $"Добро пожаловать, {fio}!";

            // Показываем кнопки в зависимости от роли
            if (role == 1) // Администратор
            {
                btnAddProduct.Visibility = Visibility.Visible;
                btnOrders.Visibility = Visibility.Visible;
            }
            else if (role == 2) // Менеджер
            {
                btnOrders.Visibility = Visibility.Visible;
            }

            LoadData();
        }

        public void LoadData()
        {
            ProductsPanel.Children.Clear();
            DataTable dt = db.GetProducts();

            foreach (DataRow r in dt.Rows)
            {
                // Создаем анонимный объект с данными для карточки
                var productData = new
                {
                    Id = Convert.ToInt32(r["Id"]),
                    Category = r["Category"].ToString(),
                    Name = r["Name"].ToString(),
                    Description = r["Description"].ToString(),
                    Proizvoditel = r["Proizvoditel"].ToString(),
                    Postavshik = r["Postavshik"].ToString(),
                    Price = Convert.ToDecimal(r["Price"]),
                    EdIz = r["EdIz"].ToString(),
                    Quantity = Convert.ToInt32(r["Quantity"]),
                    Discount = Convert.ToInt32(r["Discount"]),
                    Photo = r["Photo"]?.ToString()
                };

                var card = new ProductCard();
                card.SetData(productData, userRole, this);
                ProductsPanel.Children.Add(card);
            }
        }

        // Метод для обновления конкретной карточки (после редактирования)
        public void RefreshProduct(int productId)
        {
            LoadData(); // Просто перезагружаем все для простоты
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

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProduct = new AddProductWindow();
            if (addProduct.ShowDialog() == true)
            {
                LoadData(); // Обновляем список после добавления
            }
        }
    }
}