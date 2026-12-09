namespace AIOS.Models
{
    public class Admin : User
    {

        public string Role { get; set; } = "Administrator";


        public Admin()
        {
        }
    }
}