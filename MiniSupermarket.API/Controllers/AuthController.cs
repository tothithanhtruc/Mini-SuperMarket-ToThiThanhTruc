using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MiniSupermarket.API.Data;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;
using System.Security.Cryptography;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _db;

        public AuthController(IConfiguration configuration, SupermarketDbContext db)
        {
            _configuration = configuration;
            _db = db;
        }

        // Endpoint Đăng nhập: POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user is { IsActive: true } && PasswordUtility.Verify(request.Password, user.PasswordHash))
            {
                var token = GenerateJwtToken(user.Username, user.Role);
                return Ok(new { success = true, token, role = user.Role, fullName = user.FullName });
            }

            // Trả về mã 401 nếu sai thông tin đăng nhập
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
        }

        // Hàm phụ trợ: Sinh chuỗi JWT Token có chữ ký bảo mật HS256
        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            // Lấy khóa bí mật từ appsettings.json (hoặc dùng khóa mặc định nếu chưa cấu hình)
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(2), // Thời hạn sống của token là 2 tiếng
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    // Lớp DTO hứng dữ liệu đăng nhập từ Client gửi lên
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
