using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInfoAPI_CodeFirst.Models;
using System.Security.Claims;

namespace StudentInfoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly SchooldbContext _context;

        public UsersController(SchooldbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var currentUserId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value;

            if (currentUserRole == "Teacher")
            {
                var users = await _context.UsersNew.ToListAsync();
                return Ok(users);
            }
            else // Student
            {
                var user = await _context.UsersNew.FindAsync(currentUserId);
                if (user == null) return NotFound();
                return Ok(new List<UserNew> { user });
            }
        }

        // GET by id
        [HttpGet("{id}")]
        [Authorize(Roles = "Teacher,Student")]
        public async Task<ActionResult<UserNew>> GetUser(int id)
        {
            var user = await _context.UsersNew.FindAsync(id);
            if (user == null || user.IsActive != true) return NotFound();
            return user;
        }


        // Create user (Teacher only)
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateUser([FromBody] UserNew user)
        {
            if (string.IsNullOrWhiteSpace(user.Password))
                return BadRequest("Password required");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            user.Password = null;
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            _context.UsersNew.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "User created", data = user });
        }

        // Update user (Teacher only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserNew updatedUser)
        {
            var user = await _context.UsersNew.FindAsync(id);
            if (user == null) return NotFound();

            user.Name = updatedUser.Name ?? user.Name;
            user.Email = updatedUser.Email ?? user.Email;
            user.Role = updatedUser.Role ?? user.Role;

            if (!string.IsNullOrEmpty(updatedUser.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);

            user.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "User updated", data = user });
        }

        // Delete user (soft)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.UsersNew.FindAsync(id);
            if (user == null) return NotFound("User not found");

            user.IsActive = false;
            user.DeletedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "User deleted" });
        }
    }

}
