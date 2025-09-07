using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Dtos.Properties;
using RentAPlace.Mvc.Models;
using System.Security.Claims;

namespace RentAPlace.Mvc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PropertiesApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/properties
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var props = await _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.Owner)
                .Select(p => new PropertyDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    PricePerNight = p.PricePerNight,
                    Location = p.Location,
                    PropertyType = p.PropertyType,
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner.Name,
                    PropertyImages = p.PropertyImages.Select(img => new PropertyImageDto
                    {
                        Id = img.Id,
                        FilePath = img.FilePath, // relative path
                        IsPrimary = img.IsPrimary
                    }).ToList()
                })
                .ToListAsync();

            return Ok(props);
        }

        // GET: api/properties/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var prop = await _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.Owner)
                .Where(p => p.Id == id)
                .Select(p => new PropertyDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    PricePerNight = p.PricePerNight,
                    Location = p.Location,
                    PropertyType = p.PropertyType,
                    OwnerId = p.OwnerId,
                    OwnerName = p.Owner.Name,
                    PropertyImages = p.PropertyImages.Select(img => new PropertyImageDto
                    {
                        Id = img.Id,
                        FilePath = img.FilePath, // relative path
                        IsPrimary = img.IsPrimary
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (prop == null) return NotFound();
            return Ok(prop);
        }

        // POST: api/properties
        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create([FromForm] CreatePropertyWithImagesDto dto)
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var property = new Property
            {
                Title = dto.Title,
                Description = dto.Description,
                PricePerNight = dto.PricePerNight,
                Location = dto.Location,
                PropertyType = dto.PropertyType,
                OwnerId = ownerId,
                PropertyImages = new List<PropertyImage>()
            };

            if (dto.Images != null && dto.Images.Count > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                foreach (var file in dto.Images)
                {
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    property.PropertyImages.Add(new PropertyImage
                    {
                        FilePath = $"/uploads/{fileName}",
                        IsPrimary = false
                    });
                }

                property.PropertyImages.First().IsPrimary = true;
            }

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = property.Id }, property.Id);
        }

        // PUT: api/properties/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdatePropertyWithImagesDto dto)
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);

            if (property == null) return NotFound();

            property.Title = dto.Title;
            property.Description = dto.Description;
            property.PricePerNight = dto.PricePerNight;
            property.Location = dto.Location;
            property.PropertyType = dto.PropertyType;

            // Remove selected images
            if (dto.RemoveImageIds != null)
            {
                var toRemove = property.PropertyImages
                    .Where(img => dto.RemoveImageIds.Contains(img.Id))
                    .ToList();

                foreach (var img in toRemove)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    _context.PropertyImages.Remove(img);
                }
            }

            // Add new images
            if (dto.NewImages != null)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                foreach (var file in dto.NewImages)
                {
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    property.PropertyImages.Add(new PropertyImage
                    {
                        FilePath = $"/uploads/{fileName}",
                        IsPrimary = false
                    });
                }
            }

            // Set primary image
            if (dto.PrimaryImageId.HasValue)
            {
                foreach (var img in property.PropertyImages)
                    img.IsPrimary = img.Id == dto.PrimaryImageId.Value;
            }
            else if (!property.PropertyImages.Any(img => img.IsPrimary) && property.PropertyImages.Any())
            {
                property.PropertyImages.First().IsPrimary = true;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Updated successfully" });
        }

        // DELETE: api/properties/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);

            if (property == null) return NotFound();

            foreach (var img in property.PropertyImages)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.FilePath.TrimStart('/'));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
