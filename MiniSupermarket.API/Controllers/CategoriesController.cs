using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController : ControllerBase
{
    // Dữ liệu mẫu In-Memory, dùng để thực hành khi chưa có cơ sở dữ liệu.
    private static readonly List<Category> _categories =
    [
        new() { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
        new() { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
        new() { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
        new() { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
        new() { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
    ];

    // GET /api/categories: Lấy toàn bộ danh sách nhóm hàng.
    [HttpGet]
    public IActionResult GetAll() => Ok(_categories);

    // GET /api/categories/{id}: Lấy chi tiết nhóm hàng theo ID.
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var category = _categories.FirstOrDefault(item => item.CategoryId == id);
        return category is null
            ? NotFound(new { message = "Không tìm thấy nhóm hàng!" })
            : Ok(category);
    }

    // GET /api/categories/search?keyword=...: Tìm theo tên, không phân biệt hoa thường.
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

        var result = _categories
            .Where(item => item.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(result);
    }

    // POST /api/categories: Thêm nhóm hàng mới.
    [HttpPost]
    public IActionResult Create([FromBody] Category newCategory)
    {
        if (string.IsNullOrWhiteSpace(newCategory.CategoryName))
            return BadRequest(new { message = "Tên không được trống!" });

        newCategory.CategoryId = _categories.Count > 0
            ? _categories.Max(item => item.CategoryId) + 1
            : 1;
        _categories.Add(newCategory);
        return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
    }

    // PUT /api/categories/{id}: Cập nhật nhóm hàng.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Update(int id, [FromBody] Category updateCategory)
    {
        var category = _categories.FirstOrDefault(item => item.CategoryId == id);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(updateCategory.CategoryName))
            return BadRequest(new { message = "Tên không được trống!" });

        category.CategoryName = updateCategory.CategoryName.Trim();
        category.Description = updateCategory.Description;
        return NoContent();
    }

    // DELETE /api/categories/{id}: Xóa nhóm hàng.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var category = _categories.FirstOrDefault(item => item.CategoryId == id);
        if (category is null)
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });

        _categories.Remove(category);
        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
}
