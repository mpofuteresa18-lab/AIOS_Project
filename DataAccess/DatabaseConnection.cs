using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Server=localhost;Database=AIOS_Project;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
