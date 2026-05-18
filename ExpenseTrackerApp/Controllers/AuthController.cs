using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using ExpenseTrackerApp.Models;
using ExpenseTrackerApp.Database;
using ExpenseTrackerApp;
namespace ExpenseTrackerApp.Controllers
{
    public static class AuthController
    {
        public static bool Register(User user)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE User_name = @username";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", user.UserName);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Username already exists!", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Insert new user
                    string insertQuery = @"INSERT INTO Users (First_name, Last_name, Email, User_name, Password, Age, created_at) 
                                           VALUES (@firstName, @lastName, @email, @userName, @password, @age, @createdAt);
                                           SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", user.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", user.LastName);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@userName", user.UserName);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@age", user.Age);
                        cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                        int newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                        user.UserId = newUserId;

                        // Create profile for user
                        string profileQuery = "INSERT INTO Profiles (User_id) VALUES (@userId)";
                        using (SqlCommand profileCmd = new SqlCommand(profileQuery, conn))
                        {
                            profileCmd.Parameters.AddWithValue("@userId", newUserId);
                            profileCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Registration successful! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static User Login(string userName, string password)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT user_id, First_name, Last_name, Email, User_name, Password, Age, created_at FROM Users WHERE User_name = @username AND Password = @password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", userName);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                User user = new User
                                {
                                    UserId = Convert.ToInt32(reader["user_id"]),
                                    FirstName = reader["First_name"].ToString(),
                                    LastName = reader["Last_name"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    UserName = reader["User_name"].ToString(),
                                    Password = reader["Password"].ToString(),
                                    Age = Convert.ToDateTime(reader["Age"]),
                                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                                };
                                return user;
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static void Logout()
        {
            MainForm.LoggedInUserId = 0;
            MainForm.LoggedInUserName = "";
        }

        public static bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Verify old password
                    string verifyQuery = "SELECT COUNT(*) FROM Users WHERE user_id = @userId AND Password = @oldPassword";
                    using (SqlCommand verifyCmd = new SqlCommand(verifyQuery, conn))
                    {
                        verifyCmd.Parameters.AddWithValue("@userId", userId);
                        verifyCmd.Parameters.AddWithValue("@oldPassword", oldPassword);
                        int count = (int)verifyCmd.ExecuteScalar();
                        if (count == 0)
                        {
                            MessageBox.Show("Old password is incorrect!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Update password
                    string updateQuery = "UPDATE Users SET Password = @newPassword WHERE user_id = @userId";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                        updateCmd.Parameters.AddWithValue("@userId", userId);
                        updateCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing password: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}