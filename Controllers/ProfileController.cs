using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var email = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email);

            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(student);
        }


        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var email = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email);

            if (student == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(student);
        }


       
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(Student student)
        {
            var sessionEmail = HttpContext.Session.GetString("StudentEmail");

            if (string.IsNullOrEmpty(sessionEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == sessionEmail);

            if (existingStudent == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Password is not edited from the profile page.
            // Remove its Required validation for this form.
            ModelState.Remove(nameof(Student.Password));

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            // Check if another student already uses this email
            var emailExists = await _context.Students
                .AnyAsync(s => s.Email == student.Email &&
                               s.Id != existingStudent.Id);

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(Student.Email),
                    "This email is already being used by another student."
                );

                return View(student);
            }

            // Update editable profile information
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.StudentId = student.StudentId;
            existingStudent.Department = student.Department;
            existingStudent.Skills = student.Skills;
            existingStudent.Bio = student.Bio;

            // Keep the existing password unchanged
            // Keep the existing profile image unchanged for now

            await _context.SaveChangesAsync();

            // Update session email in case the email was changed
            HttpContext.Session.SetString(
                "StudentEmail",
                existingStudent.Email!
            );

            return RedirectToAction("Index");
        }


    }
}