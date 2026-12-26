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
    private static readonly Dictionary<string, string> ColumnHeadings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ProductId"] = "Mã sản phẩm", ["Barcode"] = "Mã vạch", ["ProductName"] = "Tên sản phẩm",
        ["Price"] = "Đơn giá", ["StockQuantity"] = "Tồn kho", ["CategoryId"] = "Mã nhóm hàng",
        ["CategoryName"] = "Tên nhóm hàng", ["Description"] = "Mô tả", ["CustomerId"] = "Mã khách hàng",
        ["CustomerName"] = "Tên khách hàng", ["PhoneNumber"] = "Số điện thoại", ["Address"] = "Địa chỉ",
        ["RewardPoints"] = "Điểm tích lũy", ["MembershipRank"] = "Hạng thành viên",
        ["UserId"] = "Mã nhân viên", ["EmployeeCode"] = "Mã nhân viên", ["FullName"] = "Họ và tên",
        ["Position"] = "Chức vụ", ["OrderId"] = "Mã đơn hàng", ["OrderDetailId"] = "Mã chi tiết",
        ["OrderDate"] = "Ngày lập", ["EmployeeName"] = "Nhân viên", ["Quantity"] = "Số lượng",
        ["UnitPrice"] = "Đơn giá", ["TotalAmount"] = "Tổng tiền", ["TotalPrice"] = "Thành tiền",
        ["TotalOrders"] = "Tổng số hóa đơn", ["TotalRevenue"] = "Tổng doanh thu", ["BestSeller"] = "Bán chạy nhất",
        ["Username"] = "Tên đăng nhập", ["Role"] = "Vai trò", ["IsActive"] = "Đang hoạt động"
    };

    public static Button Button(string text, Color color)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 38, MinimumSize = new Size(95, 38), FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White, Margin = new Padding(4) };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            BackgroundColor = Color.White, RowHeadersVisible = false
        };
        grid.ColumnAdded += (_, e) =>
        {
            var key = string.IsNullOrEmpty(e.Column.DataPropertyName) ? e.Column.Name : e.Column.DataPropertyName;
            if (ColumnHeadings.TryGetValue(key, out var heading)) e.Column.HeaderText = heading;
        };
        grid.DataBindingComplete += (_, _) =>
        {
            foreach (DataGridViewColumn column in grid.Columns)
                if (ColumnHeadings.TryGetValue(column.DataPropertyName, out var heading)) column.HeaderText = heading;
        };
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "Role") return;
            if (e.Value is string role)
            {
                e.Value = role switch { "Admin" => "Quản trị viên", "Cashier" => "Thu ngân", "Warehouse" => "Thủ kho", _ => role };
                e.FormattingApplied = true;
            }
        };
        return grid;
    }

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
