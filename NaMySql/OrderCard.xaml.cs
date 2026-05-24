using System.Data;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class OrderCard : UserControl
    {
        public OrderCard() => InitializeComponent();

        public void SetData(DataRow row)
        {
            Articul.Content = $"Артикул: {row["Articul"]}";
            Status.Content = $"Статус: {row["Status"]}";
            Address.Content = $"Адрес: {row["Address"]}";
            DateOrder.Content = $"Дата заказа: {row["DateOrder"]}";
            DateDelivery.Content = $"Дата доставки: {row["DateDelivery"]}";
            if (DateTime.TryParse(row["DateOrder"].ToString(), out DateTime date)) DateBlock.Content = $"{date:dd MMM}";
        }
    }
}