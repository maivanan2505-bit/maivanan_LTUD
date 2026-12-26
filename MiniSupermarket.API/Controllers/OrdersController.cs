using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Admin,Cashier")]
public sealed class OrdersController(SupermarketDbContext db) : ControllerBase
{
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
}
