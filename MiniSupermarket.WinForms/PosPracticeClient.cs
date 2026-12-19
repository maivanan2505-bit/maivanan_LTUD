using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public record PracticeOrderLine(int ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record PracticeOrderRow(int OrderId, DateTime OrderDate, decimal TotalAmount, IReadOnlyList<PracticeOrderLine> Items);

internal sealed class PosPracticeClient : IHappyMartBusiness
{
    private static readonly HttpClient Client = new() { BaseAddress = new Uri("https://localhost:7123/api/pos-practice/") };
    private record QuoteResult(decimal TotalAmount);

    public async Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync() =>
        await Client.GetFromJsonAsync<List<CategoryOption>>("categories") ?? [];

    public async Task<IReadOnlyList<ProductRow>> GetProductsAsync(string? barcode, int? categoryId) =>
        await Client.GetFromJsonAsync<List<ProductRow>>($"products?barcode={Uri.EscapeDataString(barcode ?? "")}&categoryId={categoryId}") ?? [];

    public async Task SaveProductAsync(int? id, ProductInput product)
    {
        using var response = id is int value
            ? await Client.PutAsJsonAsync($"products/{value}", product)
            : await Client.PostAsJsonAsync("products", product);
        await EnsureSuccess(response);
    }

    public async Task DeleteProductAsync(int id)
    {
        using var response = await Client.DeleteAsync($"products/{id}");
        await EnsureSuccess(response);
    }

    public async Task<RevenueSummary> GetRevenueAsync(DateTime date) =>
        await Client.GetFromJsonAsync<RevenueSummary>($"reports?date={date:yyyy-MM-dd}")
        ?? throw new InvalidOperationException("API không trả về báo cáo.");

    public async Task<IReadOnlyList<PracticeOrderRow>> GetOrdersAsync() =>
        await Client.GetFromJsonAsync<List<PracticeOrderRow>>("orders") ?? [];

    public async Task<JsonElement> GetTablesAsync() =>
        await Client.GetFromJsonAsync<JsonElement>("tables");

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
    }

    public async Task<ProductRow?> FindProductAsync(string barcode)
    {
        using var response = await Client.GetAsync($"products/{Uri.EscapeDataString(barcode)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductRow>();
    }

    public async Task<CustomerLookup?> FindCustomerAsync(string phone)
    {
        using var response = await Client.GetAsync($"customers/{Uri.EscapeDataString(phone)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerLookup>();
    }

    public async Task CheckoutAsync(CheckoutInput order)
    {
        using var response = await Client.PostAsJsonAsync("quote", new
        {
            Items = order.Items.Select(x => new { x.ProductId, x.Quantity })
        });
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
        var quote = await response.Content.ReadFromJsonAsync<QuoteResult>()
            ?? throw new InvalidOperationException("API không trả về hóa đơn.");
        if (quote.TotalAmount != order.Items.Sum(x => x.UnitPrice * x.Quantity))
            throw new InvalidOperationException("Tổng tiền đã thay đổi. Hãy quét lại sản phẩm.");
        using var saved = await Client.PostAsJsonAsync("orders", new
        {
            Items = order.Items.Select(x => new { x.ProductId, x.Quantity })
        });
        await EnsureSuccess(saved);
    }
}
