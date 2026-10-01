using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.AccountType == "Student")
            {
                var student = new Student
                {
                    Name = model.Name,
                    Email = model.Email,
                    StudentId = model.IdNumber,
                    Department = model.Department,
                    Password = model.Password
                };

                _context.Students.Add(student);
            }
            else if (model.AccountType == "Alumni")
            {
                var alumni = new Alumni
                {
                    Name = model.Name,
                    Email = model.Email,
                    AlumniId = model.IdNumber,
                    Department = model.Department,
                    Password = model.Password,
                    GraduationYear = "Not specified"
                };

                _context.Alumni.Add(alumni);
            }
            else
            {
                ModelState.AddModelError(
                    "AccountType",
                    "Please select Student or Alumni."
                );

                return View(model);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(
                    "",
                    "Email and password are required."
                );

                return View();
            }

            // Check Student
            var student = await _context.Students
                .FirstOrDefaultAsync(s =>
                    s.Email == email &&
                    s.Password == password);

            if (student != null)
            {
                HttpContext.Session.SetString("UserType", "Student");
                HttpContext.Session.SetString("UserName", student.Name);
                HttpContext.Session.SetString("UserEmail", student.Email);
                HttpContext.Session.SetString("StudentEmail", student.Email);


                return RedirectToAction("Index", "Profile");

                
            }

            // Check Alumni
            var alumni = await _context.Alumni
                .FirstOrDefaultAsync(a =>
                    a.Email == email &&
                    a.Password == password);

            if (alumni != null)
            {
                HttpContext.Session.SetString("UserType", "Alumni");
                HttpContext.Session.SetString("UserName", alumni.Name);
                HttpContext.Session.SetString("UserEmail", alumni.Email);
                HttpContext.Session.SetString("AlumniEmail", alumni.Email);

                return RedirectToAction("Index", "AlumniProfile");

                
            }


            // Check Admin
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a =>
                    a.Email == email &&
                    a.Password == password);

            if (admin != null)
            {
                HttpContext.Session.SetString("UserType", "Admin");
                HttpContext.Session.SetString("UserName", admin.Name);
                HttpContext.Session.SetString("UserEmail", admin.Email);
                HttpContext.Session.SetString("UserRole", "Admin");

                return RedirectToAction("Index", "Event");
            }

            ModelState.AddModelError(
                "",
                "Invalid email or password."
            );

            return View();
        }

        // GET: /Account/Logout
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}