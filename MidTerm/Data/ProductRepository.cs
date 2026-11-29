using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using MidTerm.Models;

namespace MidTerm.Data
{
    public class ProductRepository
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["InventoryConnection"].ConnectionString;


        public Product ReadProduct(SqlDataReader reader)
        {
            Product product = new Product();

            product.ProductId = Convert.ToInt32(reader["ProductId"]);
            product.ProductName = reader["ProductName"].ToString();
            product.CategoryId = Convert.ToInt32(reader["CategoryId"]);
            product.PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]);
            product.SalePrice = Convert.ToDecimal(reader["SalePrice"]);
            product.Quantity = Convert.ToInt32(reader["Quantity"]);
            product.MinimumStock = Convert.ToInt32(reader["MinimumStock"]);
            product.IsActive = Convert.ToBoolean(reader["IsActive"]);
            product.CategoryName = reader["CategoryName"].ToString();

            return product;
        }

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            string selectQuery = "SELECT Products.*, Categories.CategoryName " + "FROM Products INNER JOIN Categories " + "ON Products.CategoryId = Categories.CategoryId";


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = ReadProduct(reader);
                        products.Add(product);
                    }
                }
            }

            return products;
        }

        public Product GetById(int id)
        {
            Product product = null;

            string selectQuery = "SELECT Products.*, Categories.CategoryName " + "FROM Products INNER JOIN Categories " + "ON Products.CategoryId = Categories.CategoryId " + "WHERE Products.ProductId = @Id";


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = ReadProduct(reader);
                    }
                }
            }

            return product;
        }

        public void Add(Product product)
        {
            string insertQuery = "INSERT INTO Products " + "(ProductName, CategoryId, PurchasePrice, SalePrice, Quantity, MinimumStock, IsActive) " + "VALUES (@ProductName, @CategoryId, @PurchasePrice, @SalePrice, @Quantity, @MinimumStock, @IsActive)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                cmd.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                cmd.Parameters.AddWithValue("@SalePrice", product.SalePrice);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@MinimumStock", product.MinimumStock);
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Product product)
        {
            string updateQuery =
                "UPDATE Products SET " +


                "ProductName = @ProductName, " +
                "CategoryId = @CategoryId, " +
                "PurchasePrice = @PurchasePrice, " +

                "SalePrice = @SalePrice, " +

                "Quantity = @Quantity, " +
                "MinimumStock = @MinimumStock, " +
                "IsActive = @IsActive " + "WHERE ProductId = @ProductId";


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                cmd.Parameters.AddWithValue("@PurchasePrice", product.PurchasePrice);
                cmd.Parameters.AddWithValue("@SalePrice", product.SalePrice);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@MinimumStock", product.MinimumStock);
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string deleteQuery = "DELETE FROM Products WHERE ProductId = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Product> Search(string keyword, int? categoryId)
        {
            List<Product> products = new List<Product>();

            string selectQuery =
                "SELECT Products.*, Categories.CategoryName " +
                "FROM Products INNER JOIN Categories " + "ON Products.CategoryId = Categories.CategoryId " + "WHERE 1 = 1";



            if (!string.IsNullOrWhiteSpace(keyword))
            {
                selectQuery += " AND Products.ProductName LIKE @Keyword";
            }

            if (categoryId.HasValue)
            {
                selectQuery += " AND Products.CategoryId = @CategoryId";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                }

                if (categoryId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                }

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = ReadProduct(reader);
                        products.Add(product);
                    }
                }
            }

            return products;
        }

        public List<Product> GetLowStockProducts()
        {
            List<Product> products = new List<Product>();

            string selectQuery =
                "SELECT Products.*, Categories.CategoryName " +
                "FROM Products INNER JOIN Categories " + "ON Products.CategoryId = Categories.CategoryId " + "WHERE Products.Quantity < Products.MinimumStock";



            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Product product = ReadProduct(reader);
                        products.Add(product);
                    }
                }
            }

            return products;
        }

        public bool ExistsDuplicate(string name, int categoryId, int productId)
        {
            string selectQuery =
                "SELECT COUNT(*) FROM Products " + "WHERE ProductName = @Name " +
                "AND CategoryId = @CategoryId " +
                "AND ProductId <> @ProductId";


            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);
                cmd.Parameters.AddWithValue("@ProductId", productId);

                conn.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }
    }
}