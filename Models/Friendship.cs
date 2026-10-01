using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class Friendship
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required]
        public string RequesterType { get; set; } = string.Empty;

        [Required]
        public string ReceiverEmail { get; set; } = string.Empty;

        [Required]
        public string ReceiverType { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime RequestDate { get; set; } = DateTime.Now;
    }
}