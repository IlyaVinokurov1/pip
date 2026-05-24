using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class OrdersWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public OrdersWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                OrdersPanel.Children.Clear();
                DataTable dt = db.GetOrders();

                foreach (DataRow r in dt.Rows)
                {
                    var card = new OrderCard();
                    card.SetData(r);
                    OrdersPanel.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
