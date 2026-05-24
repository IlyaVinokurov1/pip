using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class MainWindow : Window
    {
        private readonly DatabaseHelper _db = new();
        private readonly int _userRole;

        public MainWindow(int role, string fio)
        {
            InitializeComponent();
            _userRole = role;
            TitleBlock.Text = $"Добро пожаловать, {fio}!";
            btnAddProduct.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = role >= 2 ? Visibility.Visible : Visibility.Collapsed;
            LoadData();
        }

        public void LoadData()
        {
            ProductsPanel.Children.Clear();
            foreach (DataRow r in _db.GetProducts().Rows)
            {
                var card = new ProductCard();
                card.SetData(new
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
                }, _userRole, this);
                ProductsPanel.Children.Add(card);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }
        private void Orders_Click(object sender, RoutedEventArgs e) => new OrdersWindow().ShowDialog();
        private void AddProduct_Click(object sender, RoutedEventArgs e) { if (new AddProductWindow().ShowDialog() == true) LoadData(); }
    }
}