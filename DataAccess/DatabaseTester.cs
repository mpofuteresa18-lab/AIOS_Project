using System;
using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class DatabaseTest
    {
        public bool TestConnection()
        {
            DatabaseConnection db = new DatabaseConnection();

            try
            {
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}