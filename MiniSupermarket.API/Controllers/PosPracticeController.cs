using Microsoft.AspNetCore.Mvc;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/pos-practice")]
public sealed class PosPracticeController : ControllerBase
{
    public record Product(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId, string? CategoryName);
    public record ProductInput(string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
    public record Line(int ProductId, int Quantity);
    public record OrderInput(IReadOnlyList<Line> Items);
    public record Quote(decimal TotalAmount);
    public record Customer(string FullName, string MembershipRank);
    public record OrderLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice);
    public record OrderRow(int OrderId, DateTime OrderDate, decimal TotalAmount, IReadOnlyList<OrderLine> Items, int UserId = 1, int? CustomerId = null);
    public record Revenue(int TotalOrders, decimal TotalRevenue, string? BestSeller);
    public record Category(int CategoryId, string CategoryName);

    // Dữ liệu thực hành chỉ tồn tại trong bộ nhớ của API.
    private static readonly object Gate = new();
    private static readonly Category[] Categories =
        [new(1, "Bánh kẹo"), new(2, "Nước giải khát"), new(3, "Sữa"), new(4, "Mì"), new(5, "Gia vị")];
    private static readonly List<Product> Products =
    [
        new(1, "HM00001", "Bánh quy bơ", 12000, 50, 1, "Bánh kẹo"),
        new(2, "HM00002", "Trà xanh chai", 15500, 55, 2, "Nước giải khát"),
        new(3, "HM00003", "Sữa tươi 1L", 19000, 60, 3, "Sữa"),
        new(4, "HM00004", "Mì vị bò", 22500, 65, 4, "Mì"),
        new(5, "HM00005", "Dầu ăn 1L", 26000, 70, 5, "Gia vị")
    ];
    private static readonly List<OrderRow> Orders =
    [
        new(1, DateTime.Today.AddHours(8), 39500,
            [new(1, "Bánh quy bơ", 2, 12000), new(2, "Trà xanh chai", 1, 15500)], 1, 1)
    ];
    private static int nextProductId = 6;
    private static int nextOrderId = 2;

    [HttpGet("categories")]
    public ActionResult<Category[]> GetCategories() => Ok(Categories);

    [HttpGet("products")]
    public ActionResult<Product[]> GetProducts([FromQuery] string? barcode, [FromQuery] int? categoryId)
    {
        lock (Gate)
            return Ok(Products.Where(p => (string.IsNullOrWhiteSpace(barcode) || p.Barcode.Contains(barcode.Trim(), StringComparison.OrdinalIgnoreCase))
                && (categoryId is null || p.CategoryId == categoryId)).OrderBy(p => p.ProductId).ToArray());
    }

    [HttpGet("products/{barcode}")]
    public ActionResult<Product> FindProduct(string barcode)
    {
        lock (Gate)
        {
            var product = Products.FirstOrDefault(p => string.Equals(p.Barcode, barcode.Trim(), StringComparison.OrdinalIgnoreCase));
            return product is null ? NotFound("Không tìm thấy mã vạch thực hành.") : Ok(product);
        }
    }

    private static Product? MakeProduct(int id, ProductInput input)
    {
        var category = Categories.FirstOrDefault(c => c.CategoryId == input.CategoryId);
        if (category is null || string.IsNullOrWhiteSpace(input.Barcode) || string.IsNullOrWhiteSpace(input.ProductName)
            || input.Price < 0 || input.Price > 100000000 || input.StockQuantity < 0) return null;
        return new(id, input.Barcode.Trim(), input.ProductName.Trim(), input.Price, input.StockQuantity, category.CategoryId, category.CategoryName);
    }

    [HttpPost("products")]
    public ActionResult<Product> AddProduct(ProductInput input)
    {
        lock (Gate)
        {
            var product = MakeProduct(nextProductId, input);
            if (product is null || Products.Any(p => string.Equals(p.Barcode, product.Barcode, StringComparison.OrdinalIgnoreCase)))
                return BadRequest("Thông tin sản phẩm không hợp lệ hoặc trùng mã vạch.");
            nextProductId++;
            Products.Add(product);
            return Ok(product);
        }
    }

