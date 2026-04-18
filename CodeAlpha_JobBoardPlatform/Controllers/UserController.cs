using CodeAlpha_JobBoardPlatform.Data;
using CodeAlpha_JobBoardPlatform.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DBContext _context;

        public UserController(DBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL USERS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName,
                    u.UserType,
                    u.IsActive,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        // ✅ GET USER BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users
                .Include(u => u.EmployerProfile)
                .Include(u => u.CandidateProfile)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found" });

            return Ok(user);
        }

        // ✅ CREATE USER (Employer / Candidate)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            if (string.IsNullOrWhiteSpace(user.FirstName))
                return BadRequest(new { message = "FirstName is required" });

            if (string.IsNullOrWhiteSpace(user.UserType))
                return BadRequest(new { message = "UserType is required (Employer/Candidate)" });

            if (user.UserType != "Employer" && user.UserType != "Candidate")
                return BadRequest(new { message = "UserType must be Employer or Candidate" });

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
        }

        // ✅ UPDATE USER
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] User updated)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found" });

            user.FirstName = updated.FirstName;
            user.LastName = updated.LastName;
            user.ProfilePictureUrl = updated.ProfilePictureUrl;
            user.IsActive = updated.IsActive;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User updated successfully",
                user.UserId,
                user.FirstName,
                user.LastName
            });
        }

        // ✅ DELETE USER
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found" });

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }

        // ✅ GET EMPLOYERS ONLY
        [HttpGet("employers")]
        public async Task<IActionResult> GetEmployers()
        {
            var employers = await _context.Users
                .Where(u => u.UserType == "Employer")
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName
                })
                .ToListAsync();

            return Ok(employers);
        }

        // ✅ GET CANDIDATES ONLY
        [HttpGet("candidates")]
        public async Task<IActionResult> GetCandidates()
        {
            var candidates = await _context.Users
                .Where(u => u.UserType == "Candidate")
                .Select(u => new
                {
                    u.UserId,
                    u.FirstName,
                    u.LastName
                })
                .ToListAsync();

            return Ok(candidates);
        }

        // ✅ TOGGLE ACTIVE STATUS
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found" });

            user.IsActive = !user.IsActive;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User status updated",
                user.UserId,
                user.IsActive
            });
        }
    }
}