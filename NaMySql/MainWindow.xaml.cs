using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    /// <summary>Главное окно приложения после авторизации</summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseHelper _db = new();
        private readonly int _userRole;

        /// <summary>Инициализирует главное окно с данными пользователя</summary>
        /// <param name="role">Роль пользователя (1-админ, 2-менеджер, 3-гость)</param>
        /// <param name="fio">ФИО пользователя</param>
        public MainWindow(int role, string fio)
        {
            InitializeComponent();
            _userRole = role;
            TitleBlock.Text = $"Добро пожаловать, {fio}!";
            btnAddProduct.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = role is 1 or 2 ? Visibility.Visible : Visibility.Collapsed;
            LoadData();
        }

        /// <summary>Загружает и отображает все товары из базы данных</summary>
        public void LoadData()
        {
            ProductsPanel.Children.Clear();
            foreach (DataRow r in _db.GetProducts().Rows)
            {
                var card = new ProductCard();
                card.SetData(new
                {
                    Id = (int)r["Id"], Category = r["Category"].ToString(), Name = r["Name"].ToString(),
                    Description = r["Description"].ToString(), Proizvoditel = r["Proizvoditel"].ToString(),
                    Postavshik = r["Postavshik"].ToString(), Price = (decimal)r["Price"], EdIz = r["EdIz"].ToString(),
                    Quantity = (int)r["Quantity"], Discount = (int)r["Discount"], Photo = r["Photo"]?.ToString()
                }, _userRole, this);
                ProductsPanel.Children.Add(card);
            }
        }

        /// <summary>Выход из приложения и возврат к окну авторизации</summary>
        private void Exit_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }
        
        /// <summary>Открывает окно просмотра заказов</summary>
        private void Orders_Click(object sender, RoutedEventArgs e) => new OrdersWindow().ShowDialog();
        
        /// <summary>Открывает окно добавления товара и обновляет список после закрытия</summary>
        private void AddProduct_Click(object sender, RoutedEventArgs e) { if (new AddProductWindow().ShowDialog() == true) LoadData(); }
    }
}