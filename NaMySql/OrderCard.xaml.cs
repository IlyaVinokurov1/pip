using System.Data;
using System.Windows.Controls;

namespace NaMySql
{
    /// <summary>Карточка заказа для отображения в окне заказов</summary>
    public partial class OrderCard : UserControl
    {
        /// <summary>Инициализирует карточку заказа</summary>
        public OrderCard() => InitializeComponent();

        /// <summary>Заполняет карточку данными о заказе</summary>
        /// <param name="row">Строка данных заказа из базы данных</param>
        public void SetData(DataRow row)
        {
            Articul.Content = $"Артикул: {row["Articul"]}";
            Status.Content = $"Статус: {row["Status"]}";
            Address.Content = $"Адрес: {row["Address"]}";
            DateOrder.Content = $"Дата заказа: {row["DateOrder"]}";
            DateDelivery.Content = $"Дата доставки: {row["DateDelivery"]}";
            if (System.DateTime.TryParse(row["DateOrder"].ToString(), out var date)) DateBlock.Content = $"{date:dd MMM}";
        }
    }
}