using AlumniNetworking.Web.Data;
using AlumniNetworking.Web.Models;
using AlumniNetworking.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AlumniNetworking.Web.Controllers
{
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MessageController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =====================================================
        // INBOX
        // GET: /Message
        // =====================================================
        public async Task<IActionResult> Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var messages = await _context.Messages
                .Where(m => m.SenderEmail == email ||
                            m.ReceiverEmail == email)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            var conversations = new List<ConversationViewModel>();

            var conversationEmails = messages
                .Select(m => m.SenderEmail == email
                    ? m.ReceiverEmail
                    : m.SenderEmail)
                .Distinct()
                .ToList();

            foreach (var otherEmail in conversationEmails)
            {
                var lastMessage = messages
                    .Where(m =>
                        (m.SenderEmail == email &&
                         m.ReceiverEmail == otherEmail) ||
                        (m.SenderEmail == otherEmail &&
                         m.ReceiverEmail == email))
                    .OrderByDescending(m => m.SentDate)
                    .First();

                var unreadCount = messages.Count(m =>
                    m.SenderEmail == otherEmail &&
                    m.ReceiverEmail == email &&
                    !m.IsRead);

                string name = otherEmail;
                string userType = "";
                string? profileImage = null;

                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == otherEmail);

                if (student != null)
                {
                    name = student.Name ?? otherEmail;
                    userType = "Student";
                    profileImage = student.ProfileImage;
                }
                else
                {
                    var alumni = await _context.Alumni
                        .FirstOrDefaultAsync(a => a.Email == otherEmail);

                    if (alumni != null)
                    {
                        name = alumni.Name ?? otherEmail;
                        userType = "Alumni";
                        profileImage = alumni.ProfileImage;
                    }
                }

                conversations.Add(new ConversationViewModel
                {
                    Email = otherEmail,
                    Name = name,
                    UserType = userType,
                    ProfileImage = profileImage,
                    LastMessage = lastMessage.Content,
                    LastMessageDate = lastMessage.SentDate,
                    UnreadCount = unreadCount
                });
            }

            conversations = conversations
                .OrderByDescending(c => c.LastMessageDate)
                .ToList();

            return View(conversations);
        }


        // =====================================================
        // SENT MESSAGES
        // GET: /Message/Sent
        // =====================================================
        public async Task<IActionResult> Sent()
        {
            var email = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            var messages = await _context.Messages
                .Where(m => m.SenderEmail == email)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            return View(messages);
        }


        // =====================================================
        // SEND MESSAGE - GET
        // GET: /Message/Send?receiverEmail=...
        // =====================================================
        [HttpGet]
        public IActionResult Send(string receiverEmail)
        {
            var senderEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(senderEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(receiverEmail))
            {
                return RedirectToAction("Index");
            }

            var message = new Message
            {
                ReceiverEmail = receiverEmail
            };

            return View(message);
        }


        // =====================================================
        // SEND MESSAGE - POST
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(Message message)
        {
            var senderEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(senderEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(message.ReceiverEmail))
            {
                ModelState.AddModelError(
                    "ReceiverEmail",
                    "Receiver email is required."
                );
            }

            if (string.IsNullOrWhiteSpace(message.Content))
            {
                ModelState.AddModelError(
                    "Content",
                    "Please write a message."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(message);
            }

            message.SenderEmail = senderEmail;
            message.SentDate = DateTime.Now;
            message.IsRead = false;

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            return RedirectToAction("Conversation", "Message", new
            {
                email = message.ReceiverEmail
            });
        }



        // =====================================================
        // REPLY - GET
        // =====================================================
        [HttpGet]
        public IActionResult Reply(string receiverEmail)
        {
            var senderEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(senderEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(receiverEmail))
            {
                return RedirectToAction("Index");
            }

            var message = new Message
            {
                ReceiverEmail = receiverEmail
            };

            return View("Reply", message);
        }


        // =====================================================
        // REPLY - POST
        // =====================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(Message message)
        {
            var senderEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(senderEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(message.ReceiverEmail))
            {
                ModelState.AddModelError(
                    "ReceiverEmail",
                    "Receiver email is required."
                );
            }

            if (string.IsNullOrWhiteSpace(message.Content))
            {
                ModelState.AddModelError(
                    "Content",
                    "Please write a reply."
                );
            }

            if (!ModelState.IsValid)
            {
                return View("Reply", message);
            }

            message.SenderEmail = senderEmail;
            message.SentDate = DateTime.Now;
            message.IsRead = false;

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            return RedirectToAction("Conversation", new
            {
                email = message.ReceiverEmail
            });
        }


        // =====================================================
        // CONVERSATION
        // GET: /Message/Conversation?email=...
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Conversation(string email)
        {
            var currentUserEmail = HttpContext.Session.GetString("UserEmail");

            if (string.IsNullOrEmpty(currentUserEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Index");
            }

            var messages = await _context.Messages
                .Where(m =>
                    (m.SenderEmail == currentUserEmail &&
                     m.ReceiverEmail == email) ||
                    (m.SenderEmail == email &&
                     m.ReceiverEmail == currentUserEmail))
                .OrderBy(m => m.SentDate)
                .ToListAsync();

            // Mark received messages as read
            var unreadMessages = messages
                .Where(m =>
                    m.ReceiverEmail == currentUserEmail &&
                    !m.IsRead)
                .ToList();

            foreach (var message in unreadMessages)
            {
                message.IsRead = true;
            }

            if (unreadMessages.Count > 0)
            {
                await _context.SaveChangesAsync();
            }

            string name = email;
            string userType = "";
            string? profileImage = null;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == email);

            if (student != null)
            {
                name = student.Name ?? email;
                userType = "Student";
                profileImage = student.ProfileImage;
            }
            else
            {
                var alumni = await _context.Alumni
                    .FirstOrDefaultAsync(a => a.Email == email);

                if (alumni != null)
                {
                    name = alumni.Name ?? email;
                    userType = "Alumni";
                    profileImage = alumni.ProfileImage;
                }
            }

            var model = new ChatViewModel
            {
                CurrentUserEmail = currentUserEmail,
                OtherUserEmail = email,
                OtherUserName = name,
                OtherUserType = userType,
                OtherUserProfileImage = profileImage,
                Messages = messages
            };

            return View(model);
        }
    }
}