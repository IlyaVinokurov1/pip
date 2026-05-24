using System;
using System.Data;
using System.Windows;

namespace NaMySql
{
    /// <summary>Окно просмотра заказов (только для менеджера и админа)</summary>
    public partial class OrdersWindow : Window
    {
        private readonly DatabaseHelper _db;

        /// <summary>Инициализирует окно заказов</summary>
        public OrdersWindow(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadOrders();
        }

        /// <summary>Загружает и отображает заказы</summary>
        private void LoadOrders()
        {
            try
            {
                OrdersPanel.Children.Clear();
                foreach (DataRow r in _db.GetOrders().Rows)
                {
                    var card = new OrderCard();
                    card.SetData(r);
                    OrdersPanel.Children.Add(card);
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        /// <summary>Закрыть окно</summary>
        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
