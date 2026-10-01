namespace AlumniNetworking.Web.Models
{
    public class MentorshipConnection
    {
        public int Id { get; set; }

        public string StudentEmail { get; set; } = string.Empty;

        public string AlumniEmail { get; set; } = string.Empty;

        public DateTime ConnectedDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Active";
    }
}