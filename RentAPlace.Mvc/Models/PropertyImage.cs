using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RentAPlace.Mvc.Models
{
    public class PropertyImage
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string FilePath { get; set; }
        public bool IsPrimary{ get; set; }
        
    }
}