using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public int JobId { get; set; }

        public string StudentEmail { get; set; } = string.Empty;

        public string CoverLetter { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; } = DateTime.Now;
    }
}