using AlumniNetworking.Web.Models;

namespace AlumniNetworking.Web.ViewModels
{
    public class FriendViewModel
    {
        public int FriendshipId { get; set; }


        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UserType { get; set; } = string.Empty;

        public string? Department { get; set; }

        public string? StudentId { get; set; }

        public string? AlumniId { get; set; }

        public string? GraduationYear { get; set; }

        public string? CurrentJob { get; set; }

        public string? Company { get; set; }

        public string? Skills { get; set; }

        public string? Bio { get; set; }

        public string? ProfileImage { get; set; }

        public string FriendshipStatus { get; set; } = "None";
    }
}