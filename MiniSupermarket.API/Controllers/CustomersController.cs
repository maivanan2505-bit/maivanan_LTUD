using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController : ControllerBase
{
    // Dữ liệu khách hàng mẫu lưu trong RAM cho buổi thực hành.
    private static readonly List<Customer> _customers =
    [
        new() { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
        new() { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
        new() { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
        new() { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
        new() { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
    ];

    // GET /api/customers: Lấy danh sách khách hàng.
    [HttpGet]
    public IActionResult GetAll() => Ok(_customers);

    // GET /api/customers/{id}: Lấy một khách hàng theo ID.
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var customer = _customers.FirstOrDefault(item => item.CustomerId == id);
        return customer is null
            ? NotFound(new { message = "Không tìm thấy khách hàng!" })
            : Ok(customer);
    }

    // GET /api/customers/search?keyword=...: Tìm theo tên hoặc số điện thoại.
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

        var result = _customers
            .Where(item => item.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || item.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return Ok(result);
    }

    // POST /api/customers: Thêm khách hàng, kiểm tra bắt buộc và số điện thoại trùng.
    [HttpPost]
    public IActionResult Create([FromBody] Customer newCustomer)
    {
        if (string.IsNullOrWhiteSpace(newCustomer.CustomerName)
            || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });

        newCustomer.CustomerName = newCustomer.CustomerName.Trim();
        newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
        if (_customers.Any(item => item.PhoneNumber == newCustomer.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

        newCustomer.CustomerId = _customers.Count > 0
            ? _customers.Max(item => item.CustomerId) + 1
            : 1;
        _customers.Add(newCustomer);
        return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
    }

    // PUT /api/customers/{id}: Cập nhật hồ sơ khách hàng.
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Customer updateCustomer)
    {
        var customer = _customers.FirstOrDefault(item => item.CustomerId == id);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName)
            || string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });

        var phoneNumber = updateCustomer.PhoneNumber.Trim();
        if (_customers.Any(item => item.CustomerId != id && item.PhoneNumber == phoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

        customer.CustomerName = updateCustomer.CustomerName.Trim();
        customer.PhoneNumber = phoneNumber;
        customer.Address = updateCustomer.Address?.Trim();
        customer.RewardPoints = Math.Max(0, updateCustomer.RewardPoints);
        customer.MembershipRank = string.IsNullOrWhiteSpace(updateCustomer.MembershipRank)
            ? "Chuẩn"
            : updateCustomer.MembershipRank.Trim();
        return NoContent();
    }

    // DELETE /api/customers/{id}: Xóa khách hàng.
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var customer = _customers.FirstOrDefault(item => item.CustomerId == id);
        if (customer is null)
            return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

        _customers.Remove(customer);
        return NoContent();
    }
}
