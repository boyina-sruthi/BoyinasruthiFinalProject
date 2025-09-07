namespace RentAPlace.Mvc.Dtos.Reservations
{
    public class CreateReservationDto
    {
        public int PropertyId { get; set; }
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}