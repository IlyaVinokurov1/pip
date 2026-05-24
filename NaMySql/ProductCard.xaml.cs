using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NaMySql
{
    /// <summary>Карточка товара с условным форматированием</summary>
    public partial class ProductCard : UserControl
    {
        private int _productId;
        private MainWindow _mainWindow;
        private string _currentPhotoPath;

        public ProductCard() => InitializeComponent();

        /// <summary>Заполняет карточку данными товара</summary>
        public void SetData(dynamic p, int role, MainWindow window, Brush background)
        {
            _productId = p.Id;
            _mainWindow = window;
            _currentPhotoPath = p.Photo;
            
            CategoryAndName.Content = $"{p.Category} | {p.Name}";
            Description.Content = $"Описание: {p.Description}";
            Manufacturer.Content = $"Производитель: {p.Proizvoditel}";
            Provider.Content = $"Поставщик: {p.Postavshik}";
            Unit.Content = $"Ед. изм: {p.EdIz}";
            Quantity.Content = $"Кол-во: {p.Quantity}";
            Discount.Content = $"Скидка: {p.Discount}%";
            
            // Старая цена зачеркнута красным, новая - обычная
            if (p.OldPrice != null)
            {
                Price.Text = $"{p.OldPrice:N2} ₽";
                Price.Foreground = Brushes.Red;
                Price.TextDecorations = TextDecorations.Strikethrough;
                var newPrice = new TextBlock { Text = $"\n{p.Price:N2} ₽", Foreground = Brushes.Black, FontSize = 16 };
                ((StackPanel)Price.Parent).Children.Add(newPrice);
            }
            else
            {
                Price.Text = $"{p.Price:N2} ₽";
                Price.Foreground = Brushes.Black;
                Price.TextDecorations = null;
            }
            
            BaseGrid.Background = background;
            if (FindName("btnDelete") is Button btn) 
                btn.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;
            
            LoadImage(p.Photo);
        }

        /// <summary>Загружает изображение или заглушку</summary>
        private void LoadImage(string photoPath)
        {
            try
            {
                string imagePath = null;
                
                // Проверяем локальную заглушку
                var placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
                if (File.Exists(placeholderPath))
                    imagePath = placeholderPath;
                
                // Если есть путь к фото товара
                if (!string.IsNullOrEmpty(photoPath) && photoPath != "default.jpg")
                {
                    var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(fullPath))
                        imagePath = fullPath;
                }
                
                // Загружаем изображение
                if (imagePath != null)
                {
                    var bi = new BitmapImage();
                    bi.BeginInit();
                    bi.UriSource = new Uri(imagePath);
                    bi.DecodePixelWidth = 180;
                    bi.CacheOption = BitmapCacheOption.OnLoad;
                    bi.EndInit();
                    bi.Freeze();
                    Image.Source = bi;
                }
            }
            catch { /* При ошибке остается пустое изображение */ }
        }
    }
}
