namespace MiniSupermarket.WinForms;

// Chế độ xem bố cục không đọc hoặc ghi dữ liệu cửa hàng.
internal sealed class BusinessPreview : IHappyMartBusiness
{
    private static InvalidOperationException Unavailable() =>
        new("Màn hình đang ở chế độ xem trước, chưa kết nối API.");

    public Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync() =>
        Task.FromResult<IReadOnlyList<CategoryOption>>(Array.Empty<CategoryOption>());
    public Task<IReadOnlyList<ProductRow>> GetProductsAsync(string? barcode, int? categoryId) =>
        Task.FromResult<IReadOnlyList<ProductRow>>(Array.Empty<ProductRow>());
    public Task<ProductRow?> FindProductAsync(string barcode) => throw Unavailable();
    public Task SaveProductAsync(int? id, ProductInput product) => throw Unavailable();
    public Task DeleteProductAsync(int id) => throw Unavailable();
    public Task<CustomerLookup?> FindCustomerAsync(string phone) => throw Unavailable();
    public Task CheckoutAsync(CheckoutInput order) => throw Unavailable();
    public Task<RevenueSummary> GetRevenueAsync(DateTime date) => throw Unavailable();
}
