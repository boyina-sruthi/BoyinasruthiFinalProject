using Microsoft.AspNetCore.Http;

namespace RentAPlace.Mvc.Dtos.Properties
{
    public class UpdatePropertyWithImagesDto
    {
        public int Id{ get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal PricePerNight { get; set; }
        public string Location { get; set; }
        public string PropertyType { get; set; }

       
        public List<IFormFile>? NewImages { get; set; }

       
        public List<int>? RemoveImageIds { get; set; }

       
        public int? PrimaryImageId { get; set; }
    }
}
