namespace RentAPlace.Mvc.Dtos.Messages
{
    public class CreateMessageDto
    {
    
        public int ReceiverId { get; set; }
        public int? ReservationId { get; set; }
        public string Content { get; set; }
    }
}