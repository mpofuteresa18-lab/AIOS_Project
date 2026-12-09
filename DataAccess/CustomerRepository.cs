
using System;
using Microsoft.Data.SqlClient;
using AIOS.Models;

namespace AIOS.DataAccess
{
    public class CustomerRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        public bool RegisterCustomer(Customer customer, string password)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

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

                    userCommand.Parameters.AddWithValue("@FullName", customer.FullName);
                    userCommand.Parameters.AddWithValue("@Username", customer.Username);
                    userCommand.Parameters.AddWithValue("@Password", password);
                    userCommand.Parameters.AddWithValue("@ContactNumber", customer.ContactNumber);

                    int userID = Convert.ToInt32(userCommand.ExecuteScalar());

                    string customerQuery = @"
                        INSERT INTO Customers (UserID, MembershipID)
                        VALUES (@UserID, @MembershipID)";

                    SqlCommand customerCommand =
                        new SqlCommand(customerQuery, connection, transaction);

                    customerCommand.Parameters.AddWithValue("@UserID", userID);
                    customerCommand.Parameters.AddWithValue("@MembershipID", customer.MembershipID);

                    customerCommand.ExecuteNonQuery();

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
    }
}
