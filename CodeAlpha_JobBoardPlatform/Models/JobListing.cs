namespace CodeAlpha_JobBoardPlatform.Models
{
    public class JobListing
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Requirements { get; set; }
        public decimal SalaryRange { get; set; }
        public string Location { get; set; }
        public string JobType { get; set; }
        public DateTime PostedDate { get; set; } = DateTime.Now;
        public DateTime ExpiryDate { get; set; }
        public int EmployerId { get; set; }
        public virtual Employer Employer { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; }
    }
}
