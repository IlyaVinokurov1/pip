using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NaMySql
{
    /// <summary>Главное окно приложения - каталог товаров</summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseHelper _db = new();
        private readonly int _userRole;
        private DataTable _allProducts;
        private bool _sortAscending = true;

        /// <summary>Инициализирует главное окно с данными пользователя</summary>
        public MainWindow(int role, string fio)
        {
            InitializeComponent();
            _userRole = role;
            TitleBlock.Text = $"Добро пожаловать, {fio}!";
            // Админ (1) - полный доступ, Менеджер (2) - поиск/фильтры/заказы, Гость/Клиент (3) - только просмотр
            btnAddProduct.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = role is 1 or 2 ? Visibility.Visible : Visibility.Collapsed;
            SearchPanel.Visibility = role is 1 or 2 ? Visibility.Visible : Visibility.Collapsed;
            LoadData();
            LoadSuppliers();
        }

        /// <summary>Загружает товары и отображает их</summary>
        public void LoadData()
        {
            try { _allProducts = _db.GetProducts(); DisplayProducts(_allProducts); }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        /// <summary>Загружает список поставщиков для фильтра</summary>
        private void LoadSuppliers()
        {
            try
            {
                cboSupplier.Items.Clear();
                cboSupplier.Items.Add("Все поставщики");
                foreach (DataRow r in _db.GetSuppliers().Rows)
                    if (!string.IsNullOrEmpty(r["Postavshik"]?.ToString())) cboSupplier.Items.Add(r["Postavshik"]);
                cboSupplier.SelectedIndex = 0;
            }
            catch { }
        }

        /// <summary>Отображает товары с условным форматированием</summary>
        private void DisplayProducts(DataTable products)
        {
            ProductsPanel.Children.Clear();
            foreach (DataRow r in products.Rows)
            {
                var card = new ProductCard();
                var discount = (int)r["Discount"];
                var quantity = (int)r["Quantity"];
                var price = (decimal)r["Price"];
                // Скидка > 15% - SeaGreen, Кол-во = 0 - голубой
                var bg = discount > 15 ? Brushes.SeaGreen : quantity == 0 ? Brushes.LightBlue : Brushes.White;
                card.SetData(new
                {
                    Id = (int)r["Id"], Category = r["Category"].ToString(), Name = r["Name"].ToString(),
                    Description = r["Description"].ToString(), Proizvoditel = r["Proizvoditel"].ToString(),
                    Postavshik = r["Postavshik"].ToString(), Price = price, EdIz = r["EdIz"].ToString(),
                    Quantity = quantity, Discount = discount, Photo = r["Photo"]?.ToString(),
                    OldPrice = discount > 0 ? price * (1 + discount / 100m) : null
                }, _userRole, this, bg);
                ProductsPanel.Children.Add(card);
            }
        }

        /// <summary>Фильтрация по поиску и поставщику</summary>
        private void FilterProducts()
        {
            if (_allProducts == null) return;
            var search = txtSearch.Text.ToLower();
            var supplier = cboSupplier.SelectedItem?.ToString();
            var filtered = _allProducts.AsEnumerable().Where(r =>
            {
                var matchSearch = string.IsNullOrEmpty(search) || 
                    r["Name"].ToString().ToLower().Contains(search) ||
                    r["Category"].ToString().ToLower().Contains(search) ||
                    r["Description"].ToString().ToLower().Contains(search) ||
                    r["Proizvoditel"].ToString().ToLower().Contains(search) ||
                    r["Postavshik"].ToString().ToLower().Contains(search);
                var matchSupplier = supplier == "Все поставщики" || r["Postavshik"].ToString() == supplier;
                return matchSearch && matchSupplier;
            }).CopyToDataTable();
            if (filtered.Rows.Count > 0) filtered.DefaultView.Sort = $"Quantity {( _sortAscending ? "ASC" : "DESC")}";
            DisplayProducts(filtered);
        }

        /// <summary>Сортировка по количеству</summary>
        private void SortByQuantity()
        {
            _sortAscending = !_sortAscending;
            if (_allProducts == null) return;
            _allProducts.DefaultView.Sort = $"Quantity {(_sortAscending ? "ASC" : "DESC")}";
            FilterProducts();
        }

        /// <summary>Выход из приложения</summary>
        private void Exit_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }

        /// <summary>Открыть окно заказов</summary>
        private void Orders_Click(object sender, RoutedEventArgs e) => new OrdersWindow(_db).ShowDialog();

        /// <summary>Обработчик поиска</summary>
        private void Search_TextChanged(object sender, TextChangedEventArgs e) => FilterProducts();

        /// <summary>Обработчик фильтра поставщика</summary>
        private void Supplier_SelectionChanged(object sender, SelectionChangedEventArgs e) => FilterProducts();

        /// <summary>Обработчик сортировки</summary>
        private void HeaderSort_Click(object sender, RoutedEventArgs e) => SortByQuantity();
    }
}
