using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class Mentorship
    {
        public int Id { get; set; }

        [Required]
        public string StudentEmail { get; set; } = string.Empty;

        [Required]
        public string AlumniEmail { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}