using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NaMySql
{
    /// <summary>
    /// Логика взаимодействия для OrderCard.xaml
    /// </summary>
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
        }

        public void SetData(DataRow row)
        {
            Articul.Content = $"Артикул: {row["Articul"]}";
            Status.Content = $"Статус: {row["Status"]}";
            Address.Content = $"Адрес: {row["Address"]}";
            DateOrder.Content = $"Дата заказа: {row["DateOrder"]}";
            DateDelivery.Content = $"Дата доставки: {row["DateDelivery"]}";

            if (DateTime.TryParse(row["DateOrder"].ToString(), out DateTime date))
            {
                DateBlock.Content = $"{date:dd MMM}";
            }
        }
    }
}