using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/order-details"), Authorize(Roles = "Admin,Cashier")]
public sealed class OrderDetailsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? orderId)
    {
        var query = db.OrderDetails.AsNoTracking();
        if (orderId.HasValue) query = query.Where(d => d.OrderId == orderId.Value);
        return Ok(await query.OrderBy(d => d.OrderDetailId).Select(d => new
        {
            d.OrderDetailId, d.OrderId, d.ProductId,
            ProductName = d.Product != null ? d.Product.ProductName : "", d.Quantity, d.UnitPrice
        }).ToListAsync());
    }
}
