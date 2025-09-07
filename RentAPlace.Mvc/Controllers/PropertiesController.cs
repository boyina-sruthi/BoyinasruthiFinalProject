using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Dtos.Properties;
using RentAPlace.Mvc.Models;

namespace RentAPlace.Mvc.Controllers
{
    public class PropertiesController : Controller
    {
        private readonly AppDbContext _context;

        public PropertiesController(AppDbContext context)
        {
            _context = context;
        }

        // List properties
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");
            if (userId == null) return RedirectToAction("Login", "Users");

            var properties = _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.Owner)
                .AsQueryable();

            if (role == "Owner")
                properties = properties.Where(p => p.OwnerId == userId);

            var dtoList = properties.Select(MapToDto).ToList();
            return View(dtoList);
        }

        // Details view
        public IActionResult Details(int id)
        {
            var prop = _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.Owner)
                .FirstOrDefault(p => p.Id == id);

            if (prop == null) return NotFound();
            return View(MapToDto(prop));
        }

        // Search properties
        [HttpGet]
        public IActionResult Search(string? title, string? location, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.Owner)
                .AsQueryable();

            if (!string.IsNullOrEmpty(title)) query = query.Where(p => p.Title.Contains(title));
            if (!string.IsNullOrEmpty(location)) query = query.Where(p => p.Location.Contains(location));
            if (minPrice.HasValue) query = query.Where(p => p.PricePerNight >= minPrice.Value);
            if (maxPrice.HasValue) query = query.Where(p => p.PricePerNight <= maxPrice.Value);

            var results = query.Select(MapToDto).ToList();
            return View("Browse", results);
        }

        // Create GET
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Role") != "Owner") return Unauthorized();
            return View();
        }

        // Create POST
        [HttpPost]
        public async Task<IActionResult> Create(CreatePropertyWithImagesDto dto)
        {
            if (HttpContext.Session.GetString("Role") != "Owner") return Unauthorized();
            var userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var property = new Property
            {
                Title = dto.Title,
                Description = dto.Description,
                PricePerNight = dto.PricePerNight,
                Location = dto.Location,
                PropertyType = dto.PropertyType,
                OwnerId = userId,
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

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await file.CopyToAsync(stream);

                    property.PropertyImages.Add(new PropertyImage
                    {
                        FilePath = $"/uploads/{fileName}", // store path in DB
                        IsPrimary = false
                    });
                }

                property.PropertyImages.First().IsPrimary = true;
            }

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Edit GET
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Owner") return Unauthorized();

            var prop = _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefault(p => p.Id == id);

            if (prop == null) return NotFound();

            // Map Property to UpdatePropertyWithImagesDto
            var dto = new UpdatePropertyWithImagesDto
            {
                Id = prop.Id,
                Title = prop.Title,
                Description = prop.Description,
                PricePerNight = prop.PricePerNight,
                Location = prop.Location,
                PropertyType = prop.PropertyType,
                PrimaryImageId = prop.PropertyImages.FirstOrDefault(img => img.IsPrimary)?.Id
            };

            ViewBag.PropertyImages = prop.PropertyImages;

            return View(dto);
        }

        // Edit POST
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePropertyWithImagesDto dto)
        {
            if (HttpContext.Session.GetString("Role") != "Owner") return Unauthorized();

            var prop = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prop == null) return NotFound();

            prop.Title = dto.Title;
            prop.Description = dto.Description;
            prop.PricePerNight = dto.PricePerNight;
            prop.Location = dto.Location;
            prop.PropertyType = dto.PropertyType;

            // Remove selected images
            if (dto.RemoveImageIds != null)
            {
                var toRemove = prop.PropertyImages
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

                    prop.PropertyImages.Add(new PropertyImage
                    {
                        FilePath = $"/uploads/{fileName}", // store path in DB
                        IsPrimary = false
                    });
                }
            }

            // Set primary image
            if (dto.PrimaryImageId.HasValue)
            {
                foreach (var img in prop.PropertyImages)
                    img.IsPrimary = img.Id == dto.PrimaryImageId.Value;
            }
            else if (!prop.PropertyImages.Any(img => img.IsPrimary) && prop.PropertyImages.Any())
            {
                prop.PropertyImages.First().IsPrimary = true;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Delete POST
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Owner") return Unauthorized();

            var prop = _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefault(p => p.Id == id);

            if (prop != null)
            {
                foreach (var img in prop.PropertyImages)
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }

                _context.Properties.Remove(prop);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Helper: Map property to DTO
        private PropertyDto MapToDto(Property p)
        {
            return new PropertyDto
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
                    FilePath = $"{Request.Scheme}://{Request.Host}{img.FilePath}", // full URL
                    IsPrimary = img.IsPrimary
                }).ToList()
            };
        }
    }
}
