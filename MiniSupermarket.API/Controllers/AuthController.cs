using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _db;
        public AuthController(IConfiguration configuration, SupermarketDbContext db) { _configuration = configuration; _db = db; }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request) {
            var username = request.Username.Trim().ToLowerInvariant() switch {
                "admin" => "admin01", "cashier" => "cashier01", _ => request.Username.Trim().ToLowerInvariant()
            };
            var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == username);
            if (user is null || !user.IsActive || user.PasswordHash is null ||
                user.Role is not ("Admin" or "Cashier" or "Warehouse") ||
                new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            var token = GenerateJwtToken(user.Username!, user.Role, user.UserId, PracticeAccounts.TokenStamp(user.PasswordHash));
            return Ok(new { success = true, token, role = user.Role, username = user.Username });
        }

        private string GenerateJwtToken(string username, string role, int userId, string stamp) {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");
            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.Name, username), new Claim(ClaimTypes.Role, role),
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()), new Claim("session_stamp", stamp)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }
    }

    public class LoginRequestDto {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
