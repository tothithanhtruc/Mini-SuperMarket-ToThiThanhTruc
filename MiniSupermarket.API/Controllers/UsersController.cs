using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public sealed class UsersController : ControllerBase
{
    private readonly SupermarketDbContext _db;
    public UsersController(SupermarketDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserView>>> GetAll() =>
        Ok(await _db.Users.AsNoTracking().OrderBy(u => u.UserId)
            .Select(u => new UserView(u.UserId, u.Username, u.FullName, u.Role, u.IsActive)).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (!ValidRole(request.Role)) return BadRequest(new { message = "Vai trò phải là Admin, Cashier hoặc Warehouse." });
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Tên đăng nhập, họ tên và mật khẩu là bắt buộc." });
        var username = request.Username.Trim();
        if (await _db.Users.AnyAsync(u => u.Username == username)) return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        var user = new User { Username = username, FullName = request.FullName.Trim(), Role = CanonicalRole(request.Role), PasswordHash = PasswordUtility.Hash(request.Password), IsActive = true };
        _db.Users.Add(user); await _db.SaveChangesAsync();
        return Created("api/users", new UserView(user.UserId, user.Username, user.FullName, user.Role, user.IsActive));
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword)) return BadRequest(new { message = "Mật khẩu mới không được để trống." });
        var user = await _db.Users.FindAsync(id); if (user == null) return NotFound();
        user.PasswordHash = PasswordUtility.Hash(request.NewPassword); await _db.SaveChangesAsync(); return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var user = await _db.Users.FindAsync(id); if (user == null) return NotFound();
        if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập." });
        user.IsActive = !user.IsActive; await _db.SaveChangesAsync();
        return Ok(new { user.UserId, user.IsActive });
    }

    private static bool ValidRole(string role) => new[] { "Admin", "Cashier", "Warehouse" }.Any(x => x.Equals(role?.Trim(), StringComparison.OrdinalIgnoreCase));
    private static string CanonicalRole(string role) => new[] { "Admin", "Cashier", "Warehouse" }.First(x => x.Equals(role.Trim(), StringComparison.OrdinalIgnoreCase));
    public sealed record UserView(int UserId, string Username, string FullName, string Role, bool IsActive);
    public sealed record CreateUserRequest(string Username, string FullName, string Password, string Role);
    public sealed record ResetPasswordRequest(string NewPassword);
}
