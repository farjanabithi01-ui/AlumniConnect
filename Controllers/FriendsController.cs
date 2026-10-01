using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using AlumniNetworking.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlumniNetworking.Web.Controllers
{
    public class FriendsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FriendsController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // MY FRIENDS
        // GET: /Friends
        // =====================================================
        public async Task<IActionResult> Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var friendships = await _context.Friendships
                .Where(f =>
                    f.Status == "Accepted" &&
                    (
                        (f.RequesterEmail == email &&
                         f.RequesterType == userType)
                        ||
                        (f.ReceiverEmail == email &&
                         f.ReceiverType == userType)
                    ))
                .ToListAsync();

            var friends = new List<FriendViewModel>();

            foreach (var friendship in friendships)
            {
                string friendEmail;
                string friendType;

                if (friendship.RequesterEmail == email &&
                    friendship.RequesterType == userType)
                {
                    friendEmail = friendship.ReceiverEmail;
                    friendType = friendship.ReceiverType;
                }
                else
                {
                    friendEmail = friendship.RequesterEmail;
                    friendType = friendship.RequesterType;
                }

                var friend = await GetUserInfo(
                    friendEmail,
                    friendType,
                    friendship.Id);

                if (friend != null)
                {
                    friends.Add(friend);
                }
            }

            return View(friends);
        }


        // =====================================================
        // FRIEND REQUESTS
        // GET: /Friends/Requests
        // =====================================================
        public async Task<IActionResult> Requests()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _context.Friendships
                .Where(f =>
                    f.ReceiverEmail == email &&
                    f.ReceiverType == userType &&
                    f.Status == "Pending")
                .ToListAsync();

            var requesters = new List<FriendViewModel>();

            foreach (var request in requests)
            {
                var requester = await GetUserInfo(
                    request.RequesterEmail,
                    request.RequesterType,
                    request.Id);

                if (requester != null)
                {
                    requesters.Add(requester);
                }
            }

            return View(requesters);
        }


        // =====================================================
        // SEND FRIEND REQUEST
        // POST: /Friends/SendRequest
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendRequest(
            string receiverEmail,
            string receiverType)
        {
            var requesterEmail =
                HttpContext.Session.GetString("UserEmail");

            var requesterType =
                HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(requesterEmail) ||
                string.IsNullOrEmpty(requesterType))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(receiverEmail) ||
                string.IsNullOrEmpty(receiverType))
            {
                return RedirectToAction("Index");
            }

            // Cannot send request to yourself
            if (requesterEmail == receiverEmail &&
                requesterType == receiverType)
            {
                return RedirectToAction("Index");
            }

            // Check whether a request/friendship already exists
            var existingRequest = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    (
                        f.RequesterEmail == requesterEmail &&
                        f.RequesterType == requesterType &&
                        f.ReceiverEmail == receiverEmail &&
                        f.ReceiverType == receiverType
                    )
                    ||
                    (
                        f.RequesterEmail == receiverEmail &&
                        f.RequesterType == receiverType &&
                        f.ReceiverEmail == requesterEmail &&
                        f.ReceiverType == requesterType
                    ));

            if (existingRequest != null)
            {
                return RedirectToAction("Index");
            }

            var friendship = new Friendship
            {
                RequesterEmail = requesterEmail,
                RequesterType = requesterType,
                ReceiverEmail = receiverEmail,
                ReceiverType = receiverType,
                Status = "Pending",
                RequestDate = DateTime.Now
            };

            _context.Friendships.Add(friendship);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // =====================================================
        // CANCEL FRIEND REQUEST
        // POST: /Friends/CancelRequest
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRequest(int id)
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    f.Id == id &&
                    f.RequesterEmail == email &&
                    f.Status == "Pending");

            if (request != null)
            {
                _context.Friendships.Remove(request);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("FindPeople");
        }


        // =====================================================
        // ACCEPT REQUEST
        // POST: /Friends/Accept
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    f.Id == id &&
                    f.ReceiverEmail == email &&
                    f.ReceiverType == userType &&
                    f.Status == "Pending");

            if (request != null)
            {
                request.Status = "Accepted";

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Requests");
        }


        // =====================================================
        // REJECT REQUEST
        // POST: /Friends/Reject
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var request = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    f.Id == id &&
                    f.ReceiverEmail == email &&
                    f.ReceiverType == userType &&
                    f.Status == "Pending");

            if (request != null)
            {
                request.Status = "Rejected";

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Requests");
        }


        // =====================================================
        // REMOVE FRIEND
        // POST: /Friends/Remove
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }

            var friendship = await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    f.Id == id &&
                    f.Status == "Accepted" &&
                    (
                        (f.RequesterEmail == email &&
                         f.RequesterType == userType)
                        ||
                        (f.ReceiverEmail == email &&
                         f.ReceiverType == userType)
                    ));

            if (friendship != null)
            {
                _context.Friendships.Remove(friendship);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }




        // =====================================================
        // FIND PEOPLE
        // GET: /Friends/FindPeople
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> FindPeople(  string? search, string? department, string? type)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var userType = HttpContext.Session.GetString("UserType");

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(userType))
            {
                return RedirectToAction("Login", "Account");
            }


            search = search?.Trim();                         //Find people by searching
            department = department?.Trim();
            type = type?.Trim();

            var people = new List<FriendViewModel>();

            // Get all friendship records involving current user
            var friendships = await _context.Friendships
                .Where(f =>
                    f.RequesterEmail == email ||
                    f.ReceiverEmail == email)
                .ToListAsync();


            // Get emails of people who are already friends
            var friendEmails = friendships
                .Where(f => f.Status == "Accepted")
                .Select(f =>
                    f.RequesterEmail == email
                        ? f.ReceiverEmail
                        : f.RequesterEmail
                )
                .ToHashSet();


            // =====================================================
            // GET ALL STUDENTS
            // =====================================================

            var students = await _context.Students
    .Where(s =>
        s.Email != email &&
        !friendEmails.Contains(s.Email!))
    .ToListAsync();

            if (string.Equals(type, "Alumni", StringComparison.OrdinalIgnoreCase))
            {
                students.Clear();
            }

            if (!string.IsNullOrEmpty(search))
            {
                students = students
                    .Where(s =>
                        (s.Name != null &&
                         s.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (s.Department != null &&
                         s.Department.Contains(search, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(department))
            {
                students = students
                    .Where(s =>
                        s.Department != null &&
                        s.Department.Equals(
                            department,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            foreach (var student in students)
            {
                var friend = new FriendViewModel
                {
                    Name = student.Name ?? "",
                    Email = student.Email ?? "",
                    UserType = "Student",
                    Department = student.Department,
                    StudentId = student.StudentId,
                    Skills = student.Skills,
                    Bio = student.Bio,
                    ProfileImage = student.ProfileImage,
                    FriendshipStatus = "None"
                };


                // Check if there is a pending request
                var relationship = friendships.FirstOrDefault(f =>
                    (f.RequesterEmail == email &&
                     f.ReceiverEmail == friend.Email)
                    ||
                    (f.RequesterEmail == friend.Email &&
                     f.ReceiverEmail == email)
                );


                if (relationship != null)
                {
                    friend.FriendshipId = relationship.Id;

                    if (relationship.Status == "Pending")
                    {
                        if (relationship.RequesterEmail == email)
                        {
                            friend.FriendshipStatus = "RequestSent";
                        }
                        else
                        {
                            friend.FriendshipStatus = "RequestReceived";
                        }
                    }
                }

                people.Add(friend);
            }


            // =====================================================
            // GET ALL ALUMNI
            // =====================================================

            var alumniList = await _context.Alumni
    .Where(a =>
        a.Email != email &&
        !friendEmails.Contains(a.Email!))
    .ToListAsync();

            if (string.Equals(type, "Student", StringComparison.OrdinalIgnoreCase))
            {
                alumniList.Clear();
            }

            if (!string.IsNullOrEmpty(search))
            {
                alumniList = alumniList
                    .Where(a =>
                        (a.Name != null &&
                         a.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (a.Department != null &&
                         a.Department.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        (a.Company != null &&
                         a.Company.Contains(search, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(department))
            {
                alumniList = alumniList
                    .Where(a =>
                        a.Department != null &&
                        a.Department.Equals(
                            department,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            foreach (var alumni in alumniList)
            {
                var friend = new FriendViewModel
                {
                    Name = alumni.Name ?? "",
                    Email = alumni.Email ?? "",
                    UserType = "Alumni",
                    Department = alumni.Department,
                    AlumniId = alumni.AlumniId,
                    GraduationYear = alumni.GraduationYear,
                    CurrentJob = alumni.CurrentJob,
                    Company = alumni.Company,
                    Skills = alumni.Skills,
                    Bio = alumni.Bio,
                    ProfileImage = alumni.ProfileImage,
                    FriendshipStatus = "None"
                };


                // Check if there is a pending request
                var relationship = friendships.FirstOrDefault(f =>
                    (f.RequesterEmail == email &&
                     f.ReceiverEmail == friend.Email)
                    ||
                    (f.RequesterEmail == friend.Email &&
                     f.ReceiverEmail == email)
                );


                if (relationship != null)
                {
                    friend.FriendshipId = relationship.Id;

                    if (relationship.Status == "Pending")
                    {
                        if (relationship.RequesterEmail == email)
                        {
                            friend.FriendshipStatus = "RequestSent";
                        }
                        else
                        {
                            friend.FriendshipStatus = "RequestReceived";
                        }
                    }
                }

                people.Add(friend);
            }


            return View(people);
        }




        // =====================================================
        // VIEW ANOTHER USER'S PROFILE
        // GET: /Friends/ViewProfile?email=...&type=...
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> ViewProfile(
            string email,
            string type)
        {
            var currentEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(currentEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(type))
            {
                return RedirectToAction("FindPeople");
            }

            var person = await GetUserInfo(email, type, 0);

            if (person == null)
            {
                return NotFound();
            }

            return View(person);
        }


        // =====================================================
        // GET USER INFORMATION
        // =====================================================
        private async Task<FriendViewModel?> GetUserInfo(
            string email,
            string userType,
            int friendshipId)
        {
            if (userType == "Student")
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (student == null)
                    return null;

                return new FriendViewModel
                {
                    FriendshipId = friendshipId,
                    Name = student.Name ?? "",
                    Email = student.Email ?? "",
                    UserType = "Student",
                    Department = student.Department,
                    StudentId = student.StudentId,
                    Skills = student.Skills,
                    Bio = student.Bio,
                    ProfileImage = student.ProfileImage
                };
            }

            if (userType == "Alumni")
            {
                var alumni = await _context.Alumni
                    .FirstOrDefaultAsync(a => a.Email == email);

                if (alumni == null)
                    return null;

                return new FriendViewModel
                {
                    FriendshipId = friendshipId,
                    Name = alumni.Name ?? "",
                    Email = alumni.Email ?? "",
                    UserType = "Alumni",
                    Department = alumni.Department,
                    AlumniId = alumni.AlumniId,
                    GraduationYear = alumni.GraduationYear,
                    CurrentJob = alumni.CurrentJob,
                    Company = alumni.Company,
                    Skills = alumni.Skills,
                    Bio = alumni.Bio,
                    ProfileImage = alumni.ProfileImage
                };
            }

            return null;
        }
    }
}