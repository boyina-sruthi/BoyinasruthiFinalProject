using Microsoft.AspNetCore.Mvc;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Models;
using Microsoft.EntityFrameworkCore;

public class ReservationsController : Controller
{
    private readonly AppDbContext _context;

    public ReservationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Create(int propertyId, DateTime startDate, DateTime endDate)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var role = HttpContext.Session.GetString("Role");

        if (userId == null) return RedirectToAction("Login", "Users");

        if (role != "User")
        {
            TempData["ErrorMessage"] = "This action is only available to Users. Please log in as a valid User.";
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        var reservation = new Reservation
        {
            PropertyId = propertyId,
            UserId = userId.Value,
            StartDate = startDate,
            EndDate = endDate,
            status = "Pending"
        };

        _context.Reservations.Add(reservation);
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Reservation submitted successfully. Waiting for owner confirmation.";
        return RedirectToAction("MyReservations");
    }

    public IActionResult MyReservations()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var role = HttpContext.Session.GetString("Role");

        if (userId == null) return RedirectToAction("Login", "Users");

        if (role != "User")
        {
            TempData["ErrorMessage"] = "This page is only accessible by Users. Please log in as a valid User.";
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        var list = _context.Reservations
            .Include(r => r.Property)
            .Where(r => r.UserId == userId)
            .ToList();

        ViewBag.Message = TempData["SuccessMessage"] ?? TempData["ErrorMessage"];
        return View(list);
    }

    public IActionResult OwnerReservations()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var role = HttpContext.Session.GetString("Role");

        if (userId == null) return RedirectToAction("Login", "Users");

        if (role != "Owner")
        {
            TempData["ErrorMessage"] = "This page is only accessible by Owners. Please log in as a valid Owner.";
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        var list = _context.Reservations
            .Include(r => r.Property)
            .Include(r => r.User)
            .Where(r => r.Property.OwnerId == userId)
            .ToList();

        ViewBag.Message = TempData["SuccessMessage"] ?? TempData["ErrorMessage"];
        return View(list);
    }

    [HttpPost]
    public IActionResult Confirm(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "Owner")
        {
            TempData["ErrorMessage"] = "Only Owners can confirm reservations.";
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        var res = _context.Reservations.Find(id);
        if (res != null)
        {
            res.status = "Confirmed";
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Reservation confirmed successfully.";
        }
        return RedirectToAction("OwnerReservations");
    }
    

    [HttpPost]
    public IActionResult Cancel(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var role = HttpContext.Session.GetString("Role");

        if (userId == null) return RedirectToAction("Login", "Users");

        if (role != "User")
        {
            TempData["ErrorMessage"] = "Only Users can cancel reservations.";
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        var reservation = _context.Reservations
            .FirstOrDefault(r => r.Id == id && r.UserId == userId);

        if (reservation == null)
        {
            TempData["ErrorMessage"] = "Reservation not found or you are not authorized to cancel it.";
        }
        else
        {
            reservation.status = "Cancelled";
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Reservation cancelled successfully.";
        }

        return RedirectToAction("MyReservations");
    }

}
