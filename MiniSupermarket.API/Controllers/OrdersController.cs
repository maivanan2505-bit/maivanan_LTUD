using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController(SupermarketDbContext db, SalesService sales) : ControllerBase
{
    public record CheckoutInput(string? CustomerPhone, List<SaleItem> Items);
    public record SqlOrderLine(int OrderDetailId, int ProductId, string ProductName, int Quantity, decimal UnitPrice)
    {
        public decimal TotalPrice => Quantity * UnitPrice;
    }
    public record OrderView(int OrderId, DateTime OrderDate, int UserId, string? EmployeeName,
        int? CustomerId, string? CustomerName, decimal TotalAmount, List<SqlOrderLine> Details,
        string? EmployeeCode, string? CustomerPhone, string? CustomerAddress);

    private IQueryable<OrderView> OrderViews(IQueryable<MiniSupermarket.API.Models.Order> orders) => orders
        .Select(o => new OrderView(o.OrderId, o.OrderDate, o.UserId,
            o.User != null ? o.User.FullName : null, o.CustomerId,
            o.Customer != null ? o.Customer.CustomerName : null, o.TotalAmount,
            db.OrderDetails.Where(d => d.OrderId == o.OrderId).OrderBy(d => d.OrderDetailId)
                .Select(d => new SqlOrderLine(d.OrderDetailId, d.ProductId,
                    d.Product != null ? d.Product.ProductName : "", d.Quantity, d.UnitPrice)).ToList(),
            o.User != null ? o.User.EmployeeCode : null,
            o.Customer != null ? o.Customer.PhoneNumber : null,
            o.Customer != null ? o.Customer.Address : null));

    [HttpGet]
    public async Task<ActionResult<List<OrderView>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = db.Orders.AsNoTracking();
        if (!User.IsInRole("Admin"))
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            orders = orders.Where(o => o.UserId == userId);
        }
        return Ok(await OrderViews(orders.OrderByDescending(o => o.OrderId)).ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderView>> GetById(int id, CancellationToken cancellationToken)
    {
        var query = db.Orders.AsNoTracking().Where(o => o.OrderId == id);
        if (!User.IsInRole("Admin"))
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            query = query.Where(o => o.UserId == userId);
        }
        var order = (await OrderViews(query)
            .ToListAsync(cancellationToken)).SingleOrDefault();
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CheckoutInput input, CancellationToken cancellationToken)
    {
        if (input.Items is null || input.Items.Any(x => x is null)) return BadRequest("Giỏ hàng không hợp lệ.");
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var employeeId)) return Unauthorized();
        try
        {
            var receipt = await sales.CompleteAsync(employeeId, input.CustomerPhone, input.Items, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = receipt.OrderId }, receipt);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
        catch (OverflowException) { return BadRequest("Số lượng vượt giới hạn."); }
    }

    [HttpGet("reports/daily"), Authorize(Roles = "Admin")]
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
