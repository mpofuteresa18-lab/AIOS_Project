using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class AdminRepository
    {
        private DatabaseConnection db =
            new DatabaseConnection();

        // Display all customer feedback
        public DataTable GetFeedbackForAdmin()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        F.FeedbackID,
                        F.RequestID,
                        F.ServiceProviderID,
                        U.FullName AS ProviderName,
                        SP.ServiceType,
                        F.Rating,
                        F.Comments,
                        F.IsNegative,
                        F.IsRedFlag,
                        SP.IsBlacklisted,
                        F.FeedbackDate
                    FROM Feedback F
                    INNER JOIN ServiceProviders SP
                        ON F.ServiceProviderID = SP.ServiceProviderID
                    INNER JOIN Users U
                        ON SP.UserID = U.UserID
                    ORDER BY F.FeedbackDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        // Display providers waiting for approval
        public DataTable GetPendingProviders()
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
                        SP.Region,
                        SP.BusinessRegistration
                    FROM ServiceProviders SP
                    INNER JOIN Users U
                        ON SP.UserID = U.UserID
                    WHERE SP.IsApproved = 0
                    AND SP.IsBlacklisted = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        // Approve a service provider
        public bool ApproveProvider(int providerID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    UPDATE ServiceProviders
                    SET IsApproved = 1
                    WHERE ServiceProviderID = @ProviderID
                    AND IsBlacklisted = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProviderID", providerID);

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Blacklist a service provider
        public bool BlacklistProvider(int providerID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    UPDATE ServiceProviders
                    SET IsBlacklisted = 1,
                        IsAvailable = 0
                    WHERE ServiceProviderID = @ProviderID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ProviderID", providerID);

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // Display transaction history
        public DataTable GetTransactionHistory()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        T.TransactionID,
                        T.InvoiceID,
                        T.CustomerID,
                        U.FullName AS CustomerName,
                        T.AmountPaid,
                        T.PaymentMethod,
                        T.Status,
                        T.TransactionDate
                    FROM Transactions T
                    INNER JOIN Customers C
                        ON T.CustomerID = C.CustomerID
                    INNER JOIN Users U
                        ON C.UserID = U.UserID
                    ORDER BY T.TransactionDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }
    }
}