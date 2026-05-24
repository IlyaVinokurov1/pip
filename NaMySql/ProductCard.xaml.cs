using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    public partial class ProductCard : UserControl
    {
        private int _productId;
        private readonly int _userRole;
        private readonly MainWindow _mainWindow;

        public ProductCard() => InitializeComponent();

        public void SetData(dynamic product, int role, MainWindow window)
        {
            _productId = product.Id;
            _userRole = role;
            _mainWindow = window;

            CategoryAndName.Content = $"{product.Category} | {product.Name}";
            Description.Content = $"Описание: {product.Description}";
            Manufacturer.Content = $"Производитель: {product.Proizvoditel}";
            Provider.Content = $"Поставщик: {product.Postavshik}";
            Price.Text = $"Цена: {product.Price:N2} ₽";
            Unit.Content = $"Единица измерения: {product.EdIz}";
            Quantity.Content = $"Количество на складе: {product.Quantity}";
            Discount.Content = $"Скидка: {product.Discount}%";

            if (FindName("btnDelete") is Button deleteButton)
                deleteButton.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                if (new DatabaseHelper().DeleteProduct(_productId))
                {
                    MessageBox.Show("Товар удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    _mainWindow?.LoadData();
                }
                else MessageBox.Show("Ошибка при удалении товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}