using System.Windows;
using System.Windows.Controls;

namespace NaMySql
{
    /// <summary>Карточка товара для отображения в главном окне</summary>
    public partial class ProductCard : UserControl
    {
        private int _productId;
        private MainWindow _mainWindow;

        /// <summary>Инициализирует карточку товара</summary>
        public ProductCard() => InitializeComponent();

        /// <summary>Заполняет карточку данными о товаре</summary>
        /// <param name="p">Динамический объект с данными товара</param>
        /// <param name="role">Роль текущего пользователя</param>
        /// <param name="window">Ссылка на главное окно для обновления данных</param>
        public void SetData(dynamic p, int role, MainWindow window)
        {
            _productId = p.Id;
            _mainWindow = window;
            CategoryAndName.Content = $"{p.Category} | {p.Name}";
            Description.Content = $"Описание: {p.Description}";
            Manufacturer.Content = $"Производитель: {p.Proizvoditel}";
            Provider.Content = $"Поставщик: {p.Postavshik}";
            Price.Text = $"Цена: {p.Price:N2} ₽";
            Unit.Content = $"Единица измерения: {p.EdIz}";
            Quantity.Content = $"Количество на складе: {p.Quantity}";
            Discount.Content = $"Скидка: {p.Discount}%";
            if (FindName("btnDelete") is Button btn) btn.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Обработчик кнопки удаления товара</summary>
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            if (new DatabaseHelper().DeleteProduct(_productId)) { MessageBox.Show("Товар удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information); _mainWindow?.LoadData(); }
            else MessageBox.Show("Ошибка при удалении товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}