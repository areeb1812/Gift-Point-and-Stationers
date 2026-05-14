using MySql.Data.MySqlClient;
using System.Data;
using System.Configuration;

namespace Database_Project
{
    public class DatabaseHelper
    {
        private readonly string connStr = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;

        public DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM User";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }
        public DataTable GetProducts()
        {
            DataTable dt = new DataTable();
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT ProductID,Name,Description,Price,StockQty FROM Product";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }
        public void AddProduct(string name, string description, int stockQty, decimal price)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO Product (Name, Description, StockQty, Price) VALUES (@name, @description, @stockQty, @price)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@description", description);
                    cmd.Parameters.AddWithValue("@stockQty", stockQty);
                    cmd.Parameters.AddWithValue("@price", price);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int productId)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM Product WHERE ProductID = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
        }
        public int CreateOrder(int userId, decimal totalAmount)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO Orders (UserID, TotalAmount, OrderDate) VALUES (@userId, @total, NOW()); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@total", totalAmount);
                return Convert.ToInt32(cmd.ExecuteScalar()); // Return new OrderID
            }
        }

        public void AddOrderItem(int orderId, int productId, int quantity, decimal price)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO OrderItem (OrderID, ProductID, Quantity, UnitPrice) VALUES (@orderId, @productId, @qty, @unitprice)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@unitprice", price);
                cmd.ExecuteNonQuery();
            }
        }

        public (decimal totalSales, int totalInvoices) GetSalesOverview()
        {
            decimal totalSales = 0;
            int totalInvoices = 0;

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // Total Sales
                string totalSalesQuery = "SELECT SUM(TotalAmount) FROM Orders";
                MySqlCommand cmd1 = new MySqlCommand(totalSalesQuery, conn);
                var result1 = cmd1.ExecuteScalar();
                totalSales = result1 != DBNull.Value ? Convert.ToDecimal(result1) : 0;

                // Total Invoices
                string invoiceQuery = "SELECT COUNT(*) FROM Orders";
                MySqlCommand cmd2 = new MySqlCommand(invoiceQuery, conn);
                totalInvoices = Convert.ToInt32(cmd2.ExecuteScalar());
            }

            return (totalSales, totalInvoices);
        }
        public int GetTotalCustomers()
        {
            int count = 0;
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM customerservice"; // This is the correct table based on your schema
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return count;
        }
        public void AddCustomer(string name, string contactNumber, int loyaltyPoints)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO customerservice (Name, PhoneNumber, LoyaltyPoints) VALUES (@name, @contactNumber, @loyaltyPoints)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@contactNumber", contactNumber);
                    cmd.Parameters.AddWithValue("@loyaltyPoints", loyaltyPoints);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCustomer(string contactNumber)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM customerservice WHERE PhoneNumber = @contactNumber";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@contactNumber", contactNumber);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();
            string query = "SELECT CustomerID AS 'ID', Name AS 'Name', PhoneNumber AS 'Phone Number', LoyaltyPoints AS 'Loyalty Points' FROM customerservice;";

            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(query, conn))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(dt);
            }

            return dt;
        }
        public DataTable GetRecentSales()
        {
            DataTable dt = new DataTable();
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"
            SELECT 
                o.OrderID AS 'Invoice ID',
                u.name AS 'Cashier Name',
                OrderDate AS 'Date',
                o.TotalAmount AS 'Total Amount'
            FROM orders o
            JOIN user u ON o.userID = u.userID
            ORDER BY OrderDate DESC
            LIMIT 10";
                using (var cmd = new MySqlCommand(query, conn))
                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
        public DataTable GetCustomersByPhoneNumber(string phoneNumber)
        {
            DataTable dt = new DataTable();
            string query = @"
            SELECT CustomerID AS 'ID',
            Name AS 'Name',
            PhoneNumber AS 'Phone Number'
            FROM customerservice
            WHERE PhoneNumber LIKE @PhoneNumber;";
            using (var conn = new MySqlConnection(connStr))
            using (var cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber + "%");

                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
        public DataTable GetInvoiceById(int invoiceId)
        {
            DataTable dt = new DataTable();
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = @"
            SELECT 
                o.OrderID AS 'Invoice ID',
                u.name AS 'Cashier Name',
                o.OrderDate AS 'Date',
                o.TotalAmount AS 'Total Amount'
            FROM orders o
            JOIN user u ON o.userID = u.userID
            WHERE o.OrderID = @invoiceId";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@invoiceId", invoiceId);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
        public void DecreaseStock(int productId, int quantity)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE Product SET StockQty = StockQty - @Quantity WHERE ProductID = @ProductID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    cmd.ExecuteNonQuery();
                }
            }
        }




    }
}

