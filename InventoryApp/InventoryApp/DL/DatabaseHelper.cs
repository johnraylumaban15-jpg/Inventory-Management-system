using Microsoft.Data.SqlClient;

namespace InventoryApp.DL
{
    public static class DatabaseHelper
    {
        private const string ConnectionString =
            "Server=PC04\\SQLEXPRESS;Database=StockBuddyDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}

    