namespace RentAPlace.Mvc.Dtos.Properties
{
    public class PropertyDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal PricePerNight { get; set; }
        public string Location { get; set; }
        public string PropertyType { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; }
        public List<PropertyImageDto> PropertyImages { get; set; }
    }
}