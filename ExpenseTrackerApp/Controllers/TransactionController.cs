using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Database;

namespace ExpenseTrackerApp.Controllers
{
    public static class TransactionController
    {
        public static bool AddTransaction(Transaction t)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"INSERT INTO [Transaction] (User_id, category_id, amount, date, type)
                                     VALUES (@userId, @catId, @amount, @date, @type)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", t.UserId);
                        cmd.Parameters.AddWithValue("@catId", t.CategoryId);
                        cmd.Parameters.AddWithValue("@amount", t.Amount);
                        cmd.Parameters.AddWithValue("@date", t.Date);
                        cmd.Parameters.AddWithValue("@type", t.Type);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool UpdateTransaction(Transaction t)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"UPDATE [Transaction] 
                                     SET category_id = @catId, amount = @amount, date = @date, type = @type 
                                     WHERE Transaction_id = @id AND User_id = @userId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@catId", t.CategoryId);
                        cmd.Parameters.AddWithValue("@amount", t.Amount);
                        cmd.Parameters.AddWithValue("@date", t.Date);
                        cmd.Parameters.AddWithValue("@type", t.Type);
                        cmd.Parameters.AddWithValue("@id", t.TransactionId);
                        cmd.Parameters.AddWithValue("@userId", t.UserId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaction updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool DeleteTransaction(int transactionId, int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM [Transaction] WHERE Transaction_id = @id AND User_id = @userId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", transactionId);
                        cmd.Parameters.AddWithValue("@userId", userId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Transaction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static List<Transaction> GetAllTransactions(int userId)
        {
            List<Transaction> transactions = new List<Transaction>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"SELECT t.Transaction_id, t.User_id, t.category_id, t.amount, t.date, t.type, c.name as CategoryName 
                                     FROM [Transaction] t 
                                     LEFT JOIN Categories c ON t.category_id = c.category_id 
                                     WHERE t.User_id = @userId 
                                     ORDER BY t.date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transaction t = new Transaction
                                {
                                    TransactionId = Convert.ToInt32(reader["Transaction_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    CategoryId = Convert.ToInt32(reader["category_id"]),
                                    Amount = Convert.ToDecimal(reader["amount"]),
                                    Date = Convert.ToDateTime(reader["date"]),
                                    Type = reader["type"].ToString(),
                                    CategoryName = reader["CategoryName"].ToString()
                                };
                                transactions.Add(t);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return transactions;
        }

        public static Transaction GetTransactionById(int transactionId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"SELECT t.Transaction_id, t.User_id, t.category_id, t.amount, t.date, t.type, c.name as CategoryName 
                                     FROM [Transaction] t 
                                     LEFT JOIN Categories c ON t.category_id = c.category_id 
                                     WHERE t.Transaction_id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", transactionId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Transaction
                                {
                                    TransactionId = Convert.ToInt32(reader["Transaction_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    CategoryId = Convert.ToInt32(reader["category_id"]),
                                    Amount = Convert.ToDecimal(reader["amount"]),
                                    Date = Convert.ToDateTime(reader["date"]),
                                    Type = reader["type"].ToString(),
                                    CategoryName = reader["CategoryName"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public static List<Transaction> GetTransactionsByType(int userId, string type)
        {
            List<Transaction> transactions = new List<Transaction>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"SELECT t.Transaction_id, t.User_id, t.category_id, t.amount, t.date, t.type, c.name as CategoryName 
                                     FROM [Transaction] t 
                                     LEFT JOIN Categories c ON t.category_id = c.category_id 
                                     WHERE t.User_id = @userId AND t.type = @type 
                                     ORDER BY t.date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@type", type);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Transaction t = new Transaction
                                {
                                    TransactionId = Convert.ToInt32(reader["Transaction_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    CategoryId = Convert.ToInt32(reader["category_id"]),
                                    Amount = Convert.ToDecimal(reader["amount"]),
                                    Date = Convert.ToDateTime(reader["date"]),
                                    Type = reader["type"].ToString(),
                                    CategoryName = reader["CategoryName"].ToString()
                                };
                                transactions.Add(t);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return transactions;
        }
    }
}