using AlumniNetworking.Web.Models;

namespace AlumniNetworking.Web.ViewModels
{
    public class ChatViewModel
    {
        public string CurrentUserEmail { get; set; } = string.Empty;

        public string OtherUserEmail { get; set; } = string.Empty;

        public string OtherUserName { get; set; } = string.Empty;

        public string OtherUserType { get; set; } = string.Empty;

        public string? OtherUserProfileImage { get; set; }

        public List<Message> Messages { get; set; } = new();
    }
}