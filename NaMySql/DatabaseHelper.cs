using System.Data;
using MySql.Data.MySqlClient;  // 🔹 Требуется пакет MySql.Data (NuGet)

namespace NaMySql
{
    public class DatabaseHelper  // 🔹 Исправлено: Hepler → Helper
    {
        // 🔹 Строка подключения для MySQL
        private string conn = @"Server=localhost;Database=OrderManagementDB;Uid=root;Pwd=your_password;Charset=utf8mb4;";

        // Получение всех товаров
        public DataTable GetProducts()
        {
            string sql = "SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                a.Fill(dt);
            return dt;
        }

        // Авторизация — 🔐 ТЕПЕРЬ С ПАРАМЕТРАМИ (защита от SQL-инъекций!)
        public DataTable Login(string login, string password)
        {
            string sql = "SELECT Id, FIO, Role FROM Users WHERE Login = @login AND Password = @password";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                {
                    a.SelectCommand.Parameters.AddWithValue("@login", login);
                    a.SelectCommand.Parameters.AddWithValue("@password", password);
                    a.Fill(dt);
                }
            }
            return dt;
        }

        // Получение заказов
        public DataTable GetOrders()
        {
            string sql = "SELECT Id, Articul, Status, Address, DateOrder, DateDelivery FROM Orders";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                a.Fill(dt);
            return dt;
        }

        // Удаление товара — с параметрами
        public bool DeleteProduct(int productId)
        {
            try
            {
                string sql = "DELETE FROM Products WHERE Id = @productId";
                using (MySqlConnection c = new MySqlConnection(conn))
                {
                    c.Open();
                    MySqlCommand cmd = new MySqlCommand(sql, c);
                    cmd.Parameters.AddWithValue("@productId", productId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                // 🔹 В продакшене лучше логировать ошибку!
                return false;
            }
        }

        // Добавление товара — с параметрами
        public bool AddProduct(string name, string category, string description, string manufacturer,
                               string supplier, decimal price, string unit, int quantity, int discount)
        {
            try
            {
                string sql = @"
                    INSERT INTO Products (Category, Name, Description, Proizvoditel, Postavshik, 
                                          Price, EdIz, Quantity, Discount, Photo)
                    VALUES (@category, @name, @description, @manufacturer, 
                            @supplier, @price, @unit, @quantity, @discount, 'default.jpg')";

                using (MySqlConnection c = new MySqlConnection(conn))
                {
                    c.Open();
                    MySqlCommand cmd = new MySqlCommand(sql, c);

                    // 🔹 Добавляем параметры
                    cmd.Parameters.AddWithValue("@category", category);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description);
                    cmd.Parameters.AddWithValue("@manufacturer", manufacturer);
                    cmd.Parameters.AddWithValue("@supplier", supplier);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@discount", discount);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}