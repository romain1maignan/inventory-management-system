using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using MidTerm.Models;

namespace MidTerm.Data
{
    public class CategoryRepository
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["InventoryConnection"].ConnectionString;

        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();

            string selectQuery = "SELECT * FROM Categories";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Category category = new Category();

                        category.CategoryId = Convert.ToInt32(reader["CategoryId"]);
                        category.CategoryName = reader["CategoryName"].ToString();

                        if (reader["Description"] != DBNull.Value)
                        {
                            category.Description = reader["Description"].ToString();
                        }

                        categories.Add(category);
                    }
                }
            }

            return categories;
        }

        public Category GetById(int id)
        {
            Category category = null;

            string selectQuery = "SELECT * FROM Categories WHERE CategoryId = @Id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        category = new Category();

                        category.CategoryId = Convert.ToInt32(reader["CategoryId"]);
                        category.CategoryName = reader["CategoryName"].ToString();

                        if (reader["Description"] != DBNull.Value)
                        {
                            category.Description = reader["Description"].ToString();
                        }
                    }
                }
            }

            return category;
        }
    }
}