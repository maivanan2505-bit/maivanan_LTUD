using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

// Thực thể khách hàng thân thiết của siêu thị mini.
public class Customer
{
    public int CustomerId { get; set; }
    [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
    public string CustomerName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Số điện thoại không được để trống!")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
    public string PhoneNumber { get; set; } = string.Empty;
    [StringLength(250, ErrorMessage = "Địa chỉ không được vượt quá 250 ký tự!")]
    public string? Address { get; set; }
    [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
    public int RewardPoints { get; set; } = 0;
    public string MembershipRank { get; set; } = "Chuẩn";
}
