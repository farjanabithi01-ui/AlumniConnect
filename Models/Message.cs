using System;
using System.ComponentModel.DataAnnotations;

namespace AlumniNetworking.Web.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required]
        public string SenderEmail { get; set; } = string.Empty;

        [Required]
        public string ReceiverEmail { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime SentDate { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
    }
}