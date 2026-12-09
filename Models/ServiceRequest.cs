namespace AIOS.Models
{
    public class ServiceRequest
    {
        public int RequestID { get; set; }
        public int CustomerID { get; set; }
        public int ServiceProviderID { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Pending";

        public ServiceRequest()
        {
        }
    }
}