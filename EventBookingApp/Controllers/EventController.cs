using EventBookingApp.Data;
using EventBookingApp.Models;
using EventBookingApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EventBookingApp.Controllers
{
    public class EventController : Controller
    {
        private readonly AppDbContext _db;
        public EventController(AppDbContext db) => _db = db;

        public IActionResult Index()
        {
            var list = _db.Events.ToList();
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev == null) return NotFound();

            int? uid = HttpContext.Session.GetInt32("UserId");
            bool hasBooked = uid.HasValue && _db.Bookings.Any(b => b.UserId == uid.Value && b.EventId == id);

            var vm = new EventDetailsVM
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                OrganizerName = ev.OrganizerName,
                UserHasBooked = hasBooked
            };

            return View(vm);
        }

        // CRUD بسيط: Create + Edit + Delete
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Event model)
        {
            if (!ModelState.IsValid) return View(model);

            _db.Events.Add(model);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ev = _db.Events.Find(id);
            return ev == null ? NotFound() : View(ev);
        }

        [HttpPost]
        public IActionResult Edit(Event model)
        {
            if (!ModelState.IsValid) return View(model);

            _db.Events.Update(model);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var ev = _db.Events.Find(id);
            return ev == null ? NotFound() : View(ev);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var ev = _db.Events.Find(id);
            if (ev != null)
            {
                _db.Events.Remove(ev);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
