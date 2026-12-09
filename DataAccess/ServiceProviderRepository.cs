using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AIOS.Models;

namespace AIOS.DataAccess
{
    public class ServiceProviderRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        // Register a new service provider
        public bool RegisterServiceProvider(
            ServiceProvider provider, string password)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    string userQuery = @"
                        INSERT INTO Users
                        (FullName, Username, Password, ContactNumber)
                        VALUES
                        (@FullName, @Username, @Password, @ContactNumber);

                        SELECT SCOPE_IDENTITY();";

                    SqlCommand userCommand =
                        new SqlCommand(userQuery, connection, transaction);

                    userCommand.Parameters.AddWithValue(
                        "@FullName", provider.FullName);

                    userCommand.Parameters.AddWithValue(
                        "@Username", provider.Username);

                    userCommand.Parameters.AddWithValue(
                        "@Password", password);

                    userCommand.Parameters.AddWithValue(
                        "@ContactNumber", provider.ContactNumber);

                    int userID = Convert.ToInt32(
                        userCommand.ExecuteScalar());

                    string providerQuery = @"
                        INSERT INTO ServiceProviders
                        (UserID, ServiceType, Address, Region,
                         BusinessRegistration, IsAvailable, IsApproved)
                        VALUES
                        (@UserID, @ServiceType, @Address, @Region,
                         @BusinessRegistration, 1, 0)";

                    SqlCommand providerCommand =
                        new SqlCommand(
                            providerQuery, connection, transaction);

                    providerCommand.Parameters.AddWithValue(
                        "@UserID", userID);

                    providerCommand.Parameters.AddWithValue(
                        "@ServiceType", provider.ServiceType);

                    providerCommand.Parameters.AddWithValue(
                        "@Address", provider.Address);

                    providerCommand.Parameters.AddWithValue(
                        "@Region", provider.Region);

                    providerCommand.Parameters.AddWithValue(
                        "@BusinessRegistration",
                        provider.BusinessRegistration);

                    providerCommand.ExecuteNonQuery();

                    transaction.Commit();

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Search for approved, available and non-blacklisted providers
        public DataTable SearchServiceProviders(
            string serviceType, string region)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        SP.ServiceProviderID,
                        U.FullName,
                        U.ContactNumber,
                        SP.ServiceType,
                        SP.Address,
                        SP.Region
                    FROM ServiceProviders SP
                    INNER JOIN Users U
                        ON SP.UserID = U.UserID
                    WHERE SP.ServiceType LIKE @ServiceType
                    AND SP.Region LIKE @Region
                    AND SP.IsApproved = 1
                    AND SP.IsAvailable = 1
                    AND SP.IsBlacklisted = 0";

                SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@ServiceType", "%" + serviceType + "%");

                command.Parameters.AddWithValue(
                    "@Region", "%" + region + "%");

                SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                adapter.Fill(table);
            }

            return table;
        }
    }
}