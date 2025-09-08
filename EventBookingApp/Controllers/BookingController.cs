using EventBookingApp.Data;
using EventBookingApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBookingApp.Controllers
{
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        public BookingController(AppDbContext db) => _db = db;

        public IActionResult Book(int id)
        {
            int? uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null) return RedirectToAction("Login", "Account");

            bool exists = _db.Bookings.Any(b => b.UserId == uid.Value && b.EventId == id);
            if (!exists)
            {
                _db.Bookings.Add(new Booking { UserId = uid.Value, EventId = id });
                _db.SaveChanges();
            }

            return RedirectToAction("Details", "Event", new { id });
        }
        [HttpPost]
        public IActionResult Create(int EventId)
        {
            int? uid = HttpContext.Session.GetInt32("UserId");
            if (!uid.HasValue)
            {
                // لو مفيش مستخدم لوج إن
                return RedirectToAction("Login", "Account");
            }

            bool exists = _db.Bookings.Any(b => b.UserId == uid.Value && b.EventId == EventId);
            if (!exists)
            {
                var booking = new Booking
                {
                    UserId = uid.Value,
                    EventId = EventId
                };
                _db.Bookings.Add(booking);
                _db.SaveChanges();
            }

            return RedirectToAction("Details", "Event", new { id = EventId });
        }


        public IActionResult MyBookings()
        {
            int? uid = HttpContext.Session.GetInt32("UserId");
            if (uid == null) return RedirectToAction("Login", "Account");

            var items = _db.Bookings
                           .Where(b => b.UserId == uid.Value)
                           .Include(b => b.Event)
                           .ToList();

            return View(items);
        }


        [HttpPost]
        public IActionResult Cancel(int id)
        {
            var booking = _db.Bookings.Find(id);
            if (booking == null)
                return NotFound();

            _db.Bookings.Remove(booking);
            _db.SaveChanges();

            // بعد الحذف يرجع لصفحة MyBookings
            return RedirectToAction("MyBookings");
        }
    }
}
