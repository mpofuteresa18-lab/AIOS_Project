using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class FeedbackRepository
    {
        private DatabaseConnection db =
            new DatabaseConnection();

        public DataTable GetCompletedRequests(int customerID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        SR.RequestID,
                        SR.ServiceType,
                        U.FullName AS ProviderName
                    FROM ServiceRequests SR
                    INNER JOIN ServiceProviders SP
                        ON SR.ServiceProviderID = SP.ServiceProviderID
                    INNER JOIN Users U
                        ON SP.UserID = U.UserID
                    WHERE SR.CustomerID = @CustomerID
                    AND SR.Status = 'Completed'
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM Feedback F
                        WHERE F.RequestID = SR.RequestID
                    )
                    ORDER BY SR.RequestDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerID", customerID);

                    DataTable table = new DataTable();

                    connection.Open();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }

                    return table;
                }
            }
        }

        public bool SubmitFeedback(
            int customerID,
            int requestID,
            int rating,
            string comments)
        {
            if (rating < 1 || rating > 5)
                return false;

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    INSERT INTO Feedback
                    (
                        CustomerID,
                        ServiceProviderID,
                        RequestID,
                        Rating,
                        Comments,
                        IsNegative,
                        IsRedFlag
                    )
                    SELECT
                        SR.CustomerID,
                        SR.ServiceProviderID,
                        SR.RequestID,
                        @Rating,
                        @Comments,
                        CASE WHEN @Rating <= 2 THEN 1 ELSE 0 END,
                        CASE WHEN @Rating = 1 THEN 1 ELSE 0 END
                    FROM ServiceRequests SR
                    WHERE SR.RequestID = @RequestID
                    AND SR.CustomerID = @CustomerID
                    AND SR.Status = 'Completed'
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM Feedback F
                        WHERE F.RequestID = SR.RequestID
                    );";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerID", customerID);

                    command.Parameters.AddWithValue(
                        "@RequestID", requestID);

                    command.Parameters.AddWithValue(
                        "@Rating", rating);

                    command.Parameters.AddWithValue(
                        "@Comments",
                        string.IsNullOrWhiteSpace(comments)
                            ? (object)DBNull.Value
                            : comments.Trim());

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }
    }
}