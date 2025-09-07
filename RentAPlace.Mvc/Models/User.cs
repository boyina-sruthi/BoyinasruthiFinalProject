using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RentAPlace.Mvc.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHah { get; set; }
        public string Role { get; set; }//"user/owner"
        public List<Property> Properties { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public List<Message> SentMessages { get; set; } = new();
        public List<Message> ReceivedMessages { get; set; } = new();
        
        
        
    }
}