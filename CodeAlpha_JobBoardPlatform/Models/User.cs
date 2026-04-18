namespace CodeAlpha_JobBoardPlatform.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserType { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public virtual Employer? EmployerProfile { get; set; }
        public virtual Candidate? CandidateProfile { get; set; }
    }
}
