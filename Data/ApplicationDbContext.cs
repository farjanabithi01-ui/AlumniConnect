using AlumniNetworking.Web.Models;
using Microsoft.EntityFrameworkCore;
using AlumniNetworking.Web.Models;

namespace AlumniNetworking.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Alumni> Alumni { get; set; }

        public DbSet<Friendship> Friendships { get; set; }

        public DbSet<Mentorship> Mentorships { get; set; }

        public DbSet<MentorshipRequest> MentorshipRequests { get; set; }

        public DbSet<MentorshipConnection> MentorshipConnections { get; set; }  //DB for storing student-alumni mentorship relationships.

        public DbSet<Job> Jobs { get; set; }

        public DbSet<JobApplication> JobApplications { get; set; }          //Student Apply for job

        public DbSet<Event> Events { get; set; }

        public DbSet<EventRegistration> EventRegistrations { get; set; }

        public DbSet<Message> Messages { get; set; }
    }
}