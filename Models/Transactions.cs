namespace AIOS.Models
{
    public class Transaction
    {
        public int TransactionID { get; set; }
        public int InvoiceID { get; set; }
        public int CustomerID { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime TransactionDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        public Transaction()
        {
        }
    }
}
