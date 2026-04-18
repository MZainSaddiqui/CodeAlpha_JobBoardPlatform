namespace CodeAlpha_JobBoardPlatform.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public string CoverLetter { get; set; }
        public int JobListingId { get; set; }
        public virtual JobListing JobListing { get; set; }
        public int CandidateId { get; set; }
        public virtual Candidate Candidate { get; set; }
    }
}
