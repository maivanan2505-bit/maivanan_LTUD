using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public record SaleItem(int ProductId, int Quantity);
public record SaleReceipt(int OrderId, decimal TotalAmount);

// Lưu hóa đơn và cập nhật tồn kho trong cùng một giao dịch.
public sealed class SalesService(SupermarketDbContext db)
{
    public async Task<SaleReceipt> CompleteAsync(
        int employeeId, string? customerPhone, IReadOnlyList<SaleItem> items,
        CancellationToken cancellationToken = default)
    {
        if (items.Count == 0 || items.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
            throw new ArgumentException("Giỏ hàng không hợp lệ.");

        var lines = items.GroupBy(x => x.ProductId)
            .Select(g => new SaleItem(g.Key, checked(g.Sum(x => x.Quantity))))
            .OrderBy(x => x.ProductId).ToList();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        if (!await db.Users.AnyAsync(x => x.UserId == employeeId, cancellationToken))
            throw new ArgumentException("Không tìm thấy nhân viên lập hóa đơn.");

        int? customerId = null;
        if (!string.IsNullOrWhiteSpace(customerPhone))
        {
            customerId = await db.Customers.Where(x => x.PhoneNumber == customerPhone.Trim())
                .Select(x => (int?)x.CustomerId).SingleOrDefaultAsync(cancellationToken);
            if (customerId is null) throw new ArgumentException("Không tìm thấy khách hàng.");
        }

        var order = new Order { UserId = employeeId, CustomerId = customerId, OrderDate = DateTime.Now };
        var details = new List<OrderDetail>();
        foreach (var line in lines)
        {
            var product = await db.Products.AsNoTracking()
                .SingleOrDefaultAsync(x => x.ProductId == line.ProductId, cancellationToken)
                ?? throw new ArgumentException("Không tìm thấy sản phẩm.");
            var affected = await db.Products
                .Where(x => x.ProductId == line.ProductId && x.StockQuantity >= line.Quantity && x.Price == product.Price)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.StockQuantity, x => x.StockQuantity - line.Quantity), cancellationToken);
            if (affected != 1) throw new InvalidOperationException($"Tồn kho hoặc giá của {product.ProductName} đã thay đổi.");

            details.Add(new OrderDetail { ProductId = product.ProductId, Quantity = line.Quantity, UnitPrice = product.Price });
            order.TotalAmount += product.Price * line.Quantity;
        }
        order.OrderDetails = details;
        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new SaleReceipt(order.OrderId, order.TotalAmount);
    }
}
