using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RentAPlace.Mvc.Data;
using RentAPlace.Mvc.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RentAPlace.Mvc.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public UsersController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        
        public IActionResult Register()
        {
            ViewBag.Message = TempData["SuccessMessage"];
            return View();
        }

        
        [HttpPost]
        public IActionResult Register(User user, string password)
        {
            var existing = _context.Users.FirstOrDefault(u => u.Email == user.Email);

            if (existing != null)
            {
                if (existing.Role != user.Role)
                {
                    ModelState.AddModelError("", $"User already registered as {existing.Role}. Cannot register as {user.Role}.");
                }
                else
                {
                    ModelState.AddModelError("", "User already exists with this email.");
                }
                return View(user); 
            }

            user.PasswordHah = HashPassword(password);
            _context.Users.Add(user);
            _context.SaveChanges();

        
            TempData["SuccessMessage"] = $"User registered successfully as {user.Role}. Please login.";
            return RedirectToAction("Login");
        }

        // Login (GET)
        public IActionResult Login()
        {
            ViewBag.Message = TempData["SuccessMessage"];
            return View();
        }

        // Login (POST)
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var hashed = HashPassword(password);
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordHah == hashed);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid credentials"); 
                return View(); 
            }

            var token = GenerateJwtToken(user);

            // Store JWT in session
            HttpContext.Session.SetString("JwtToken", token);
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Role", user.Role);

            TempData["SuccessMessage"] = $"Welcome {user.Name}! You are logged in as {user.Role}.";

            
            return RedirectToAction("Index", "Home");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have been logged out.";
            return RedirectToAction("Login");
        }

        // Password hashing
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            return Convert.ToBase64String(sha.ComputeHash(bytes));
        }

        // JWT Token generator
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
