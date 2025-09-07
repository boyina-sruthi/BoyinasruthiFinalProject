using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Dtos.Messages;
using RentAPlace.Mvc.Models;
using System.Security.Claims;

namespace RentAPlace.Mvc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MessagesApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("inbox")]
        public IActionResult Inbox()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var msgs = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Reservation)
                .Where(m => m.ReceiverId == userId)
                .OrderByDescending(m => m.SentAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    ReservationId = m.ReservationId,
                    Content = m.Content,
                    SentAt = m.SentAt
                })
                .ToList();

            return Ok(msgs);
        }

        [HttpGet("sent")]
        public IActionResult Sent()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var msgs = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Reservation)
                .Where(m => m.SenderId == userId)
                .OrderByDescending(m => m.SentAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    ReservationId = m.ReservationId,
                    Content = m.Content,
                    SentAt = m.SentAt
                })
                .ToList();

            return Ok(msgs);
        }

        [HttpPost]
        public IActionResult Send([FromBody] CreateMessageDto dto)
        {
            var senderId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var msg = new Message
            {
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                ReservationId = dto.ReservationId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(msg);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = msg.Id }, new { msg.Id });
        }

        // ✅ Reply to an existing message
        [HttpPost("{id}/reply")]
        public IActionResult Reply(int id, [FromBody] CreateMessageDto dto)
        {
            var senderId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var original = _context.Messages.FirstOrDefault(m => m.Id == id);
            if (original == null) return NotFound("Original message not found");

            var reply = new Message
            {
                SenderId = senderId,
                ReceiverId = original.SenderId, // reply goes back to original sender
                ReservationId = original.ReservationId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(reply);
            _context.SaveChanges();

            return Ok(new { message = "Reply sent", reply.Id });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var msg = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Include(m => m.Reservation)
                .Where(m => m.Id == id && (m.SenderId == userId || m.ReceiverId == userId))
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    SenderName = m.Sender.Name,
                    ReceiverId = m.ReceiverId,
                    ReceiverName = m.Receiver.Name,
                    ReservationId = m.ReservationId,
                    Content = m.Content,
                    SentAt = m.SentAt
                })
                .FirstOrDefault();

            if (msg == null) return NotFound("Message not found or access denied");

            return Ok(msg);
        }
        
    }
}
