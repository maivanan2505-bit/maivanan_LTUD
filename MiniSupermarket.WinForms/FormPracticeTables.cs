using System.Data;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormPracticeTables : Form
{
    private readonly PosPracticeClient client;
    private readonly Dictionary<string, DataGridView> grids = new();
    private static readonly (string Name, string[] Columns)[] Tables =
    [
        ("Users", ["userId", "fullName"]),
        ("Categories", ["categoryId", "categoryName"]),
        ("Products", ["productId", "barcode", "productName", "price", "stockQuantity", "categoryId"]),
        ("Customers", ["customerId", "fullName", "membershipRank"]),
        ("Orders", ["orderId", "orderDate", "userId", "customerId", "totalAmount"]),
        ("OrderDetails", ["orderDetailId", "orderId", "productId", "quantity", "unitPrice"])
    ];

    public FormPracticeTables(PosPracticeClient client)
    {
        this.client = client;
        Text = "Sáu bảng dữ liệu thực hành";
        BusinessUi.Setup(this);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var reload = BusinessUi.Button("Tải cả 6 bảng", Color.SteelBlue);
        reload.Click += async (_, _) => await LoadTables();
        root.Controls.Add(reload, 0, 0);
        var tiles = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        for (var i = 0; i < 2; i++) tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (var i = 0; i < 3; i++) tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        for (var i = 0; i < Tables.Length; i++)
        {
            var table = Tables[i];
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5), BackColor = Color.White };
            var title = new Label { Text = table.Name, Dock = DockStyle.Top, Height = 26, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            var grid = BusinessUi.Grid();
            grid.AutoGenerateColumns = false;
            foreach (var column in table.Columns)
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = column, HeaderText = column });
            grids[table.Name] = grid;
            panel.Controls.Add(grid);
            panel.Controls.Add(title);
            tiles.Controls.Add(panel, i % 2, i / 2);
        }
        root.Controls.Add(tiles, 0, 1);
        Controls.Add(root);
        Shown += async (_, _) => await LoadTables();
    }

    private async Task LoadTables() => await BusinessUi.RunAsync(this, async () =>
    {
        var data = await client.GetTablesAsync();
        foreach (var (name, columns) in Tables)
        {
            var key = char.ToLowerInvariant(name[0]) + name[1..];
            var grid = grids[name];
            grid.Rows.Clear();
            foreach (var item in data.GetProperty(key).EnumerateArray())
            {
                var values = columns.Select(c => item.TryGetProperty(c, out JsonElement value) ? value.ToString() : "").ToArray();
                grid.Rows.Add(values);
            }
        }
    });
}
