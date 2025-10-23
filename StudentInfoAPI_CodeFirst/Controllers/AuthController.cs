using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentInfoAPI_CodeFirst.Models;
using StudentInfoAPI_CodeFirst.Models.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentInfoAPI_CodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SchooldbContext _context;
        private readonly IConfiguration _config;

        public AuthController(SchooldbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserNew user)
        {
            if (await _context.UsersNew.AnyAsync(u => u.Email == user.Email))
                return BadRequest(new { success = false, message = "Email already exists." });

            if (user.Role != "Teacher" && user.Role != "Student")
                return BadRequest(new { success = false, message = "Role must be 'Teacher' or 'Student'" });

            if (string.IsNullOrWhiteSpace(user.Password))
                return BadRequest(new { success = false, message = "Password is required." });

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            user.Password = null;
            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            _context.UsersNew.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "User registered successfully", data = user });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            var user = await _context.UsersNew.FirstOrDefaultAsync(u => u.Email == login.Email && u.IsActive);
            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
                return Unauthorized(new { success = false, message = "Invalid Email or Password." });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                success = true,
                message = "Login successful",
                data = new
                {
                    Token = token,
                    Role = user.Role,
                    Name = user.Name,
                    UserId = user.UserId
                }
            });
        }

        private string GenerateJwtToken(UserNew user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:DurationInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}
