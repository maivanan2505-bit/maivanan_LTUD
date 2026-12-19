using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class PosPracticeClient : IPosBusiness
{
    private static readonly HttpClient Client = new() { BaseAddress = new Uri("https://localhost:7123/api/pos-practice/") };
    private record QuoteResult(decimal TotalAmount);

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
    }
}
