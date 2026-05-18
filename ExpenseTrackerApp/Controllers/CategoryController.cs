using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Database;

namespace ExpenseTrackerApp.Controllers
{
    public static class CategoryController
    {
        public static bool AddCategory(Category c)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "INSERT INTO Categories (User_id, name, type) VALUES (@userId, @name, @type)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", c.UserId);
                        cmd.Parameters.AddWithValue("@name", c.Name);
                        cmd.Parameters.AddWithValue("@type", c.Type);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Category added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool UpdateCategory(Category c)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "UPDATE Categories SET name = @name, type = @type WHERE category_id = @id AND User_id = @userId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", c.Name);
                        cmd.Parameters.AddWithValue("@type", c.Type);
                        cmd.Parameters.AddWithValue("@id", c.CategoryId);
                        cmd.Parameters.AddWithValue("@userId", c.UserId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool DeleteCategory(int categoryId, int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Check if any transactions use this category
                    string checkQuery = "SELECT COUNT(*) FROM [Transaction] WHERE category_id = @catId AND User_id = @userId";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@catId", categoryId);
                        checkCmd.Parameters.AddWithValue("@userId", userId);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Cannot delete category. There are " + count + " transactions using this category.",
                                "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Delete the category
                    string deleteQuery = "DELETE FROM Categories WHERE category_id = @id AND User_id = @userId";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@id", categoryId);
                        deleteCmd.Parameters.AddWithValue("@userId", userId);

                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static List<Category> GetAllCategories(int userId)
        {
            List<Category> categories = new List<Category>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT category_id, User_id, name, type FROM Categories WHERE User_id = @userId ORDER BY type, name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Category c = new Category
                                {
                                    CategoryId = Convert.ToInt32(reader["category_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    Name = reader["name"].ToString(),
                                    Type = reader["type"].ToString()
                                };
                                categories.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return categories;
        }

        public static List<Category> GetCategoriesByType(int userId, string type)
        {
            List<Category> categories = new List<Category>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT category_id, User_id, name, type FROM Categories WHERE User_id = @userId AND type = @type ORDER BY name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@type", type);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Category c = new Category
                                {
                                    CategoryId = Convert.ToInt32(reader["category_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    Name = reader["name"].ToString(),
                                    Type = reader["type"].ToString()
                                };
                                categories.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return categories;
        }
    }
}