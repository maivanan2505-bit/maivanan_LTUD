using Microsoft.AspNetCore.Mvc;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/pos-practice")]
public sealed class PosPracticeController : ControllerBase
{
    public record PracticeProduct(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId, string? CategoryName);
    public record PracticeLine(int ProductId, int Quantity);
    public record PracticeOrder(IReadOnlyList<PracticeLine> Items);
    public record PracticeQuote(decimal TotalAmount);
    public record PracticeCustomer(string FullName, string MembershipRank);

    // Danh mục dành riêng cho bài thực hành. Không ghi hóa đơn hoặc tồn kho.
    private static readonly PracticeProduct[] Products =
    [
        new(1, "HM00001", "Bánh quy bơ", 12000, 50, 1, "Bánh kẹo"),
        new(2, "HM00002", "Trà xanh chai", 15500, 55, 2, "Nước giải khát"),
        new(3, "HM00003", "Sữa tươi 1L", 19000, 60, 3, "Sữa"),
        new(4, "HM00004", "Mì vị bò", 22500, 65, 4, "Mì"),
        new(5, "HM00005", "Dầu ăn 1L", 26000, 70, 5, "Gia vị")
    ];

    [HttpGet("products/{barcode}")]
    public ActionResult<PracticeProduct> FindProduct(string barcode)
    {
        var product = Products.FirstOrDefault(p => string.Equals(p.Barcode, barcode.Trim(), StringComparison.OrdinalIgnoreCase));
        return product is null ? NotFound("Không tìm thấy mã vạch thực hành.") : Ok(product);
    }

    [HttpGet("customers/{phone}")]
    public ActionResult<PracticeCustomer> FindCustomer(string phone) =>
        phone == "0000000000" ? Ok(new PracticeCustomer("Khách thực hành", "Chuẩn")) : NotFound();

    [HttpPost("quote")]
    public ActionResult<PracticeQuote> Quote(PracticeOrder order)
    {
        if (order.Items is null || order.Items.Count == 0 || order.Items.Any(x => x.Quantity <= 0))
            return BadRequest("Giỏ hàng không hợp lệ.");
        decimal total = 0;
        foreach (var group in order.Items.GroupBy(x => x.ProductId))
        {
            var product = Products.FirstOrDefault(x => x.ProductId == group.Key);
            var quantity = group.Sum(x => (long)x.Quantity);
            if (product is null || quantity > product.StockQuantity)
                return BadRequest("Sản phẩm không tồn tại hoặc vượt tồn kho mẫu.");
            total += product.Price * quantity;
        }
        return Ok(new PracticeQuote(total));
    }
}
