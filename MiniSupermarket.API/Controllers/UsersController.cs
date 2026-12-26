using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/users"), Authorize(Roles = "Admin")]
public sealed class UsersController(SupermarketDbContext db) : ControllerBase
{
    public record CreateUser([Required, StringLength(50, MinimumLength = 3)] string Username,
        [Required, StringLength(100)] string FullName,
        [Required, StringLength(100, MinimumLength = 6)] string Password, [Required] string Role);
    public record ResetPassword([Required, StringLength(100, MinimumLength = 6)] string Password);
    public record UpdateUser([Required, StringLength(100)] string FullName, [Required] string Role);

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Users.AsNoTracking()
        .OrderBy(u => u.UserId)
        .Select(u => new { u.UserId, u.EmployeeCode, u.FullName, u.Username, u.Role, u.IsActive, u.Position }).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUser input)
    {
        var username = input.Username.Trim().ToLowerInvariant();
        if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-z0-9_]{3,50}$") ||
            input.Role is not ("Admin" or "Cashier" or "Warehouse") || string.IsNullOrWhiteSpace(input.FullName))
            return BadRequest("Tên đăng nhập, họ tên hoặc vai trò không hợp lệ.");
        if (username is "admin" or "cashier" || await db.Users.AnyAsync(u => u.Username == username))
            return Conflict("Tên đăng nhập đã tồn tại hoặc được dành riêng.");
        var user = new User { Username = username, FullName = input.FullName.Trim(), Role = input.Role,
            Position = input.Role == "Admin" ? "Quản trị viên" : input.Role == "Cashier" ? "Thu ngân" : "Thủ kho",
            EmployeeCode = "NV" + Guid.NewGuid().ToString("N"), IsActive = true };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, input.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Created($"api/users/{user.UserId}", new { user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
    }

    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> Reset(int id, ResetPassword input)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, input.Password);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUser input)
    {
        if (string.IsNullOrWhiteSpace(input.FullName) || input.Role is not ("Admin" or "Cashier" or "Warehouse"))
            return BadRequest("Họ tên hoặc vai trò không hợp lệ.");
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound("Không tìm thấy tài khoản.");
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString() && input.Role != user.Role)
            return BadRequest("Không thể đổi vai trò của tài khoản đang đăng nhập.");
        user.FullName = input.FullName.Trim();
        user.Role = input.Role;
        user.Position = input.Role == "Admin" ? "Quản trị viên" : input.Role == "Cashier" ? "Thu ngân" : "Thủ kho";
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:int}/toggle-lock")]
    public async Task<IActionResult> ToggleLock(int id)
    {
        if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
            return BadRequest("Không thể khóa tài khoản đang đăng nhập.");
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        user.IsActive = !user.IsActive;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
