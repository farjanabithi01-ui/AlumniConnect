using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class AlumniProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlumniProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var email = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var alumni = await _context.Alumni
                .FirstOrDefaultAsync(a => a.Email == email);

            if (alumni == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(alumni);
        }


        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var email = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var alumni = await _context.Alumni
                .FirstOrDefaultAsync(a => a.Email == email);

            if (alumni == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(alumni);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Alumni alumni)
        {
            var sessionEmail = HttpContext.Session.GetString("AlumniEmail");

            if (string.IsNullOrEmpty(sessionEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var existingAlumni = await _context.Alumni
                .FirstOrDefaultAsync(a => a.Email == sessionEmail);

            if (existingAlumni == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Password is not edited from the profile page
            ModelState.Remove(nameof(Alumni.Password));

            if (!ModelState.IsValid)
            {
                return View(alumni);
            }

            // Update profile information
            existingAlumni.Name = alumni.Name;
            existingAlumni.Email = alumni.Email;
            existingAlumni.AlumniId = alumni.AlumniId;
            existingAlumni.Department = alumni.Department;
            existingAlumni.GraduationYear = alumni.GraduationYear;
            existingAlumni.CurrentJob = alumni.CurrentJob;
            existingAlumni.Company = alumni.Company;
            existingAlumni.Skills = alumni.Skills;
            existingAlumni.Bio = alumni.Bio;
            existingAlumni.ProfileImage = alumni.ProfileImage;

            await _context.SaveChangesAsync();

            // Update session email if the user changed their email
            HttpContext.Session.SetString(
                "AlumniEmail",
                existingAlumni.Email!
            );

            return RedirectToAction("Index");
        }
    }
}