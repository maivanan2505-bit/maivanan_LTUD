using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController(SupermarketDbContext db, SalesService sales) : ControllerBase
{
    public record CheckoutInput(string? CustomerPhone, List<SaleItem> Items);
    public record SqlOrderLine(int OrderDetailId, int ProductId, string ProductName, int Quantity, decimal UnitPrice);
    public record OrderView(int OrderId, DateTime OrderDate, int UserId, string? EmployeeName,
        int? CustomerId, string? CustomerName, decimal TotalAmount, List<SqlOrderLine> Details);

    private IQueryable<OrderView> OrderViews(IQueryable<MiniSupermarket.API.Models.Order> orders) => orders
        .Select(o => new OrderView(o.OrderId, o.OrderDate, o.UserId,
            o.User != null ? o.User.FullName : null, o.CustomerId,
            o.Customer != null ? o.Customer.CustomerName : null, o.TotalAmount,
            db.OrderDetails.Where(d => d.OrderId == o.OrderId).OrderBy(d => d.OrderDetailId)
                .Select(d => new SqlOrderLine(d.OrderDetailId, d.ProductId,
                    d.Product != null ? d.Product.ProductName : "", d.Quantity, d.UnitPrice)).ToList()));

    [HttpGet]
    public async Task<ActionResult<List<OrderView>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await OrderViews(db.Orders.AsNoTracking().OrderByDescending(o => o.OrderId)).ToListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderView>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = (await OrderViews(db.Orders.AsNoTracking().Where(o => o.OrderId == id))
            .ToListAsync(cancellationToken)).SingleOrDefault();
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CheckoutInput input, CancellationToken cancellationToken)
    {
        if (input.Items is null || input.Items.Any(x => x is null)) return BadRequest("Giỏ hàng không hợp lệ.");
        var employeeCode = User.Identity?.Name switch { "admin" => "NV001", "cashier" => "NV002", _ => null };
        if (employeeCode is null) return Unauthorized();
        var employeeId = await db.Users.Where(u => u.EmployeeCode == employeeCode)
            .Select(u => (int?)u.UserId).SingleOrDefaultAsync(cancellationToken);
        if (employeeId is null) return Conflict("Không tìm thấy nhân viên trong CSDL.");
        try
        {
            var receipt = await sales.CompleteAsync(employeeId.Value, input.CustomerPhone, input.Items, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = receipt.OrderId }, receipt);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        catch (OverflowException) { return BadRequest("Số lượng vượt giới hạn."); }
    }

    [HttpGet("reports/daily")]
    public async Task<IActionResult> Report([FromQuery] DateTime date, CancellationToken cancellationToken)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        var orders = db.Orders.AsNoTracking().Where(o => o.OrderDate >= start && o.OrderDate < end);
        var count = await orders.CountAsync(cancellationToken);
        var total = await orders.SumAsync(o => (decimal?)o.TotalAmount, cancellationToken) ?? 0;
        var best = await db.OrderDetails.AsNoTracking().Where(d => d.Order != null &&
                d.Order.OrderDate >= start && d.Order.OrderDate < end && d.Product != null)
            .GroupBy(d => new { d.ProductId, d.Product!.ProductName })
            .OrderByDescending(g => g.Sum(d => d.Quantity)).ThenBy(g => g.Key.ProductId)
            .Select(g => g.Key.ProductName).FirstOrDefaultAsync(cancellationToken);
        return Ok(new { totalOrders = count, totalRevenue = total, bestSeller = best });
    }
}
