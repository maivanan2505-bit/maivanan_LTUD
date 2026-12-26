using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public sealed class ProductsController(SupermarketDbContext db) : ControllerBase
{
    public record SqlProductInput(
        [Required, StringLength(50)] string Barcode,
        [Required, StringLength(150)] string ProductName,
        [Range(0, 100000000)] decimal Price,
        [Range(0, int.MaxValue)] int StockQuantity,
        [Range(1, int.MaxValue)] int CategoryId);
    public record StockReceipt([Range(1, 1000000)] int Quantity);

    public record ProductView(int ProductId, string Barcode, string ProductName, decimal Price,
        int StockQuantity, int CategoryId, string? CategoryName);

    private IQueryable<ProductView> Views() => db.Products.AsNoTracking().Select(p =>
        new ProductView(p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity,
            p.CategoryId, p.Category != null ? p.Category.CategoryName : null));

    [HttpGet, Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetAll([FromQuery] string? barcode, [FromQuery] int? categoryId)
    {
        var products = db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(barcode)) products = products.Where(p => p.Barcode.Contains(barcode.Trim()));
        if (categoryId.HasValue) products = products.Where(p => p.CategoryId == categoryId.Value);
        return Ok(await products.OrderBy(p => p.ProductId).Select(p =>
            new ProductView(p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity,
                p.CategoryId, p.Category != null ? p.Category.CategoryName : null)).ToListAsync());
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> Find(string barcode)
    {
        var product = await db.Products.AsNoTracking().Where(p => p.Barcode == barcode)
            .Select(p => new ProductView(p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity,
                p.CategoryId, p.Category != null ? p.Category.CategoryName : null)).SingleOrDefaultAsync();
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost, Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(SqlProductInput input)
    {
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId)) return BadRequest("Nhóm hàng không tồn tại.");
        if (await db.Products.AnyAsync(p => p.Barcode == input.Barcode.Trim())) return Conflict("Mã vạch đã tồn tại.");
        var product = new Product { Barcode = input.Barcode.Trim(), ProductName = input.ProductName.Trim(),
            Price = input.Price, StockQuantity = input.StockQuantity, CategoryId = input.CategoryId };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return Created($"api/products/barcode/{Uri.EscapeDataString(product.Barcode)}", product);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, SqlProductInput input)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId)) return BadRequest("Nhóm hàng không tồn tại.");
        if (await db.Products.AnyAsync(p => p.ProductId != id && p.Barcode == input.Barcode.Trim())) return Conflict("Mã vạch đã tồn tại.");
        product.Barcode = input.Barcode.Trim(); product.ProductName = input.ProductName.Trim();
        product.Price = input.Price; product.StockQuantity = input.StockQuantity; product.CategoryId = input.CategoryId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (await db.OrderDetails.AnyAsync(d => d.ProductId == id)) return Conflict("Sản phẩm đã có trong đơn hàng.");
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/stock-receipts"), Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> ReceiveStock(int id, StockReceipt receipt)
    {
        var changed = await db.Products.Where(p => p.ProductId == id &&
                p.StockQuantity <= int.MaxValue - receipt.Quantity)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.StockQuantity, p => p.StockQuantity + receipt.Quantity));
        if (changed == 0)
            return await db.Products.AnyAsync(p => p.ProductId == id)
                ? BadRequest("Số lượng tồn kho vượt giới hạn.") : NotFound();
        return NoContent();
    }
}
