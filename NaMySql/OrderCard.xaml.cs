using System;
using System.Data;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
        }

        public void SetData(DataRow row)
        {
            txtId.Text = $"ID: {row["Id"]}";
            txtProduct.Text = $"Товар: {row["ProductName"]}";
            txtStatus.Text = $"Статус: {row["Status"]}";
            txtAddress.Text = $"Адрес ПВЗ: {row["Address"]}";
            txtDateOrder.Text = $"Дата заказа: {row["DateOrder"]}";
            txtDateDelivery.Text = $"Дата выдачи: {row["DateDelivery"]}";

            if (DateTime.TryParse(row["DateOrder"].ToString(), out DateTime date))
            {
                txtDateBlock.Text = date.ToString("dd MMM");
            }
        }
    }
}
