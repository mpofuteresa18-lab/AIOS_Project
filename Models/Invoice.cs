namespace AIOS.Models
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int RequestID { get; set; }
        public decimal Amount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        public Invoice()
        {
        }
    }
}