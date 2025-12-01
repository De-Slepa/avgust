using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace AvgustApp
{
    public class DatabaseHelper
    {
        private static string connectionString = "Server=localhost;Database=avgust_db;Uid=root;Pwd=root;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool ValidateUser(string username, string password, out string role, out int userId, out string fullName)
        {
            role = null;
            userId = 0;
            fullName = null;

            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, role, full_name FROM users WHERE username = @username AND password = @password";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = reader.GetInt32("id");
                                role = reader.GetString("role");
                                fullName = reader.GetString("full_name");
                                return true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}");
                }
            }
            return false;
        }

        public static DataTable GetProducts()
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM products ORDER BY category, name";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}");
                }
            }
            return dt;
        }

        public static bool UpdateProduct(int productId, decimal quantity, decimal price)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE products SET quantity = @quantity, price = @price WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@id", productId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления продукта: {ex.Message}");
                    return false;
                }
            }
        }

        public static bool CreateOrder(int customerId, int productId, decimal quantity)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO orders (customer_id, product_id, quantity, status) VALUES (@customerId, @productId, @quantity, 'pending')";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                        cmd.Parameters.AddWithValue("@productId", productId);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка создания заявки: {ex.Message}");
                    return false;
                }
            }
        }

        public static DataTable GetOrders(string status = null)
        {
            DataTable dt = new DataTable();
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT o.*, u.full_name as customer_name, p.name as product_name 
                                   FROM orders o 
                                   JOIN users u ON o.customer_id = u.id 
                                   JOIN products p ON o.product_id = p.id";

                    if (!string.IsNullOrEmpty(status))
                    {
                        query += " WHERE o.status = @status";
                    }

                    query += " ORDER BY o.order_date DESC";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(status))
                        {
                            cmd.Parameters.AddWithValue("@status", status);
                        }

                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}");
                }
            }
            return dt;
        }

        public static bool UpdateOrderStatus(int orderId, string status)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    // Если заявка подтверждается, уменьшаем количество на складе
                    if (status == "approved")
                    {
                        // Получаем информацию о заявке
                        string getOrderQuery = "SELECT product_id, quantity FROM orders WHERE id = @orderId";
                        int productId = 0;
                        decimal quantity = 0;

                        using (var cmd = new MySqlCommand(getOrderQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@orderId", orderId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    productId = reader.GetInt32("product_id");
                                    quantity = reader.GetDecimal("quantity");
                                }
                            }
                        }

                        // Уменьшаем количество на складе
                        if (productId > 0)
                        {
                            string updateProductQuery = "UPDATE products SET quantity = quantity - @quantity WHERE id = @productId AND quantity >= @quantity";
                            using (var cmd = new MySqlCommand(updateProductQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@quantity", quantity);
                                cmd.Parameters.AddWithValue("@productId", productId);
                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    MessageBox.Show("Недостаточно товара на складе!");
                                    return false;
                                }
                            }
                        }
                    }

                    // Обновляем статус заявки
                    string updateOrderQuery = "UPDATE orders SET status = @status WHERE id = @orderId";
                    using (var cmd = new MySqlCommand(updateOrderQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления заявки: {ex.Message}");
                    return false;
                }
            }
        }
    }
}