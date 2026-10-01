using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class MentorshipController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MentorshipController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show all alumni
        public async Task<IActionResult> Index()
        {
            var alumni = await _context.Alumni.ToListAsync();

            return View(alumni);
        }


        [HttpGet]
        public async Task<IActionResult> Request(int id)
        {
            var alumni = await _context.Alumni
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alumni == null)
            {
                return NotFound();
            }

            return View(alumni);
        }


        //Student Send Request For Mentorship

        [HttpPost]
        public IActionResult RequestMentorship(string alumniEmail, string message)
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var existingRequest = _context.MentorshipRequests
                .FirstOrDefault(r =>
                    r.StudentEmail == studentEmail &&
                    r.AlumniEmail == alumniEmail &&
                    r.Status == "Pending");

            if (existingRequest != null)
            {
                TempData["Message"] = "You have already sent a mentorship request to this alumni.";
                return RedirectToAction("MyRequests");
            }

            var request = new MentorshipRequest
            {
                StudentEmail = studentEmail,
                AlumniEmail = alumniEmail,
                Message = message,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            _context.MentorshipRequests.Add(request);
            _context.SaveChanges();

            TempData["Message"] = "Mentorship request sent successfully!";

            return RedirectToAction("MyRequests");
        }


        //Student see the list of mentor that she/he sent request
        public async Task<IActionResult> MyRequests()
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _context.MentorshipRequests
                .Where(r => r.StudentEmail == studentEmail)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }


        //After Sending request if student wants to Cancel the request

        [HttpPost]
        public async Task<IActionResult> CancelRequest(int id)
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.MentorshipRequests
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.StudentEmail == studentEmail);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status == "Pending")
            {
                request.Status = "Cancelled";

                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Mentorship request cancelled successfully.";

            return RedirectToAction("MyRequests");
        }


        //When Alumni Go (Mentorship Request) She/He will see who send request for Mentorship 

        public async Task<IActionResult> ReceivedRequests()
        {
            var alumniEmail = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _context.MentorshipRequests
                .Where(r => r.AlumniEmail == alumniEmail)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }



        //Alumni Accept student Mentorship Request

        [HttpPost]
        public async Task<IActionResult> AcceptRequest(int id)
        {
            var alumniEmail = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.MentorshipRequests
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.AlumniEmail == alumniEmail);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status == "Pending")
            {
                request.Status = "Accepted";

                var existingConnection = await _context.MentorshipConnections
                    .FirstOrDefaultAsync(c =>
                        c.StudentEmail == request.StudentEmail &&
                        c.AlumniEmail == request.AlumniEmail &&
                        c.Status == "Active");

                if (existingConnection == null)
                {
                    var connection = new MentorshipConnection
                    {
                        StudentEmail = request.StudentEmail,
                        AlumniEmail = request.AlumniEmail,
                        ConnectedDate = DateTime.Now,
                        Status = "Active"
                    };

                    _context.MentorshipConnections.Add(connection);
                }

                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Mentorship request accepted.";

            return RedirectToAction("ReceivedRequests");
        }



        //Alumni Rejects student mentorship request 

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id)         
        {
            var alumniEmail = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.MentorshipRequests
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.AlumniEmail == alumniEmail);

            if (request == null)
            {
                return NotFound();
            }

            if (request.Status == "Pending")
            {
                request.Status = "Rejected";

                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Mentorship request rejected.";

            return RedirectToAction("ReceivedRequests");
        }

        public async Task<IActionResult> MyMentors()
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var connections = await _context.MentorshipConnections
                .Where(c =>
                    c.StudentEmail == studentEmail &&
                    c.Status == "Active")
                .OrderByDescending(c => c.ConnectedDate)
                .ToListAsync();

            return View(connections);
        }


        [HttpPost]
        public async Task<IActionResult> SendRequest(string mentorEmail)
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if request already exists
            var existingRequest = await _context.Mentorships
                .FirstOrDefaultAsync(m =>
                    m.StudentEmail == studentEmail &&
                    m.AlumniEmail == mentorEmail);

            if (existingRequest != null)
            {
                TempData["Message"] = "You have already sent a mentorship request.";
                return RedirectToAction("MentorDetails", new { email = mentorEmail });
            }

            var request = new Mentorship
            {
                StudentEmail = studentEmail,
                AlumniEmail = mentorEmail,
                Status = "Pending"
            };

            _context.Mentorships.Add(request);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Mentorship request sent successfully.";

            return RedirectToAction("MentorDetails", new { email = mentorEmail });
        }
    }
}