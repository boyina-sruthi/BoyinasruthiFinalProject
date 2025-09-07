using RentAPlace.Mvc.Dtos.Properties;

namespace RentAPlace.Mvc.Dtos.Reservations
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public List<PropertyImageDto> PropertyImages { get; set; } = new();
    }
}
