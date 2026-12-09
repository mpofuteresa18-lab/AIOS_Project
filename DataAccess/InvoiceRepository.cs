
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AIOS.DataAccess
{
    public class InvoiceRepository
    {
        private DatabaseConnection db = new DatabaseConnection();

        // Generate an invoice for a completed service
        public bool CreateInvoice(
            int requestID,
            int providerID,
            decimal amount,
            string description)
        {
            if (amount <= 0 ||
                string.IsNullOrWhiteSpace(description))
            {
                return false;
            }

            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM ServiceRequests
                        WHERE RequestID = @RequestID
                        AND ServiceProviderID = @ProviderID
                        AND Status = 'Completed'
                    )
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM Invoices
                        WHERE RequestID = @RequestID
                    )
                    BEGIN
                        INSERT INTO Invoices
                        (RequestID, Amount, Description, Status)
                        VALUES
                        (@RequestID, @Amount, @Description, 'Pending');

                        SELECT 1;
                    END
                    ELSE
                    BEGIN
                        SELECT 0;
                    END";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@RequestID", requestID);

                    command.Parameters.AddWithValue(
                        "@ProviderID", providerID);

                    command.Parameters.AddWithValue(
                        "@Amount", amount);

                    command.Parameters.AddWithValue(
                        "@Description", description.Trim());

                    int result = Convert.ToInt32(
                        command.ExecuteScalar());

                    return result == 1;
                }
            }
        }

        // Retrieve invoices belonging to a particular customer
        public DataTable GetCustomerInvoices(int customerID)
        {
            DataTable invoices = new DataTable();

            using (SqlConnection connection = db.GetConnection())
            {
                string query = @"
                    SELECT
                        I.InvoiceID,
                        I.RequestID,
                        I.Amount,
                        I.InvoiceDate,
                        I.Description,
                        I.Status
                    FROM Invoices I
                    INNER JOIN ServiceRequests SR
                        ON I.RequestID = SR.RequestID
                    WHERE SR.CustomerID = @CustomerID
                    ORDER BY I.InvoiceDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerID", customerID);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(invoices);
                    }
                }
            }

            return invoices;
        }

        // Process a simulated customer payment
        public bool PayInvoice(
            int invoiceID,
            int customerID,
            string paymentMethod)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // Confirm invoice ownership and availability
                        string checkQuery = @"
                            SELECT I.Amount
                            FROM Invoices I WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN ServiceRequests SR
                                ON I.RequestID = SR.RequestID
                            WHERE I.InvoiceID = @InvoiceID
                            AND SR.CustomerID = @CustomerID
                            AND I.Status = 'Pending'";

                        decimal amount;

                        using (SqlCommand checkCommand =
                            new SqlCommand(
                                checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue(
                                "@InvoiceID", invoiceID);

                            checkCommand.Parameters.AddWithValue(
                                "@CustomerID", customerID);

                            object result = checkCommand.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Rollback();
                                return false;
                            }

                            amount = Convert.ToDecimal(result);
                        }

                        // Record the payment
                        string insertQuery = @"
                            INSERT INTO Transactions
                            (
                                InvoiceID,
                                CustomerID,
                                AmountPaid,
                                PaymentMethod,
                                Status
                            )
                            VALUES
                            (
                                @InvoiceID,
                                @CustomerID,
                                @AmountPaid,
                                @PaymentMethod,
                                'Paid'
                            )";

                        using (SqlCommand insertCommand =
                            new SqlCommand(
                                insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue(
                                "@InvoiceID", invoiceID);

                            insertCommand.Parameters.AddWithValue(
                                "@CustomerID", customerID);

                            insertCommand.Parameters.AddWithValue(
                                "@AmountPaid", amount);

                            insertCommand.Parameters.AddWithValue(
                                "@PaymentMethod", paymentMethod);

                            insertCommand.ExecuteNonQuery();
                        }

                        // Update the invoice status
                        string updateQuery = @"
                            UPDATE Invoices
                            SET Status = 'Paid'
                            WHERE InvoiceID = @InvoiceID
                            AND Status = 'Pending'";

                        using (SqlCommand updateCommand =
                            new SqlCommand(
                                updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue(
                                "@InvoiceID", invoiceID);

                            int rowsAffected =
                                updateCommand.ExecuteNonQuery();

                            if (rowsAffected != 1)
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
