using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public record PracticeOrderLine(int OrderDetailId, int ProductId, string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal TotalPrice => Quantity * UnitPrice;
}
public record PracticeOrderRow(int OrderId, DateTime OrderDate, int UserId, string? EmployeeName,
    int? CustomerId, string? CustomerName, decimal TotalAmount, IReadOnlyList<PracticeOrderLine> Details,
    string? EmployeeCode, string? CustomerPhone, string? CustomerAddress);
public record EmployeeRow(int UserId, string EmployeeCode, string FullName, string Position, string? Username, string? Role, bool IsActive);

// Tất cả dữ liệu lấy từ API dùng EF Core và SQL Server.
internal sealed class PosPracticeClient : IHappyMartBusiness
{
    private static readonly HttpClient Client = new() { BaseAddress = new Uri("https://localhost:7123/api/") };

    private static async Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        if (body is not null) request.Content = JsonContent.Create(body);
        var response = await Client.SendAsync(request);
        if (!response.IsSuccessStatusCode && response.StatusCode != HttpStatusCode.NotFound)
        {
            var message = await response.Content.ReadAsStringAsync();
            response.Dispose();
            throw new InvalidOperationException($"API trả về lỗi: {message}");
        }
        return response;
    }

    private static async Task<T> Get<T>(string path)
    {
        using var response = await Send(HttpMethod.Get, path);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public async Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync() => await Get<List<CategoryOption>>("categories");
    public async Task<IReadOnlyList<ProductRow>> GetProductsAsync(string? barcode, int? categoryId) =>
        await Get<List<ProductRow>>($"products?barcode={Uri.EscapeDataString(barcode ?? "")}" +
            (categoryId.HasValue ? $"&categoryId={categoryId.Value}" : ""));

    public async Task SaveProductAsync(int? id, ProductInput product)
    {
        using var response = await Send(id.HasValue ? HttpMethod.Put : HttpMethod.Post,
            id.HasValue ? $"products/{id.Value}" : "products", product);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteProductAsync(int id)
    {
        using var response = await Send(HttpMethod.Delete, $"products/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task ReceiveStockAsync(int productId, int quantity)
    {
        using var response = await Send(HttpMethod.Post, $"products/{productId}/stock-receipts", new { quantity });
        response.EnsureSuccessStatusCode();
    }

    public async Task<RevenueSummary> GetRevenueAsync(DateTime date) =>
        await Get<RevenueSummary>($"orders/reports/daily?date={date:yyyy-MM-dd}");

    public async Task<IReadOnlyList<PracticeOrderRow>> GetOrdersAsync() => await Get<List<PracticeOrderRow>>("orders");
    public async Task<IReadOnlyList<EmployeeRow>> GetEmployeesAsync() => await Get<List<EmployeeRow>>("users");
    public async Task CreateUserAsync(string username, string fullName, string password, string role)
    {
        using var response = await Send(HttpMethod.Post, "users", new { username, fullName, password, role });
        response.EnsureSuccessStatusCode();
    }
    public async Task ResetPasswordAsync(int id, string password)
    {
        using var response = await Send(HttpMethod.Post, $"users/{id}/reset-password", new { password });
        response.EnsureSuccessStatusCode();
    }
    public async Task UpdateUserAsync(int id, string fullName, string role)
    {
        using var response = await Send(HttpMethod.Put, $"users/{id}", new { fullName, role });
        response.EnsureSuccessStatusCode();
    }
    public async Task ToggleUserAsync(int id)
    {
        using var response = await Send(HttpMethod.Patch, $"users/{id}/toggle-lock");
        response.EnsureSuccessStatusCode();
    }

    public async Task<ProductRow?> FindProductAsync(string barcode)
    {
        using var response = await Send(HttpMethod.Get, $"products/barcode/{Uri.EscapeDataString(barcode)}");
        return response.StatusCode == HttpStatusCode.NotFound ? null : await response.Content.ReadFromJsonAsync<ProductRow>();
    }

    public async Task<CustomerLookup?> FindCustomerAsync(string phone)
    {
        var customers = await Get<List<CustomerResult>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
        var customer = customers.FirstOrDefault(c => c.PhoneNumber == phone);
        return customer is null ? null : new CustomerLookup(customer.CustomerName, customer.MembershipRank);
    }

    private record CustomerResult(string CustomerName, string PhoneNumber, string? MembershipRank);

    public async Task CheckoutAsync(CheckoutInput order)
    {
        using var response = await Send(HttpMethod.Post, "orders", new
        {
            order.CustomerPhone,
            Items = order.Items.Select(x => new { x.ProductId, x.Quantity })
        });
        response.EnsureSuccessStatusCode();
    }
}
