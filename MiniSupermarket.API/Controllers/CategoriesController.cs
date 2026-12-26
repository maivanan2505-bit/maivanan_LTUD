using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Warehouse")]
public class CategoriesController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await context.Categories.FindAsync(id);
        return category is null ? NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL!" }) : Ok(category);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        return Ok(await context.Categories.AsNoTracking()
            .Where(c => c.CategoryName.Contains(keyword)).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        category.CategoryId = 0;
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, [FromBody] Category update)
    {
        var category = await context.Categories.FindAsync(id);
        if (category is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        category.CategoryName = update.CategoryName;
        category.Description = update.Description;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        if (await context.Products.AnyAsync(p => p.CategoryId == id))
            return Conflict(new { message = "Nhóm hàng đang có sản phẩm." });
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
}
