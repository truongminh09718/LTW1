using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace WebApp1.Models
{
    public class DatabaseHelper
    {
        private string _connectionString = "Server=localhost\\SQLEXPRESS;Database=default;User Id=HMINH\\truon;Password=;";

        public List<Product> GetProducts()
        {
            var products = new List<Product>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT p.ProductId, p.CategoryId, p.ProductName, p.Description, p.Price, p.Stock, p.CreatedDate,
                               c.CategoryName,
                               (SELECT COUNT(*) FROM Reviews WHERE ProductId = p.ProductId) AS ReviewCount,
                               (SELECT AVG(CAST(Rating AS FLOAT)) FROM Reviews WHERE ProductId = p.ProductId) AS AvgRating
                        FROM Products p
                        LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                        ORDER BY p.ProductId DESC
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    CategoryId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                                    ProductName = reader.GetString(2),
                                    Description = reader.GetString(3),
                                    Price = (decimal)reader.GetDouble(4),
                                    Stock = reader.GetInt32(5),
                                    CreatedDate = reader.GetDateTime(6),
                                    Category = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                    Rating = reader.IsDBNull(9) ? 0 : (int)reader.GetDouble(9)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
            }
            return products;
        }

        public Product GetProductById(int productId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT p.ProductId, p.CategoryId, p.ProductName, p.Description, p.Price, p.Stock, p.CreatedDate,
                               c.CategoryName
                        FROM Products p
                        LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                        WHERE p.ProductId = @ProductId
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", productId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    CategoryId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                                    ProductName = reader.GetString(2),
                                    Description = reader.GetString(3),
                                    Price = (decimal)reader.GetDouble(4),
                                    Stock = reader.GetInt32(5),
                                    CreatedDate = reader.GetDateTime(6),
                                    Category = reader.IsDBNull(7) ? "" : reader.GetString(7)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
            }
            return null;
        }

        public List<Category> GetCategories()
        {
            var categories = new List<Category>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT CategoryId, CategoryName, Description FROM Categories";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                categories.Add(new Category
                                {
                                    CategoryId = reader.GetInt32(0),
                                    CategoryName = reader.GetString(1),
                                    Description = reader.GetString(2)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
            }
            return categories;
        }

        public List<Product> SearchProducts(string keyword)
        {
            var products = new List<Product>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        EXEC SearchProducts @Keyword
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@Keyword", keyword);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    ProductId = reader.GetInt32(0),
                                    CategoryId = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                                    ProductName = reader.GetString(2),
                                    Description = reader.GetString(3),
                                    Price = (decimal)reader.GetDouble(4),
                                    Stock = reader.GetInt32(5),
                                    CreatedDate = reader.GetDateTime(6)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
            }
            return products;
        }

        public bool AddToCart(int userId, int productId, int quantity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO ShoppingCart (UserId, ProductId, Quantity)
                        VALUES (@UserId, @ProductId, @Quantity)
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }

        public bool CreateOrder(int userId, float totalAmount, string status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status)
                        VALUES (@UserId, GETDATE(), @TotalAmount, @Status)
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                        cmd.Parameters.AddWithValue("@Status", status);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Error: " + ex.Message);
                return false;
            }
        }
    }
}
