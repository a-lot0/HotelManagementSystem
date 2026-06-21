using Microsoft.Data.SqlClient;

namespace HotelConsoleApp
{
    public static class DatabaseHelper
    {
        // ВАЖНО: ИЗМЕНИТЕ СТРОКУ ПОДКЛЮЧЕНИЯ НА СВОЮ!
        private static string connectionString =
            "Server=DESKTOP-5ALG5QF\\SQLEXPRESS;Database=HotelDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static int ExecuteNonQuery(string sql)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteNonQuery();
        }

        public static object ExecuteScalar(string sql)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteScalar();
        }

        public static SqlDataReader ExecuteReader(string sql)
        {
            var conn = GetConnection();
            conn.Open();
            var cmd = new SqlCommand(sql, conn);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
    }
}