using System.Data;
using System.Windows;
using MySql.Data.MySqlClient;

namespace NaMySql
{
    /// <summary>Класс для работы с базой данных MySQL</summary>
    public class DatabaseHelper
    {
        private readonly string _conn = @"Server=localhost;Database=OrderManagementDB;Uid=root;Pwd=your_password;Charset=utf8mb4;";

        /// <summary>Получает все товары из БД</summary>
        public DataTable GetProducts() => ExecuteQuery("SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products");

        /// <summary>Получает уникальных поставщиков для фильтра</summary>
        public DataTable GetSuppliers() => ExecuteQuery("SELECT DISTINCT Postavshik FROM Products WHERE Postavshik IS NOT NULL AND Postavshik != ''");

        /// <summary>Аутентификация пользователя по логину и паролю</summary>
        public DataTable Login(string login, string password)
        {
            var dt = new DataTable();
            using var c = new MySqlConnection(_conn);
            using var a = new MySqlDataAdapter("SELECT Id, FIO, Role FROM Users WHERE Login = @login AND Password = @password", c);
            a.SelectCommand.Parameters.AddWithValue("@login", login);
            a.SelectCommand.Parameters.AddWithValue("@password", password);
            a.Fill(dt);
            return dt;
        }

        /// <summary>Получает все заказы с названиями товаров (JOIN)</summary>
        public DataTable GetOrders() => ExecuteQuery(@"SELECT o.Id, p.Name as ProductName, o.Status, o.Address, o.DateOrder, o.DateDelivery 
                                                       FROM Orders o JOIN Products p ON o.Articul = p.Id");

        /// <summary>Выполняет SQL-запрос и возвращает DataTable</summary>
        private DataTable ExecuteQuery(string sql)
        {
            var dt = new DataTable();
            using var c = new MySqlConnection(_conn);
            using var a = new MySqlDataAdapter(sql, c);
            a.Fill(dt);
            return dt;
        }
    }
}
