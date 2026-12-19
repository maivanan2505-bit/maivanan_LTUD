using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

// Lớp biểu diễn thực thể Nhóm hàng hóa trong siêu thị mini.
[Table("Categories")]
public class Category
{
    // Mã định danh nhóm hàng (khóa chính).
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CategoryId { get; set; }

    // Tên nhóm hàng (bắt buộc, không được để trống).
    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    // Mô tả chi tiết về nhóm hàng (có thể để trống).
    [StringLength(255)]
    public string? Description { get; set; }

    [JsonIgnore]
    public virtual ICollection<Product>? Products { get; set; }
}
