namespace CodeAlpha_JobBoardPlatform.Models
{
    public class Employer
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<JobListing> JobListings { get; set; }
    }
}