    [HttpPut("products/{id:int}")]
    public ActionResult<Product> UpdateProduct(int id, ProductInput input)
    {
        lock (Gate)
        {
            var index = Products.FindIndex(p => p.ProductId == id);
            if (index < 0) return NotFound();
            var product = MakeProduct(id, input);
            if (product is null || Products.Any(p => p.ProductId != id && string.Equals(p.Barcode, product.Barcode, StringComparison.OrdinalIgnoreCase)))
                return BadRequest("Thông tin sản phẩm không hợp lệ hoặc trùng mã vạch.");
            Products[index] = product;
            return Ok(product);
        }
    }

    [HttpDelete("products/{id:int}")]
    public IActionResult DeleteProduct(int id)
    {
        lock (Gate)
        {
            var index = Products.FindIndex(p => p.ProductId == id);
            if (index < 0) return NotFound();
            Products.RemoveAt(index);
            return NoContent();
        }
    }

    [HttpGet("customers/{phone}")]
    public ActionResult<Customer> FindCustomer(string phone) =>
        phone == "0000000000" ? Ok(new Customer("Khách thực hành", "Chuẩn")) : NotFound();

    private static IReadOnlyList<OrderLine>? Calculate(OrderInput order)
    {
        if (order.Items is null || order.Items.Count == 0 || order.Items.Any(x => x is null || x.Quantity <= 0)) return null;
        var lines = new List<OrderLine>();
        foreach (var group in order.Items.GroupBy(x => x.ProductId))
        {
            var product = Products.FirstOrDefault(x => x.ProductId == group.Key);
            var quantity = group.Sum(x => (long)x.Quantity);
            if (product is null || quantity > product.StockQuantity) return null;
            lines.Add(new(product.ProductId, product.ProductName, (int)quantity, product.Price));
        }
        return lines;
    }

    [HttpPost("quote")]
    public ActionResult<Quote> GetQuote(OrderInput order)
    {
        lock (Gate)
        {
            var lines = Calculate(order);
            return lines is null ? BadRequest("Giỏ hàng không hợp lệ hoặc vượt tồn kho mẫu.")
                : Ok(new Quote(lines.Sum(x => x.UnitPrice * x.Quantity)));
        }
    }

    [HttpPost("orders")]
    public ActionResult<OrderRow> CreateOrder(OrderInput order)
    {
        lock (Gate)
        {
            var lines = Calculate(order);
            if (lines is null) return BadRequest("Giỏ hàng không hợp lệ hoặc vượt tồn kho mẫu.");
            var receipt = new OrderRow(nextOrderId++, DateTime.Now, lines.Sum(x => x.UnitPrice * x.Quantity), lines);
            Orders.Add(receipt);
            return Ok(receipt);
        }
    }

    [HttpGet("orders")]
    public ActionResult<OrderRow[]> GetOrders()
    {
        lock (Gate) return Ok(Orders.OrderByDescending(x => x.OrderId).ToArray());
    }

    [HttpGet("reports")]
    public ActionResult<Revenue> GetReport([FromQuery] DateTime date)
    {
        lock (Gate)
        {
            var orders = Orders.Where(x => x.OrderDate.Date == date.Date).ToList();
            var best = orders.SelectMany(x => x.Items).GroupBy(x => new { x.ProductId, x.ProductName })
                .OrderByDescending(g => g.Sum(x => (long)x.Quantity)).ThenBy(g => g.Key.ProductId)
                .Select(g => g.Key.ProductName).FirstOrDefault();
            return Ok(new Revenue(orders.Count, orders.Sum(x => x.TotalAmount), best));
        }
    }

    [HttpGet("tables")]
    public IActionResult GetTables()
    {
        lock (Gate)
        {
            var details = Orders.SelectMany(o => o.Items.Select(i => new
            {
                o.OrderId, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice
            })).Select((line, index) => new
            {
                OrderDetailId = index + 1, line.OrderId, line.ProductId, line.ProductName, line.Quantity, line.UnitPrice
            }).ToArray();
            return Ok(new
            {
                Users = new[] { new { UserId = 1, FullName = "Nhân viên thực hành" } },
                Categories,
                Products,
                Customers = new[] { new { CustomerId = 1, FullName = "Khách thực hành", MembershipRank = "Chuẩn" } },
                Orders = Orders.Select(o => new { o.OrderId, o.OrderDate, o.UserId, o.CustomerId, o.TotalAmount }).ToArray(),
                OrderDetails = details
            });
        }
    }
}
