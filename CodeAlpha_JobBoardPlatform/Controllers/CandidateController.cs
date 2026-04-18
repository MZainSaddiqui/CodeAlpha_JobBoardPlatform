using CodeAlpha_JobBoardPlatform.Data;
using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatesController : ControllerBase
    {
        private readonly DBContext _context;
        private readonly IWebHostEnvironment _env;

        public CandidatesController(DBContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ✅ GET ALL Candidates
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var candidates = await _context.Candidates
                .AsNoTracking()
                .Select(c => new
                {
                    c.Id,
                    FullName = c.FirstName + " " + c.LastName,
                    c.Phone,
                    c.Skills,
                    c.ResumePath
                })
                .ToListAsync();

            return Ok(candidates);
        }

        // ✅ GET Candidate By ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var candidate = await _context.Candidates
                .Include(c => c.Applications)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (candidate == null)
                return NotFound(new { message = $"Candidate with Id {id} not found" });

            return Ok(candidate);
        }

        // ✅ CREATE Candidate
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Candidate candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate.FirstName))
                return BadRequest(new { message = "FirstName is required" });

            if (candidate.UserId <= 0)
                return BadRequest(new { message = "UserId is required" });

            var userExists = await _context.Users
                .AnyAsync(u => u.UserId == candidate.UserId);

            if (!userExists)
                return BadRequest(new { message = "User not found" });

            await _context.Candidates.AddAsync(candidate);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = candidate.Id }, candidate);
        }

        // ✅ UPLOAD RESUME
        [HttpPost("upload-resume")]
        public async Task<IActionResult> UploadResume(int candidateId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "File is required" });

            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null)
                return NotFound(new { message = "Candidate not found" });

            // Folder create
            var folderPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "resumes");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // Unique file name
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            candidate.ResumePath = "/resumes/" + fileName;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Resume uploaded successfully",
                candidate.ResumePath
            });
        }

        // ✅ UPDATE Candidate
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Candidate updated)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null)
                return NotFound(new { message = $"Candidate with Id {id} not found" });

            candidate.FirstName = updated.FirstName;
            candidate.LastName = updated.LastName;
            candidate.Phone = updated.Phone;
            candidate.Skills = updated.Skills;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Candidate updated successfully",
                candidate.Id,
                candidate.FirstName
            });
        }

        // ✅ DELETE Candidate
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);

            if (candidate == null)
                return NotFound(new { message = $"Candidate with Id {id} not found" });

            _context.Candidates.Remove(candidate);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Candidate deleted successfully" });
        }
    }
}