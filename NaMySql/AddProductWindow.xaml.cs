using System.Windows;

namespace NaMySql
{
    public partial class AddProductWindow : Window
    {
        private readonly DatabaseHelper _db = new();

        public AddProductWindow() => InitializeComponent();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Введите наименование товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            { MessageBox.Show("Цена должна быть положительным числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            { MessageBox.Show("Количество должно быть целым положительным числом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            if (!int.TryParse(txtDiscount.Text, out int discount) || discount < 0 || discount > 100)
            { MessageBox.Show("Скидка должна быть от 0 до 100!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); return; }

            var category = (cboCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
            var unit = (cboUnit.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (_db.AddProduct(txtName.Text, category, txtDescription.Text, txtManufacturer.Text, txtSupplier.Text, price, unit, quantity, discount))
            { MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information); DialogResult = true; Close(); }
            else MessageBox.Show("Ошибка при добавлении товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
    }
}