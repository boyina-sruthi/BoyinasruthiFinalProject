using Microsoft.AspNetCore.Http;

namespace RentAPlace.Mvc.Dtos.Properties
{
    public class CreatePropertyWithImagesDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal PricePerNight { get; set; }
        public string Location { get; set; }
        public string PropertyType { get; set; }
        public List<IFormFile> Images { get; set; }
    }
}
