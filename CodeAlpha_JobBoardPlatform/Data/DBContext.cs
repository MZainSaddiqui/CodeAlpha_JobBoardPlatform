using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeAlpha_JobBoardPlatform.Data
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<JobListing> JobListings { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Candidate> Candidates { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tables ki configuration ke liye base call zaroori hai
            base.OnModelCreating(modelBuilder);

            // 1. User aur Employer ka One-to-One Rishta
            modelBuilder.Entity<Employer>()
                .HasOne(e => e.User)
                .WithOne(u => u.EmployerProfile)
                .HasForeignKey<Employer>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 2. User aur Candidate ka One-to-One Rishta
            modelBuilder.Entity<Candidate>()
                .HasOne(c => c.User)
                .WithOne(u => u.CandidateProfile)
                .HasForeignKey<Candidate>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Employer aur JobListing ka One-to-Many Rishta
            modelBuilder.Entity<JobListing>()
                .HasOne(j => j.Employer)
                .WithMany(e => e.JobListings)
                .HasForeignKey(j => j.EmployerId)
                .OnDelete(DeleteBehavior.Cascade);

            // 4. JobListing aur JobApplication ka One-to-Many Rishta
            modelBuilder.Entity<JobApplication>()
                .HasOne(ja => ja.JobListing)
                .WithMany(j => j.Applications)
                .HasForeignKey(ja => ja.JobListingId)
                .OnDelete(DeleteBehavior.Restrict); // Restrict taake accidental delete na ho

            // 5. Candidate aur JobApplication ka One-to-Many Rishta
            modelBuilder.Entity<JobApplication>()
                .HasOne(ja => ja.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(ja => ja.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            // Salary ki Precision set karna (Database decimal errors se bachne ke liye)
            modelBuilder.Entity<JobListing>()
                .Property(j => j.SalaryRange)
                .HasColumnType("decimal(18,2)");
        }
    }
}