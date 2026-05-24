using System;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NaMySql
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();
        }

        public void SetData(DataRow row, int role)
        {
            // Данные из БД
            string category = row["Category"].ToString();
            string name = row["Name"].ToString();
            string description = row["Description"].ToString();
            string manufacturer = row["Proizvoditel"].ToString();
            string supplier = row["Postavshik"].ToString();
            decimal price = Convert.ToDecimal(row["Price"]);
            string unit = row["EdIz"].ToString();
            int quantity = Convert.ToInt32(row["Quantity"]);
            int discount = Convert.ToInt32(row["Discount"]);
            string photoPath = row["Photo"]?.ToString();

            // Заполнение полей
            txtCategoryName.Text = $"{category} | {name}";
            txtDescription.Text = $"Описание: {description}";
            txtManufacturer.Text = $"Производитель: {manufacturer}";
            txtSupplier.Text = $"Поставщик: {supplier}";
            txtUnit.Text = $"Ед.изм: {unit}";
            txtQuantity.Text = $"Кол-во: {quantity}";
            txtDiscount.Text = discount > 0 ? $"Скидка: {discount}%" : "Скидка: нет";

            // Цветовая индикация фона
            if (discount > 15)
            {
                BaseBorder.Background = new SolidColorBrush(Color.FromRgb(46, 139, 87)); // #2E8B57
                BaseBorder.Foreground = Brushes.White;
            }
            else if (quantity == 0)
            {
                BaseBorder.Background = new SolidColorBrush(Color.FromRgb(135, 206, 250)); // Голубой
            }
            else
            {
                BaseBorder.Background = Brushes.White;
                BaseBorder.Foreground = Brushes.Black;
            }

            // Цена со скидкой
            if (discount > 0)
            {
                decimal oldPrice = price;
                decimal newPrice = price * (1 - discount / 100m);
                txtOldPrice.Text = $"{oldPrice:N2} ₽";
                txtOldPrice.Visibility = Visibility.Visible;
                txtPrice.Text = $"{newPrice:N2} ₽";
            }
            else
            {
                txtPrice.Text = $"{price:N2} ₽";
                txtOldPrice.Visibility = Visibility.Collapsed;
            }

            // Фотография
            LoadImage(photoPath);
        }

        private void LoadImage(string path)
        {
            string fullPath = null;
            
            if (!string.IsNullOrEmpty(path))
            {
                if (Path.IsPathRooted(path))
                    fullPath = path;
                else
                    fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            }

            if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
            {
                try
                {
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new Uri(fullPath);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    imgPhoto.Source = bmp;
                    return;
                }
                catch { }
            }

            // Заглушка picture.png
            string placeholder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "picture.png");
            if (File.Exists(placeholder))
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(placeholder);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                imgPhoto.Source = bmp;
            }
        }
    }
}
