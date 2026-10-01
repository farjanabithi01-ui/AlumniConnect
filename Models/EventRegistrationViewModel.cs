namespace AlumniNetworking.Web.Models
{
    public class EventRegistrationViewModel
    {
        public int RegistrationId { get; set; }

        public int EventId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        public string Location { get; set; } = string.Empty;

        public string OrganizedBy { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }
    }
}