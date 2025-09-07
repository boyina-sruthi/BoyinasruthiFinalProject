using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Dtos.Users;
using RentAPlace.Mvc.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RentAPlace.Mvc.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public UsersApiController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            var existing = _context.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (existing != null)
            {
                if (existing.Role != dto.Role)
                {
                    return BadRequest(new { message = $"User already registered as {existing.Role}. Cannot register as {dto.Role}." });
                }
                return BadRequest(new { message = "User already exists with this email." });
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHah = HashPassword(dto.Password),
                Role = dto.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            
            return Ok(new
            {
                message = $"User registered successfully as {user.Role}. Please login.",
                user.Id,
                user.Role,
                redirectUrl = "/login"
            });
        }

        
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var hashed = HashPassword(dto.Password);
            var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email && u.PasswordHah == hashed);

            if (user == null)
                return Unauthorized(new { message = "Invalid credentials" });

            var token = GenerateJwtToken(user);

            
            var redirectUrl = user.Role == "Owner" ? "/properties/mylistings" : "/properties";

            return Ok(new
            {
                message = $"Login successful as {user.Role}",
                user.Id,
                user.Role,
                token,
                redirectUrl
            });
        }

        
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
