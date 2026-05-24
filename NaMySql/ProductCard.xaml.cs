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
                if (string.IsNullOrEmpty(photoPath) || photoPath == "default.jpg")
                {
                    Image.Source = new BitmapImage(new Uri("https://via.placeholder.com/180x200?text=No+Image"));
                    return;
                }
                var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath.Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(fullPath))
                {
                    var bi = new BitmapImage();
                    bi.BeginInit();
                    bi.UriSource = new Uri(fullPath);
                    bi.DecodePixelWidth = 180;
                    bi.EndInit();
                    Image.Source = bi;
                }
                else Image.Source = new BitmapImage(new Uri("https://via.placeholder.com/180x200?text=No+Image"));
            }
            catch { Image.Source = new BitmapImage(new Uri("https://via.placeholder.com/180x200?text=No+Image")); }
        }
    }
}
