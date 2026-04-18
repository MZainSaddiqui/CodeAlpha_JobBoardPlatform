namespace CodeAlpha_JobBoardPlatform.Models
{
    public class Candidate
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Skills { get; set; }
        public string ResumePath { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; }
    }
}
