namespace AIOS.Models
{
    public class Feedback
    {
        public int FeedbackID { get; set; }
        public int CustomerID { get; set; }
        public int ServiceProviderID { get; set; }
        public int RequestID { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; } = string.Empty;
        public DateTime FeedbackDate { get; set; }
        public bool IsNegative { get; set; }
        public bool IsRedFlag { get; set; }

        public Feedback()
        {
        }
    }
}
