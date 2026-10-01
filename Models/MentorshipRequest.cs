using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class MentorshipRequest
    {
        public int Id { get; set; }

        [Required]
        public string? StudentEmail { get; set; }

        [Required]
        public string? AlumniEmail { get; set; }

        public string? Message { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}