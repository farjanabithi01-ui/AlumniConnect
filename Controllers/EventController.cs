using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Everyone can view events
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return View(events);
        }

        // Everyone can view event details
        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }

        // Only Administrator can access Create
        [HttpGet]
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            return View();
        }

        // Only Administrator can create an event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventItem)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                _context.Events.Add(eventItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(eventItem);
        }



        // Only Administrator can edit an event
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            return View(eventItem);
        }


        // Only Administrator can save edited event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventItem)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            if (id != eventItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Events.Update(eventItem);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(eventItem);
        }


        // Only Administrator can delete an event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Unauthorized();
            }

            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
            {
                return NotFound();
            }

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId)
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            // Only Student and Alumni can register
            if (userType != "Student" && userType != "Alumni")
            {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if event exists
            var eventItem = await _context.Events.FindAsync(eventId);

            if (eventItem == null)
            {
                return NotFound();
            }

            // Prevent duplicate registration
            var alreadyRegistered = await _context.EventRegistrations
                .AnyAsync(r =>
                    r.EventId == eventId &&
                    r.UserEmail == userEmail);

            if (alreadyRegistered)
            {
                TempData["Message"] = "You are already registered for this event.";
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            var registration = new EventRegistration
            {
                EventId = eventId,
                UserEmail = userEmail,
                UserType = userType,
                RegistrationDate = DateTime.Now
            };

            _context.EventRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            TempData["Message"] = "You have successfully registered for this event.";

            return RedirectToAction(nameof(Details), new { id = eventId });
        }


        public async Task<IActionResult> MyRegistrations()
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            // Only Student and Alumni can access this page
            if (userType != "Student" && userType != "Alumni")
            {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var registrations = await _context.EventRegistrations
                .Where(r => r.UserEmail == userEmail)
                .Join(
                    _context.Events,
                    registration => registration.EventId,
                    eventItem => eventItem.Id,
                    (registration, eventItem) => new EventRegistrationViewModel
                    {
                        RegistrationId = registration.Id,
                        EventId = eventItem.Id,
                        Title = eventItem.Title,
                        Description = eventItem.Description,
                        EventDate = eventItem.EventDate,
                        Location = eventItem.Location,
                        OrganizedBy = eventItem.OrganizedBy,
                        RegistrationDate = registration.RegistrationDate
                    })
                .OrderBy(r => r.EventDate)
                .ToListAsync();

            return View(registrations);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRegistration(int registrationId)
        {
            var userType = HttpContext.Session.GetString("UserType");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            // Only Student and Alumni can cancel registrations
            if (userType != "Student" && userType != "Alumni")
            {
                return Unauthorized();
            }

            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            // Find the registration belonging to the logged-in user
            var registration = await _context.EventRegistrations
                .FirstOrDefaultAsync(r =>
                    r.Id == registrationId &&
                    r.UserEmail == userEmail);

            if (registration == null)
            {
                return NotFound();
            }

            _context.EventRegistrations.Remove(registration);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Your event registration has been cancelled.";

            return RedirectToAction(nameof(MyRegistrations));
        }
    }
}