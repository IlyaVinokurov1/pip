using System.Data;
using System.Windows;

namespace NaMySql
{
    /// <summary>Окно просмотра всех заказов</summary>
    public partial class OrdersWindow : Window
    {
        private readonly DatabaseHelper _db = new();

        /// <summary>Инициализирует окно заказов и загружает данные</summary>
        public OrdersWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        /// <summary>Загружает и отображает все заказы из базы данных</summary>
        private void LoadOrders()
        {
            OrdersPanel.Children.Clear();
            foreach (DataRow r in _db.GetOrders().Rows)
            {
                var card = new OrderCard();
                card.SetData(r);
                OrdersPanel.Children.Add(card);
            }
        }

        /// <summary>Обработчик кнопки закрытия окна</summary>
        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}