using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class EventRegistration
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [Required]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public string UserType { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}