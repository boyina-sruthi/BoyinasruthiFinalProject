using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Models;

public class MessagesController : Controller
{
    private readonly AppDbContext _context;

    public MessagesController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Inbox()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Users");

        var msgs = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Include(m => m.Reservation)
            .Where(m => m.ReceiverId == userId)
            .OrderByDescending(m => m.SentAt)
            .ToList();

        return View(msgs);
    }

    public IActionResult Sent()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Users");

        var msgs = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Include(m => m.Reservation)
            .Where(m => m.SenderId == userId)
            .OrderByDescending(m => m.SentAt)
            .ToList();

        return View(msgs);
    }

    public IActionResult Send(int toUserId, int? reservationId = null)
    {
        return View(new Message { ReceiverId = toUserId, ReservationId = reservationId });
    }

    [HttpPost]
    public IActionResult Send(Message msg)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Users");

        msg.SenderId = userId.Value;
        msg.SentAt = DateTime.UtcNow;

        _context.Messages.Add(msg);
        _context.SaveChanges();

        return RedirectToAction("Inbox");
    }

    // ✅ Reply to an existing message
    public IActionResult Reply(int id)
    {
        var original = _context.Messages
            .Include(m => m.Sender)
            .FirstOrDefault(m => m.Id == id);

        if (original == null) return NotFound();

        var reply = new Message
        {
            ReceiverId = original.SenderId,
            ReservationId = original.ReservationId
        };

        return View(reply);
    }

    [HttpPost]
    public IActionResult Reply(Message msg)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Users");

        msg.SenderId = userId.Value;
        msg.SentAt = DateTime.UtcNow;

        _context.Messages.Add(msg);
        _context.SaveChanges();

        return RedirectToAction("Inbox");
    }
    public IActionResult Index(string tab = "inbox")
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Login", "Users");

        var inbox = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Include(m => m.Reservation)
            .Where(m => m.ReceiverId == userId)
            .OrderByDescending(m => m.SentAt)
            .AsEnumerable()
            .ToList();

        var sent = _context.Messages
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .Include(m => m.Reservation)
            .Where(m => m.SenderId == userId)
            .OrderByDescending(m => m.SentAt)
            .AsEnumerable()
            .ToList();

        ViewBag.ActiveTab = tab;

        var model = new Tuple<List<Message>, List<Message>>(inbox, sent);
        return View(model);
    }

}
