namespace MiniSupermarket.WinForms;

public record ProductRow(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId, string? CategoryName);
public record ProductInput(string Barcode, string ProductName, decimal Price, int StockQuantity, int CategoryId);
public record CategoryOption(int CategoryId, string CategoryName);
public record CheckoutLine(int ProductId, int Quantity, decimal UnitPrice);
public record CheckoutInput(string? CustomerPhone, IReadOnlyList<CheckoutLine> Items);
public record CustomerLookup(string FullName, string? MembershipRank);
public record RevenueSummary(int TotalOrders, decimal TotalRevenue, string? BestSeller);

public interface IPosBusiness
{
    Task<ProductRow?> FindProductAsync(string barcode);
    Task<CustomerLookup?> FindCustomerAsync(string phone);
    Task CheckoutAsync(CheckoutInput order);
}

public interface IHappyMartBusiness : IPosBusiness
{
    Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync();
    Task<IReadOnlyList<ProductRow>> GetProductsAsync(string? barcode, int? categoryId);
    Task SaveProductAsync(int? id, ProductInput product);
    Task DeleteProductAsync(int id);
    Task<RevenueSummary> GetRevenueAsync(DateTime date);
}

internal static class BusinessUi
{
    public static Button Button(string text, Color color)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 38, MinimumSize = new Size(95, 38), FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Margin = new Padding(4) };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    public static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, AutoGenerateColumns = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        BackgroundColor = Color.White, RowHeadersVisible = false
    };

    public static async Task RunAsync(Form form, Func<Task> action)
    {
        try { form.UseWaitCursor = true; await action(); }
        catch (Exception ex) { MessageBox.Show(form, ex.Message, "Không thể hoàn thành", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        finally { form.UseWaitCursor = false; }
    }

    public static void Setup(Form form)
    {
        form.BackColor = Color.FromArgb(244, 245, 247);
        form.Font = new Font("Segoe UI", 10);
        form.Padding = new Padding(16);
    }
}
