using Microsoft.Data.SqlClient;

namespace InventoryApp.DL;

public static class DatabaseHelper
{
    private const string ConnectionString =
      "Server=(localdb)\\MSSQLLocalDB;Database=InventoryAppDb;Trusted_Connection=True;TrustServerCertificate=True;";


    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
