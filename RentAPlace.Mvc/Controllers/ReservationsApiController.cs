using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Dtos.Reservations;
using RentAPlace.Mvc.Dtos.Properties;
using RentAPlace.Mvc.Models;
using System.Security.Claims;

namespace RentAPlace.Mvc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservationsApiController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        public IActionResult Create([FromBody] CreateReservationDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var conflict = _context.Reservations
                .Any(r => r.PropertyId == dto.PropertyId &&
                          r.EndDate >= dto.StartDate &&
                          r.StartDate <= dto.EndDate);

            if (conflict)
            {
                return BadRequest(new { message = "The property is already reserved for the selected dates." });
            }

            var reservation = new Reservation
            {
                PropertyId = dto.PropertyId,
                UserId = userId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                status = "Pending"
            };

            _context.Reservations.Add(reservation);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, new
            {
                reservation.Id,
                message = "Reservation submitted successfully. Waiting for owner confirmation."
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var res = _context.Reservations
                .Include(r => r.Property)
                .Include(r => r.User)
                .Include(r => r.Property.PropertyImages)
                .Where(r => r.Id == id)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    PropertyId = r.PropertyId,
                    PropertyTitle = r.Property.Title,
                    UserId = r.UserId,
                    UserName = r.User.Name,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.status,
                    PropertyImages = r.Property.PropertyImages.Select(img => new PropertyImageDto
                    {
                        Id = img.Id,
                        FilePath = img.FilePath,
                        IsPrimary = img.IsPrimary
                    }).ToList()
                })
                .FirstOrDefault();

            if (res == null) return NotFound(new { message = "Reservation not found." });
            return Ok(res);
        }

        [Authorize(Roles = "User")]
        [HttpGet("user/me")]
        public IActionResult GetForUser()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservations = _context.Reservations
                .Include(r => r.Property)
                .Include(r => r.User)
                .Include(r => r.Property.PropertyImages)
                .Where(r => r.UserId == userId)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    PropertyId = r.PropertyId,
                    PropertyTitle = r.Property.Title,
                    UserId = r.UserId,
                    UserName = r.User.Name,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.status,
                    PropertyImages = r.Property.PropertyImages.Select(img => new PropertyImageDto
                    {
                        Id = img.Id,
                        FilePath = img.FilePath,
                        IsPrimary = img.IsPrimary
                    }).ToList()
                })
                .ToList();

            return Ok(reservations);
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("owner/me")]
        public IActionResult GetForOwner()
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservations = _context.Reservations
                .Include(r => r.Property)
                .Include(r => r.User)
                .Include(r => r.Property.PropertyImages)
                .Where(r => r.Property.OwnerId == ownerId)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    PropertyId = r.PropertyId,
                    PropertyTitle = r.Property.Title,
                    UserId = r.UserId,
                    UserName = r.User.Name,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Status = r.status,
                    PropertyImages = r.Property.PropertyImages.Select(img => new PropertyImageDto
                    {
                        Id = img.Id,
                        FilePath = img.FilePath,
                        IsPrimary = img.IsPrimary
                    }).ToList()
                })
                .ToList();

            return Ok(reservations);
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("{id}/confirm")]
        public IActionResult Confirm(int id)
        {
            var res = _context.Reservations.Find(id);
            if (res == null) return NotFound(new { message = "Reservation not found." });

            res.status = "Confirmed";
            _context.SaveChanges();

            return Ok(new { message = "Reservation confirmed successfully.", res.Id });
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] string status)
        {
            var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservation = _context.Reservations
                .Include(r => r.Property)
                .FirstOrDefault(r => r.Id == id && r.Property.OwnerId == ownerId);

            if (reservation == null)
                return NotFound(new { message = "Reservation not found or you are not authorized to update it." });

            if (status != "Confirmed" && status != "On Hold" && status != "Cancelled")
                return BadRequest(new { message = "Invalid status. Must be Confirmed, On Hold, or Cancelled." });

            reservation.status = status;
            _context.SaveChanges();

            return Ok(new { message = $"Reservation status updated to {status}.", reservation.Id });
        }

        [Authorize(Roles = "User")]
        [HttpPost("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservation = _context.Reservations
                .FirstOrDefault(r => r.Id == id && r.UserId == userId);

            if (reservation == null)
                return NotFound(new { message = "Reservation not found or you are not authorized to cancel it." });

            reservation.status = "Cancelled";
            _context.SaveChanges();

            return Ok(new { message = "Reservation cancelled successfully.", reservation.Id });
        }
    }
}
