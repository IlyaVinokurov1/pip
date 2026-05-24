using System.Data;
using System.Windows;

namespace NaMySql
{
    public partial class OrdersWindow : Window
    {
        private readonly DatabaseHelper _db = new();

        public OrdersWindow() { InitializeComponent(); LoadOrders(); }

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

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}