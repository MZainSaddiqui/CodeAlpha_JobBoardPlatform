using CodeAlpha_JobBoardPlatform.Data;
using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobListingController : ControllerBase
    {
        private readonly DBContext _context;

        public JobListingController(DBContext context)
        {
            _context = context;
        }

        // 🔥 POST /api/jobs (Employer job post karega)
        [HttpPost]
        public async Task<IActionResult> CreateJob([FromBody] JobListing job)
        {
            if (string.IsNullOrWhiteSpace(job.Title))
                return BadRequest(new { message = "Title is required" });

            if (job.EmployerId <= 0)
                return BadRequest(new { message = "EmployerId is required" });

            job.PostedDate = DateTime.Now;

            await _context.JobListings.AddAsync(job);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobById), new { id = job.Id }, job);
        }

        // 🔥 GET /api/jobs?search=c#&location=remote (Search + Filter)
        [HttpGet]
        public async Task<IActionResult> GetAll(string? search, string? location)
        {
            var query = _context.JobListings
                .Include(j => j.Employer)
                .Include(j => j.Applications)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(j =>
                    j.Title.Contains(search) ||
                    j.Description.Contains(search));
            }

            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(j => j.Location.Contains(location));
            }

            var jobs = await query
                .Select(j => new
                {
                    j.Id,
                    j.Title,
                    j.Location,
                    j.JobType,
                    j.SalaryRange,
                    j.PostedDate,
                    Employer = j.Employer.CompanyName,
                    ApplicationsCount = j.Applications.Count
                })
                .ToListAsync();

            return Ok(jobs);
        }

        // 🔥 GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetJobById(int id)
        {
            var job = await _context.JobListings
                .Include(j => j.Employer)
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
                return NotFound(new { message = $"Job with Id {id} not found" });

            return Ok(job);
        }

        // 🔥 DELETE JOB (optional but useful)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.JobListings.FindAsync(id);

            if (job == null)
                return NotFound(new { message = "Job not found" });

            _context.JobListings.Remove(job);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Job deleted successfully" });
        }
    }
}