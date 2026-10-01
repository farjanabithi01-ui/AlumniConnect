namespace AlumniNetworking.Web.ViewModels
{
    public class ConversationViewModel
    {
        public string Email { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string UserType { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }

        public string LastMessage { get; set; } = string.Empty;

        public DateTime LastMessageDate { get; set; }

        public int UnreadCount { get; set; }
    }
}