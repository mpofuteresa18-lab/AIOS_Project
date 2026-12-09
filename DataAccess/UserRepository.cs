
using System;
using Microsoft.Data.SqlClient;
using AIOS.Models;

namespace AIOS.DataAccess
{
    public class UserRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        // Find a user using their username and password
        public User GetUser(string username, string password)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"SELECT * FROM Users
                                 WHERE Username = @Username
                                 AND Password = @Password";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    User user = new User();

                    user.UserID = Convert.ToInt32(reader["UserID"]);
                    user.FullName = reader["FullName"].ToString();
                    user.Username = reader["Username"].ToString();
                    user.ContactNumber = reader["ContactNumber"].ToString();

                    reader.Close();
                    return user;
                }

                return null;
            }
        }

        // Identify the user's role
        public string GetUserRole(int userID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT 'Admin' FROM Admins WHERE UserID = @UserID
                    UNION
                    SELECT 'Customer' FROM Customers WHERE UserID = @UserID
                    UNION
                    SELECT 'ServiceProvider' FROM ServiceProviders WHERE UserID = @UserID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", userID);

                object result = command.ExecuteScalar();

                return result?.ToString() ?? "Unknown";
            }
        }

        // Get the CustomerID
        public int GetCustomerID(int userID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT CustomerID
                    FROM Customers
                    WHERE UserID = @UserID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", userID);

                object result = command.ExecuteScalar();

                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        // Get the ServiceProviderID
        public int GetServiceProviderID(int userID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT ServiceProviderID
                    FROM ServiceProviders
                    WHERE UserID = @UserID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", userID);

                object result = command.ExecuteScalar();

                return result == null ? 0 : Convert.ToInt32(result);
            }
        }

        // Check whether a service provider is allowed to log in
        public string GetServiceProviderLoginStatus(int userID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT IsApproved, IsBlacklisted
                    FROM ServiceProviders
                    WHERE UserID = @UserID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", userID);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return "NotFound";
                    }

                    bool isApproved = Convert.ToBoolean(
                        reader["IsApproved"]);

                    bool isBlacklisted = Convert.ToBoolean(
                        reader["IsBlacklisted"]);

                    if (isBlacklisted)
                    {
                        return "Blacklisted";
                    }

                    if (!isApproved)
                    {
                        return "Pending";
                    }

                    return "Approved";
                }
            }
        }
    }
}
