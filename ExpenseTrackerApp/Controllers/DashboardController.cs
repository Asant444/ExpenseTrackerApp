using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Database;

namespace ExpenseTrackerApp.Controllers
{
    public static class DashboardController
    {
        public static decimal GetTotalIncome(int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT ISNULL(SUM(amount), 0) FROM [Transaction] WHERE User_id = @userId AND type = 'Income'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        return Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting total income: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static decimal GetTotalExpense(int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT ISNULL(SUM(amount), 0) FROM [Transaction] WHERE User_id = @userId AND type = 'Expense'";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        return Convert.ToDecimal(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting total expense: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        public static decimal GetBalance(int userId)
        {
            return GetTotalIncome(userId) - GetTotalExpense(userId);
        }

        public static List<Transaction> GetRecentTransactions(int userId, int count)
        {
            List<Transaction> transactions = new List<Transaction>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"SELECT TOP (@count) t.Transaction_id, t.User_id, t.category_id, t.amount, t.date, t.type, c.name as CategoryName 
                                     FROM [Transaction] t 
                                     LEFT JOIN Categories c ON t.category_id = c.category_id 
                                     WHERE t.User_id = @userId 
                                     ORDER BY t.date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@count", count);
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
                MessageBox.Show("Error loading recent transactions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return transactions;
        }

        public static ExpenseSummary GetMonthlySummary(int userId, int month, int year)
        {
            ExpenseSummary summary = new ExpenseSummary();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Get income for the month
                    string incomeQuery = @"SELECT ISNULL(SUM(amount), 0) FROM [Transaction] 
                                           WHERE User_id = @userId AND type = 'Income' 
                                           AND MONTH(date) = @month AND YEAR(date) = @year";

                    using (SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn))
                    {
                        incomeCmd.Parameters.AddWithValue("@userId", userId);
                        incomeCmd.Parameters.AddWithValue("@month", month);
                        incomeCmd.Parameters.AddWithValue("@year", year);
                        summary.TotalIncome = Convert.ToDecimal(incomeCmd.ExecuteScalar());
                    }

                    // Get expense for the month
                    string expenseQuery = @"SELECT ISNULL(SUM(amount), 0) FROM [Transaction] 
                                            WHERE User_id = @userId AND type = 'Expense' 
                                            AND MONTH(date) = @month AND YEAR(date) = @year";

                    using (SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn))
                    {
                        expenseCmd.Parameters.AddWithValue("@userId", userId);
                        expenseCmd.Parameters.AddWithValue("@month", month);
                        expenseCmd.Parameters.AddWithValue("@year", year);
                        summary.TotalExpense = Convert.ToDecimal(expenseCmd.ExecuteScalar());
                    }

                    summary.UserId = userId;
                    summary.FromDate = new DateTime(year, month, 1);
                    summary.ToDate = new DateTime(year, month, DateTime.DaysInMonth(year, month));
                    summary.Calculate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting monthly summary: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return summary;
        }
    }
}