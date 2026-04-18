using CodeAlpha_JobBoardPlatform.Data;
using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployersController : ControllerBase
    {
        private readonly DBContext _context;

        public EmployersController(DBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL Employers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employers = await _context.Employers
                .AsNoTracking()
                .Select(e => new
                {
                    e.Id,
                    e.CompanyName,
                    e.Website,
                    e.Location,
                    JobsCount = e.JobListings.Count
                })
                .ToListAsync();

            return Ok(employers);
        }

        // ✅ GET Employer by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employer = await _context.Employers
                .Include(e => e.JobListings)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employer == null)
                return NotFound(new { message = $"Employer with Id {id} not found" });

            return Ok(employer);
        }

        // ✅ CREATE Employer
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employer emp)
        {
            if (string.IsNullOrWhiteSpace(emp.CompanyName))
                return BadRequest(new { message = "CompanyName is required" });

            if (string.IsNullOrWhiteSpace(emp.UserId.ToString()))
                return BadRequest(new { message = "UserId is required" });

            await _context.Employers.AddAsync(emp);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
        }

        // ✅ UPDATE Employer
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employer updated)
        {
            var emp = await _context.Employers.FindAsync(id);
            if (emp == null)
                return NotFound(new { message = $"Employer with Id {id} not found" });

            emp.CompanyName = updated.CompanyName;
            emp.Website = updated.Website;
            emp.Description = updated.Description;
            emp.Location = updated.Location;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Employer updated successfully",
                emp.Id,
                emp.CompanyName
            });
        }

        // ✅ DELETE Employer
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Employers
                .Include(e => e.JobListings)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (emp == null)
                return NotFound(new { message = $"Employer with Id {id} not found" });

            if (emp.JobListings.Any())
                return BadRequest(new { message = "Cannot delete employer with active job listings" });

            _context.Employers.Remove(emp);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Employer deleted successfully" });
        }

        // ✅ GET Applications for Employer Jobs
        [HttpGet("applications")]
        public async Task<IActionResult> GetJobApplications()
        {
            var applications = await _context.JobApplications
                .Include(a => a.JobListing)
                .ThenInclude(j => j.Employer)
                .Include(a => a.Candidate)
                .Where(a => a.JobListing.EmployerId == a.JobListing.Employer.Id)
                .Select(a => new
                {
                    a.Id,
                    JobTitle = a.JobListing.Title,
                    CandidateName = a.Candidate.FirstName,
                    a.AppliedDate
                })
                .ToListAsync();

            return Ok(applications);
        }
    }
}