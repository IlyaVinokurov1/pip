using System.Data;
using MySql.Data.MySqlClient;

namespace NaMySql
{
    public class DatabaseHelper
    {
        private readonly string _conn = @"Server=localhost;Database=OrderManagementDB;Uid=root;Pwd=your_password;Charset=utf8mb4;";

        public DataTable GetProducts() => ExecuteQuery("SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products");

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

        public DataTable GetOrders() => ExecuteQuery("SELECT Id, Articul, Status, Address, DateOrder, DateDelivery FROM Orders");

        public bool DeleteProduct(int id) => ExecuteCommand("DELETE FROM Products WHERE Id = @id", p => p.AddWithValue("@id", id));

        public bool AddProduct(string name, string category, string description, string manufacturer, string supplier, decimal price, string unit, int quantity, int discount)
        {
            const string sql = @"INSERT INTO Products (Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo)
                                 VALUES (@category, @name, @description, @manufacturer, @supplier, @price, @unit, @quantity, @discount, 'default.jpg')";
            return ExecuteCommand(sql, p =>
            {
                p.AddWithValue("@category", category);
                p.AddWithValue("@name", name);
                p.AddWithValue("@description", description);
                p.AddWithValue("@manufacturer", manufacturer);
                p.AddWithValue("@supplier", supplier);
                p.AddWithValue("@price", price);
                p.AddWithValue("@unit", unit);
                p.AddWithValue("@quantity", quantity);
                p.AddWithValue("@discount", discount);
            });
        }

        private DataTable ExecuteQuery(string sql)
        {
            var dt = new DataTable();
            using var c = new MySqlConnection(_conn);
            using var a = new MySqlDataAdapter(sql, c);
            a.Fill(dt);
            return dt;
        }

        private bool ExecuteCommand(string sql, Action<MySqlCommand> configureParams)
        {
            try
            {
                using var c = new MySqlConnection(_conn);
                c.Open();
                using var cmd = new MySqlCommand(sql, c);
                configureParams(cmd.Parameters);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch { return false; }
        }
    }
}