using System.Data;
using MySql.Data.MySqlClient;

namespace NaMySql
{
    /// <summary>Класс для работы с базой данных MySQL</summary>
    public class DatabaseHelper
    {
        private readonly string _conn = @"Server=localhost;Database=OrderManagementDB;Uid=root;Pwd=your_password;Charset=utf8mb4;";

        /// <summary>Получает все товары из базы данных</summary>
        /// <returns>DataTable с данными товаров</returns>
        public DataTable GetProducts() => ExecuteQuery("SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products");

        /// <summary>Выполняет аутентификацию пользователя по логину и паролю</summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="password">Пароль пользователя</param>
        /// <returns>DataTable с данными пользователя (Id, FIO, Role) или пустая таблица при ошибке</returns>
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

        /// <summary>Получает все заказы из базы данных</summary>
        /// <returns>DataTable с данными заказов</returns>
        public DataTable GetOrders() => ExecuteQuery("SELECT Id, Articul, Status, Address, DateOrder, DateDelivery FROM Orders");

        /// <summary>Удаляет товар по идентификатору</summary>
        /// <param name="id">Идентификатор товара для удаления</param>
        /// <returns>True если удаление успешно, иначе False</returns>
        public bool DeleteProduct(int id) => ExecuteCommand("DELETE FROM Products WHERE Id = @id", p => p.AddWithValue("@id", id)) > 0;

        /// <summary>Добавляет новый товар в базу данных</summary>
        /// <param name="name">Наименование товара</param>
        /// <param name="category">Категория товара</param>
        /// <param name="desc">Описание товара</param>
        /// <param name="manuf">Производитель</param>
        /// <param name="supp">Поставщик</param>
        /// <param name="price">Цена товара</param>
        /// <param name="unit">Единица измерения</param>
        /// <param name="qty">Количество на складе</param>
        /// <param name="disc">Скидка в процентах</param>
        /// <returns>True если добавление успешно, иначе False</returns>
        public bool AddProduct(string name, string category, string desc, string manuf, string supp, decimal price, string unit, int qty, int disc)
        {
            const string sql = @"INSERT INTO Products (Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo)
                                 VALUES (@category, @name, @desc, @manuf, @supp, @price, @unit, @qty, @disc, 'default.jpg')";
            return ExecuteCommand(sql, p =>
            {
                p.AddWithValue("@category", category); p.AddWithValue("@name", name); p.AddWithValue("@desc", desc);
                p.AddWithValue("@manuf", manuf); p.AddWithValue("@supp", supp); p.AddWithValue("@price", price);
                p.AddWithValue("@unit", unit); p.AddWithValue("@qty", qty); p.AddWithValue("@disc", disc);
            }) > 0;
        }

        /// <summary>Выполняет SQL-запрос и возвращает результаты в DataTable</summary>
        /// <param name="sql">SQL-запрос для выполнения</param>
        /// <returns>DataTable с результатами запроса</returns>
        private DataTable ExecuteQuery(string sql)
        {
            var dt = new DataTable();
            using var c = new MySqlConnection(_conn);
            using var a = new MySqlDataAdapter(sql, c);
            a.Fill(dt);
            return dt;
        }

        /// <summary>Выполняет SQL-команду с параметрами</summary>
        /// <param name="sql">SQL-команда для выполнения</param>
        /// <param name="addParams">Делегат для добавления параметров команды</param>
        /// <returns>Количество затронутых строк или 0 при ошибке</returns>
        private int ExecuteCommand(string sql, Action<MySqlCommand> addParams)
        {
            try
            {
                using var c = new MySqlConnection(_conn);
                c.Open();
                var cmd = new MySqlCommand(sql, c);
                addParams(cmd);
                return cmd.ExecuteNonQuery();
            }
            catch { return 0; }
        }
    }
}