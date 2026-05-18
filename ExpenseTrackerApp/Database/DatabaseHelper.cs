using System.Data.SqlClient;

namespace ExpenseTrackerApp.Database
{
    public static class DatabaseHelper
    {
        // ADD TrustServerCertificate=true to fix certificate error
        private const string ConnectionString = "Data Source=(localdb)/ProjectModels;Initial Catalog = ExpenseTrackerDB; Integrated Security = True; Connect Timeout = 30; Encrypt=True;Trust Server Certificate=True;Application Intent = ReadWrite; Multi Subnet Failover=False;Command Timeout = 30";

        // Alternative for full SQL Server:
        // private const string ConnectionString = "Server=localhost;Database=ExpenseTrackerDB;Integrated Security=True;TrustServerCertificate=True;";

        // Alternative for SQL Express:
        // private const string ConnectionString = "Server=.\\SQLEXPRESS;Database=ExpenseTrackerDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}