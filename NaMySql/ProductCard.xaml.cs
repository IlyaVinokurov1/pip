using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ProductCard.xaml
    /// </summary>
    public partial class ProductCard : UserControl
    {
        private int productId;
        private int userRole;
        private MainWindow mainWindow;

        public ProductCard()
        {
            InitializeComponent();
        }

        public void SetData(dynamic product, int role, MainWindow window)
        {
            productId = product.Id;
            userRole = role;
            mainWindow = window;

            CategoryAndName.Content = $"{product.Category} | {product.Name}";
            Description.Content = $"Описание: {product.Description}";
            Manufacturer.Content = $"Производитель: {product.Proizvoditel}";
            Provider.Content = $"Поставщик: {product.Postavshik}";
            Price.Text = $"Цена: {product.Price:N2} ₽";
            Unit.Content = $"Единица измерения: {product.EdIz}";
            Quantity.Content = $"Количество на складе: {product.Quantity}";
            Discount.Content = $"Скидка: {product.Discount}%";

            // Показываем кнопку удаления только для администратора
            var deleteButton = FindName("btnDelete") as Button;
            if (deleteButton != null)
            {
                deleteButton.Visibility = (role == 1) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DatabaseHelper db = new DatabaseHelper();
                if (db.DeleteProduct(productId))
                {
                    MessageBox.Show("Товар удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    mainWindow?.LoadData();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении товара!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}