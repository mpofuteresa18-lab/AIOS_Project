
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class ServiceRequestRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        // Save a customer's service request
        public bool CreateServiceRequest(
            int customerID,
            int serviceProviderID,
            string serviceType,
            string region)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO ServiceRequests
                    (CustomerID, ServiceProviderID, ServiceType, Region)
                    VALUES
                    (@CustomerID, @ServiceProviderID, @ServiceType, @Region)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CustomerID", customerID);
                command.Parameters.AddWithValue("@ServiceProviderID", serviceProviderID);
                command.Parameters.AddWithValue("@ServiceType", serviceType);
                command.Parameters.AddWithValue("@Region", region);

                return command.ExecuteNonQuery() > 0;
            }
        }

        // 2. Retrieve pending requests for a specific provider
        public DataTable GetProviderRequests(int providerID)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        SR.RequestID,
                        U.FullName AS CustomerName,
                        U.ContactNumber,
                        SR.ServiceType,
                        SR.Region,
                        SR.RequestDate,
                        SR.Status
                    FROM ServiceRequests SR
                    INNER JOIN Customers C
                        ON SR.CustomerID = C.CustomerID
                    INNER JOIN Users U
                        ON C.UserID = U.UserID
                    WHERE SR.ServiceProviderID = @ProviderID
                   AND SR.Status IN ('Pending', 'Accepted', 'Completed')
                    ORDER BY SR.RequestDate DESC";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ProviderID", providerID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(table);
            }

            return table;
        }

        // 3. Accept or reject a service request
        public bool UpdateRequestStatus(
            int requestID,
            int providerID,
            string status)
        {
            if (status != "Accepted" && status != "Rejected")
            {
                return false;
            }

            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE ServiceRequests
                    SET Status = @Status
                    WHERE RequestID = @RequestID
                    AND ServiceProviderID = @ProviderID
                    AND Status = 'Pending'";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@RequestID", requestID);
                command.Parameters.AddWithValue("@ProviderID", providerID);
                command.Parameters.AddWithValue("@Status", status);

                return command.ExecuteNonQuery() > 0;
            }
        }

        // 4. Mark an accepted service request as completed
        public bool CompleteServiceRequest(
            int requestID,
            int providerID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE ServiceRequests
                    SET Status = 'Completed'
                    WHERE RequestID = @RequestID
                    AND ServiceProviderID = @ProviderID
                    AND Status = 'Accepted'";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@RequestID", requestID);
                command.Parameters.AddWithValue("@ProviderID", providerID);

                return command.ExecuteNonQuery() > 0;
            }
        }
    }
}
