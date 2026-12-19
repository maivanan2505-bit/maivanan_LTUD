using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        return customer is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(customer);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        return Ok(await context.Customers.AsNoTracking()
            .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword)).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Customer customer)
    {
        if (await context.Customers.AnyAsync(c => c.PhoneNumber == customer.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại!" });
        customer.CustomerId = 0;
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Customer update)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        if (await context.Customers.AnyAsync(c => c.CustomerId != id && c.PhoneNumber == update.PhoneNumber))
            return Conflict(new { message = "Số điện thoại này đã tồn tại!" });
        customer.CustomerName = update.CustomerName;
        customer.PhoneNumber = update.PhoneNumber;
        customer.Address = update.Address;
        customer.RewardPoints = update.RewardPoints;
        customer.MembershipRank = update.MembershipRank;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
        if (await context.Orders.AnyAsync(o => o.CustomerId == id))
            return Conflict(new { message = "Khách hàng đã có đơn hàng." });
        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
