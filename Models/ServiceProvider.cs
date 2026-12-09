
namespace AIOS.Models
{
    public class ServiceProvider : User
    {
        
        public string ServiceType { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string BusinessRegistration { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }

        
        public ServiceProvider()
        {
        }
    }
}

