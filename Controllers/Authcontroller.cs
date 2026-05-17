using jupiterGraduation.Dtos;
using jupiterGraduation.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace jupiterGraduation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly string key =
        "JUPITER_GRADUATION_PROJECT_SECRET_KEY_2026_123456789";

        // Fake Database
        private static List<User> users = new List<User>();


        // =========================
        // REGISTER
        // =========================
        [HttpPost("register")]
        public IActionResult Register(UserRegisterDto dto)
        {
            // Validation
            if (dto == null)
                return BadRequest("Invalid data");

            if (string.IsNullOrEmpty(dto.Username) ||
                string.IsNullOrEmpty(dto.Email) ||
                string.IsNullOrEmpty(dto.Password))
            {
                return BadRequest("All fields are required");
            }

            // Check if username already exists
            var userExists = users.FirstOrDefault(x => x.Username == dto.Username);

            if (userExists != null)
                return BadRequest("User already exists");

            // Check confirm password
            if (dto.Password != dto.ConfirmPassword)
                return BadRequest("Passwords do not match");

            // Create User
            var user = new User
            {
                Id = users.Count + 1,
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password,
                Role = "User"
            };

            users.Add(user);

            return Ok("User registered successfully");
        }


        // =========================
        // LOGIN
        // =========================
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto login)
        {
            // Validation
            if (login == null)
                return BadRequest("Invalid login request");

            // Check user
            var user = users.FirstOrDefault(x =>
                x.Username == login.Username &&
                x.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid username or password");

            // Claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            // Key
            var keyBytes = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var creds = new SigningCredentials(
                keyBytes,
                SecurityAlgorithms.HmacSha256);

            // Token
            var token = new JwtSecurityToken(
                issuer: "jupiterGraduation",
                audience: "jupiterUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}