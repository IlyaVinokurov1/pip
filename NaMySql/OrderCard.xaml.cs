using System;
using System.Data;
using System.Windows.Controls;

namespace NaMySql
{
    /// <summary>Карточка заказа</summary>
    public partial class OrderCard : UserControl
    {
        public OrderCard() => InitializeComponent();

        /// <summary>Заполняет карточку данными заказа</summary>
        public void SetData(DataRow row)
        {
            Articul.Content = $"Товар: {row["ProductName"]}";
            Status.Content = $"Статус: {row["Status"]}";
            Address.Content = $"Адрес: {row["Address"]}";
            DateOrder.Content = $"Дата заказа: {row["DateOrder"]}";
            DateDelivery.Content = $"Дата выдачи: {row["DateDelivery"]}";
            if (DateTime.TryParse(row["DateOrder"].ToString(), out var date)) 
                DateBlock.Content = $"{date:dd MMM}";
        }
    }
}
