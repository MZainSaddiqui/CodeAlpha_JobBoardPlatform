using CodeAlpha_JobBoardPlatform.Data;
using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobApplicationsController : ControllerBase
    {
        private readonly DBContext _context;

        public JobApplicationsController(DBContext context)
        {
            _context = context;
        }

        // ✅ POST /api/applications/apply
        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] JobApplication app)
        {
            if (app.JobListingId <= 0)
                return BadRequest(new { message = "JobListingId is required" });

            if (app.CandidateId <= 0)
                return BadRequest(new { message = "CandidateId is required" });

            var jobExists = await _context.JobListings
                .AnyAsync(j => j.Id == app.JobListingId);

            if (!jobExists)
                return BadRequest(new { message = "Job not found" });

            var candidateExists = await _context.Candidates
                .AnyAsync(c => c.Id == app.CandidateId);

            if (!candidateExists)
                return BadRequest(new { message = "Candidate not found" });

            await _context.JobApplications.AddAsync(app);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Job applied successfully",
                app.Id,
                app.AppliedDate
            });
        }

        // ✅ GET /api/employers/applications
        [HttpGet("/api/employers/applications")]
        public async Task<IActionResult> GetEmployerApplications()
        {
            var applications = await _context.JobApplications
                .Include(a => a.JobListing)
                .Include(a => a.Candidate)
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    a.AppliedDate,
                    a.CoverLetter,
                    JobTitle = a.JobListing.Title,
                    CandidateName = a.Candidate.FirstName
                })
                .ToListAsync();

            return Ok(applications);
        }

        // ✅ PATCH /api/applications/{id}/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var app = await _context.JobApplications.FindAsync(id);

            if (app == null)
                return NotFound(new { message = $"Application with Id {id} not found" });

            // NOTE: Status field model me add hona chahiye (recommended)
            // app.Status = status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Application status updated",
                app.Id
            });
        }

        // ✅ GET ALL Applications
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var apps = await _context.JobApplications
                .Include(a => a.JobListing)
                .Include(a => a.Candidate)
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    a.AppliedDate,
                    a.CoverLetter,
                    Job = a.JobListing.Title,
                    Candidate = a.Candidate.FirstName
                })
                .ToListAsync();

            return Ok(apps);
        }

        // ✅ GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var app = await _context.JobApplications
                .Include(a => a.JobListing)
                .Include(a => a.Candidate)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (app == null)
                return NotFound(new { message = $"Application with Id {id} not found" });

            return Ok(app);
        }

        // ❌ DELETE (optional but useful)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var app = await _context.JobApplications.FindAsync(id);

            if (app == null)
                return NotFound(new { message = $"Application not found" });

            _context.JobApplications.Remove(app);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Application deleted" });
        }
    }
}