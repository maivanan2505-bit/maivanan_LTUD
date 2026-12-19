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
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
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
        Size = new Size(1150, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
        toolbar.Controls.Add(refresh);
        toolbar.Controls.Add(status);
        foreach (var name in queries.Keys)
        {
            var page = new TabPage(name);
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                BackgroundColor = Color.White, RowHeadersVisible = false
            };
            grids.Add(name, grid);
            page.Controls.Add(grid);
            tabs.TabPages.Add(page);
        }
        Controls.Add(tabs);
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
