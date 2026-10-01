using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================
        // PUBLIC - Anyone can view available jobs
        // GET: /Job
        // ============================================
        public async Task<IActionResult> Index()
        {
            var jobs = await _context.Jobs
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            return View(jobs);
        }


        // ============================================
        // LOGIN REQUIRED
        // GET: /Job/Details/5
        // ============================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }


        // ============================================
        // ALUMNI ONLY
        // GET: /Job/PostJob
        // ============================================
        [HttpGet]
        public IActionResult PostJob()
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (userType != "Alumni")
            {
                return Forbid();
            }

            return View();
        }


        // ============================================
        // ALUMNI ONLY
        // POST: /Job/PostJob
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostJob(Job job)
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (userType != "Alumni")
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(job);
            }

            job.PostedDate = DateTime.Now;

            job.PostedBy = HttpContext.Session.GetString("UserEmail")
                           ?? "";

            if (string.IsNullOrEmpty(job.PostedBy))
            {
                return RedirectToAction("Login", "Account");
            }

            _context.Jobs.Add(job);

            await _context.SaveChangesAsync();

            TempData["Message"] = "Job posted successfully.";

            return RedirectToAction(nameof(MyJobs));
        }


        // ============================================
        // ALUMNI ONLY
        // GET: /Job/MyJobs
        // ============================================
        [HttpGet]
        public async Task<IActionResult> MyJobs()
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (userType != "Alumni")
            {
                return Forbid();
            }

            var alumniEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var jobs = await _context.Jobs
                .Where(j => j.PostedBy == alumniEmail)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            return View(jobs);
        }


        // ============================================
        // STUDENT ONLY
        // GET: /Job/Apply/5
        // ============================================
        [HttpGet]
        public async Task<IActionResult> Apply(int id)
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (userType != "Student")
            {
                return Forbid();
            }

            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }


        // ============================================
        // STUDENT ONLY
        // POST: /Job/Apply
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, string coverLetter)
        {
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (userType != "Student")
            {
                return Forbid();
            }

            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == jobId);

            if (job == null)
            {
                return NotFound();
            }

            // Check if student already applied
            var alreadyApplied = await _context.JobApplications
                .AnyAsync(a =>
                    a.JobId == jobId &&
                    a.StudentEmail == studentEmail);

            if (alreadyApplied)
            {
                TempData["Message"] =
                    "You have already applied for this job.";

                return RedirectToAction(nameof(Details),
                    new { id = jobId });
            }

            // Validate cover letter
            if (string.IsNullOrWhiteSpace(coverLetter))
            {
                TempData["Message"] =
                    "Please write a cover letter.";

                return RedirectToAction(nameof(Apply),
                    new { id = jobId });
            }

            var application = new JobApplication
            {
                JobId = jobId,
                StudentEmail = studentEmail,
                CoverLetter = coverLetter,
                Status = "Pending",
                AppliedDate = DateTime.Now
            };

            _context.JobApplications.Add(application);

            await _context.SaveChangesAsync();

            TempData["Message"] =
                          "Your application has been submitted successfully.";

            return RedirectToAction(nameof(MyApplications));
        }


        // ============================================
        // STUDENT ONLY
        // GET: /Job/MyApplications
        // ============================================
        [HttpGet]
        public async Task<IActionResult> MyApplications()
        {
            var studentEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(studentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var applications = await _context.JobApplications
                .Where(a => a.StudentEmail == studentEmail)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            var jobs = await _context.Jobs
                .ToListAsync();

            ViewBag.Jobs = jobs;

            return View(applications);
        }



        public async Task<IActionResult> ReceivedApplications()
        {
            var alumniEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var applications = await _context.JobApplications
                .Join(
                    _context.Jobs,
                    application => application.JobId,
                    job => job.Id,
                    (application, job) => new
                    {
                        Application = application,
                        Job = job
                    })
                .Where(x => x.Job.PostedBy == alumniEmail)
                .ToListAsync();

            return View(applications);
        }



        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(int id, string status)
        {
            var alumniEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(alumniEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _context.JobApplications
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
            {
                return NotFound();
            }

            var job = await _context.Jobs
                .FirstOrDefaultAsync(j => j.Id == application.JobId);

            if (job == null)
            {
                return NotFound();
            }

            // Make sure this alumni owns the job
            if (job.PostedBy != alumniEmail)
            {
                return Unauthorized();
            }

            if (status != "Accepted" && status != "Rejected")
            {
                return BadRequest();
            }

            application.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction("ReceivedApplications");
        }
    }
}