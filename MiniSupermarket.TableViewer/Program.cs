using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.TableViewer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new TableViewerForm());
    }
}

internal sealed class TableViewerForm : Form
{
    private static readonly Dictionary<string, string> TableHeadings = new()
    {
        ["Users"] = "Nhân viên", ["Categories"] = "Nhóm hàng", ["Products"] = "Sản phẩm",
        ["Customers"] = "Khách hàng", ["Orders"] = "Đơn hàng", ["OrderDetails"] = "Chi tiết đơn hàng"
    };
    private static readonly Dictionary<string, string> ColumnHeadings = new()
    {
        ["UserId"] = "Mã nhân viên", ["EmployeeCode"] = "Mã nhân viên", ["FullName"] = "Họ và tên",
        ["Position"] = "Chức vụ", ["CategoryId"] = "Mã nhóm hàng", ["CategoryName"] = "Tên nhóm hàng",
        ["Description"] = "Mô tả", ["ProductId"] = "Mã sản phẩm", ["Barcode"] = "Mã vạch",
        ["ProductName"] = "Tên sản phẩm", ["Price"] = "Đơn giá", ["StockQuantity"] = "Tồn kho",
        ["CustomerId"] = "Mã khách hàng", ["CustomerName"] = "Tên khách hàng", ["PhoneNumber"] = "Số điện thoại",
        ["Address"] = "Địa chỉ", ["RewardPoints"] = "Điểm tích lũy", ["MembershipRank"] = "Hạng thành viên",
        ["OrderId"] = "Mã đơn hàng", ["OrderDate"] = "Ngày lập", ["TotalAmount"] = "Tổng tiền",
        ["OrderDetailId"] = "Mã chi tiết", ["Quantity"] = "Số lượng", ["UnitPrice"] = "Đơn giá"
    };
    private readonly TableLayoutPanel tablesLayout = new()
    {
        Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(8)
    };
    private readonly Dictionary<string, DataGridView> grids = new();
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(12, 9, 0, 0) };
    private readonly Button refresh = new() { Text = "Tải lại dữ liệu", AutoSize = true };
    private readonly Dictionary<string, string> queries = new()
    {
        ["Users"] = "SELECT UserId, EmployeeCode, FullName, Position FROM dbo.Users ORDER BY UserId",
        ["Categories"] = "SELECT CategoryId, CategoryName, Description FROM dbo.Categories ORDER BY CategoryId",
        ["Products"] = "SELECT ProductId, Barcode, ProductName, Price, StockQuantity, CategoryId FROM dbo.Products ORDER BY ProductId",
        ["Customers"] = "SELECT CustomerId, CustomerName, PhoneNumber, Address, RewardPoints, MembershipRank FROM dbo.Customers ORDER BY CustomerId",
        ["Orders"] = "SELECT OrderId, OrderDate, UserId, CustomerId, TotalAmount FROM dbo.Orders ORDER BY OrderId",
        ["OrderDetails"] = "SELECT OrderDetailId, OrderId, ProductId, Quantity, UnitPrice FROM dbo.OrderDetails ORDER BY OrderDetailId"
    };

    public TableViewerForm()
    {
        Text = "Happy Mart | Xem 6 bảng SQL Server";
        Size = new Size(1400, 900);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
        toolbar.Controls.Add(refresh);
        toolbar.Controls.Add(status);
        for (var column = 0; column < 2; column++)
            tablesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (var row = 0; row < 3; row++)
            tablesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 3));
        var index = 0;
        foreach (var name in queries.Keys)
        {
            var section = new Panel { Dock = DockStyle.Fill, Padding = new Padding(4) };
            var heading = new Label
            {
                Text = TableHeadings[name], Dock = DockStyle.Top, Height = 27,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, RowHeadersVisible = false
            };
            grid.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewColumn column in grid.Columns)
                    if (ColumnHeadings.TryGetValue(column.DataPropertyName, out var headingText))
                        column.HeaderText = headingText;
            };
            grids.Add(name, grid);
            section.Controls.Add(grid);
            section.Controls.Add(heading);
            tablesLayout.Controls.Add(section, index % 2, index / 2);
            index++;
        }
        Controls.Add(tablesLayout);
        Controls.Add(toolbar);
        refresh.Click += async (_, _) => await LoadTables();
        Shown += async (_, _) => await LoadTables();
    }

    private static string FindSettings()
    {
        foreach (var start in new[] { Environment.CurrentDirectory, AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                var path = Path.Combine(dir.FullName, "MiniSupermarket.API", "appsettings.json");
                if (File.Exists(path)) return path;
            }
        }
        throw new FileNotFoundException("Không tìm thấy MiniSupermarket.API/appsettings.json trong thư mục dự án.");
    }

    private async Task LoadTables()
    {
        refresh.Enabled = false;
        status.Text = "Đang tải...";
        try
        {
            using var settings = JsonDocument.Parse(await File.ReadAllTextAsync(FindSettings()));
            var connectionString = settings.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection").GetString();
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            var results = new Dictionary<string, DataTable>();
            foreach (var (name, sql) in queries)
            {
                using var command = new SqlCommand(sql, connection);
                using var adapter = new SqlDataAdapter(command);
                var table = new DataTable(name);
                await Task.Run(() => adapter.Fill(table));
                results[name] = table;
            }
            foreach (var (name, table) in results)
                grids[name].DataSource = table;
            status.Text = $"Đã tải 6 bảng lúc {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            status.Text = "Không tải được dữ liệu";
            MessageBox.Show(this, ex.Message, "Lỗi đọc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { refresh.Enabled = true; }
    }
}
