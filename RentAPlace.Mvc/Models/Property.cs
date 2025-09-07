using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RentAPlace.Mvc.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal PricePerNight { get; set; }
        public string Location { get; set; }
        public string PropertyType{ get; set; }
        public int OwnerId{ get; set; }
        public User Owner{ get; set; }
        public List<PropertyImage> PropertyImages { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();        
        
    }
}