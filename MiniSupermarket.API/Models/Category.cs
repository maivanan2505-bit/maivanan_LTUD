namespace MiniSupermarket.API.Models;

// Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini.
public class Category
{
    // Mã định danh nhóm hàng (khóa chính).
    public int CategoryId { get; set; }

    // Tên nhóm hàng (bắt buộc, không được để trống).
    public string CategoryName { get; set; } = string.Empty;

    // Mô tả chi tiết về nhóm hàng (có thể để trống).
    public string? Description { get; set; }
}
