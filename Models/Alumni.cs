using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class Alumni
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? AlumniId { get; set; }

        [Required]
        public string? Department { get; set; }

        [Required]
        public string? GraduationYear { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public string? CurrentJob { get; set; }

        public string? Company { get; set; }

        public string? Skills { get; set; }

        public string? Bio { get; set; }

        public string? ProfileImage { get; set; }
    }
}