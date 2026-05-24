using System.Data;
using MySql.Data.MySqlClient;

namespace NaMySql
{
    public class DatabaseHelper
    {
        private string conn = @"Server=localhost;Database=OrderManagementDB;Uid=root;Pwd=your_password;Charset=utf8mb4;";

        public DataTable GetProducts()
        {
            string sql = "SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                a.Fill(dt);
            return dt;
        }

        public DataTable GetProductsFiltered(string search, string supplier)
        {
            string sql = "SELECT Id, Category, Name, Description, Proizvoditel, Postavshik, Price, EdIz, Quantity, Discount, Photo FROM Products WHERE 1=1";
            
            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (Name LIKE @search OR Description LIKE @search OR Proizvoditel LIKE @search)";
            }
            if (!string.IsNullOrEmpty(supplier) && supplier != "Все поставщики")
            {
                sql += " AND Postavshik = @supplier";
            }

            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                {
                    if (!string.IsNullOrEmpty(search))
                        a.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    if (!string.IsNullOrEmpty(supplier) && supplier != "Все поставщики")
                        a.SelectCommand.Parameters.AddWithValue("@supplier", supplier);
                    a.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetSuppliers()
        {
            string sql = "SELECT DISTINCT Postavshik FROM Products";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                a.Fill(dt);
            return dt;
        }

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

        public DataTable GetOrders()
        {
            string sql = @"SELECT o.Id, p.Name as ProductName, o.Status, o.Address, o.DateOrder, o.DateDelivery 
                          FROM Orders o JOIN Products p ON o.ProductId = p.Id";
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            using (MySqlDataAdapter a = new MySqlDataAdapter(sql, c))
                a.Fill(dt);
            return dt;
        }
    }
}
