using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Database;

namespace ExpenseTrackerApp.Controllers
{
    public static class ReportController
    {
        public static Report GetMonthlyReport(int userId, int month, int year)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Get all transactions for the month
                    string query = @"SELECT t.amount, t.date, t.type, c.name as CategoryName 
                                     FROM [Transaction] t 
                                     LEFT JOIN Categories c ON t.category_id = c.category_id 
                                     WHERE t.User_id = @userId 
                                     AND MONTH(t.date) = @month AND YEAR(t.date) = @year 
                                     ORDER BY t.date DESC";

                    StringBuilder reportData = new StringBuilder();
                    reportData.AppendLine($"MONTHLY REPORT - {month}/{year}");
                    reportData.AppendLine("=".PadRight(50, '='));
                    reportData.AppendLine();
                    reportData.AppendLine("TRANSACTIONS:");
                    reportData.AppendLine("Date".PadRight(12) + "Category".PadRight(20) + "Type".PadRight(10) + "Amount");
                    reportData.AppendLine("-".PadRight(50, '-'));

                    decimal totalIncome = 0;
                    decimal totalExpense = 0;

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@month", month);
                        cmd.Parameters.AddWithValue("@year", year);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal amount = Convert.ToDecimal(reader["amount"]);
                                string type = reader["type"].ToString();
                                string category = reader["CategoryName"].ToString();
                                DateTime date = Convert.ToDateTime(reader["date"]);

                                if (type == "Income")
                                    totalIncome += amount;
                                else
                                    totalExpense += amount;

                                reportData.AppendLine($"{date:yyyy-MM-dd}".PadRight(12) +
                                                    category.PadRight(20) +
                                                    type.PadRight(10) +
                                                    amount.ToString("N2").PadLeft(10));
                            }
                        }
                    }

                    reportData.AppendLine();
                    reportData.AppendLine("SUMMARY:");
                    reportData.AppendLine($"Total Income:  ETB {totalIncome:N2}");
                    reportData.AppendLine($"Total Expense: ETB {totalExpense:N2}");
                    reportData.AppendLine($"Balance:       ETB {(totalIncome - totalExpense):N2}");
                    reportData.AppendLine();
                    reportData.AppendLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                    // Save report to database
                    string insertQuery = "INSERT INTO Reports (User_id, type, data, Created_at) VALUES (@userId, @type, @data, @createdAt); SELECT SCOPE_IDENTITY();";
                    Report report = new Report();

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@userId", userId);
                        insertCmd.Parameters.AddWithValue("@type", $"Monthly_{year}_{month}");
                        insertCmd.Parameters.AddWithValue("@data", reportData.ToString());
                        insertCmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                        int reportId = Convert.ToInt32(insertCmd.ExecuteScalar());
                        report.ReportId = reportId;
                        report.UserId = userId;
                        report.Type = $"Monthly_{year}_{month}";
                        report.Data = reportData.ToString();
                        report.CreatedAt = DateTime.Now;
                    }

                    MessageBox.Show("Report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return report;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static ExpenseSummary GetSummaryByDateRange(int userId, DateTime fromDate, DateTime toDate)
        {
            ExpenseSummary summary = new ExpenseSummary();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Get income in range
                    string incomeQuery = @"SELECT ISNULL(SUM(amount), 0) FROM [Transaction] 
                                           WHERE User_id = @userId AND type = 'Income' 
                                           AND date >= @fromDate AND date <= @toDate";

                    using (SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn))
                    {
                        incomeCmd.Parameters.AddWithValue("@userId", userId);
                        incomeCmd.Parameters.AddWithValue("@fromDate", fromDate);
                        incomeCmd.Parameters.AddWithValue("@toDate", toDate);
                        summary.TotalIncome = Convert.ToDecimal(incomeCmd.ExecuteScalar());
                    }

                    // Get expense in range
                    string expenseQuery = @"SELECT ISNULL(SUM(amount), 0) FROM [Transaction] 
                                            WHERE User_id = @userId AND type = 'Expense' 
                                            AND date >= @fromDate AND date <= @toDate";

                    using (SqlCommand expenseCmd = new SqlCommand(expenseQuery, conn))
                    {
                        expenseCmd.Parameters.AddWithValue("@userId", userId);
                        expenseCmd.Parameters.AddWithValue("@fromDate", fromDate);
                        expenseCmd.Parameters.AddWithValue("@toDate", toDate);
                        summary.TotalExpense = Convert.ToDecimal(expenseCmd.ExecuteScalar());
                    }

                    summary.UserId = userId;
                    summary.FromDate = fromDate;
                    summary.ToDate = toDate;
                    summary.Calculate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting summary: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return summary;
        }

        public static List<Report> GetAllReports(int userId)
        {
            List<Report> reports = new List<Report>();
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT report_id, User_id, type, data, Created_at FROM Reports WHERE User_id = @userId ORDER BY Created_at DESC";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Report r = new Report
                                {
                                    ReportId = Convert.ToInt32(reader["report_id"]),
                                    UserId = Convert.ToInt32(reader["User_id"]),
                                    Type = reader["type"].ToString(),
                                    Data = reader["data"].ToString(),
                                    CreatedAt = Convert.ToDateTime(reader["Created_at"])
                                };
                                reports.Add(r);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reports: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return reports;
        }
    }
}