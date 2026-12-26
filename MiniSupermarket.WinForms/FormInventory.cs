namespace MiniSupermarket.WinForms;

internal sealed class FormInventory : Form
{
    private readonly PosPracticeClient client;
    private readonly DataGridView grid = BusinessUi.Grid();
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 1000000, Width = 110 };
    private readonly CheckBox lowStock = new() { Text = "Chỉ tồn dưới 10", AutoSize = true };
    private List<ProductRow> products = [];

    public FormInventory(PosPracticeClient client)
    {
        this.client = client;
        Text = "Quản lý kho hàng";
        BusinessUi.Setup(this);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        var refresh = BusinessUi.Button("Tải lại tồn kho", Color.SteelBlue);
        var receive = BusinessUi.Button("Nhập thêm hàng", Color.SeaGreen);
        receive.Enabled = SessionManager.CurrentRole == "Admin";
        toolbar.Controls.AddRange([refresh, lowStock, new Label { Text = "Số lượng nhập", AutoSize = true }, quantity, receive]);
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        Controls.Add(layout);
        refresh.Click += async (_, _) => await LoadStock();
        lowStock.CheckedChanged += (_, _) => Bind();
        receive.Click += async (_, _) => await BusinessUi.RunAsync(this, async () =>
        {
            if (grid.CurrentRow?.DataBoundItem is not ProductRow product)
                throw new InvalidOperationException("Chọn sản phẩm cần nhập kho.");
            var amount = (int)quantity.Value;
            if (MessageBox.Show(this, $"Nhập thêm {amount} {product.ProductName} vào tồn kho?",
                    "Xác nhận nhập kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await client.ReceiveStockAsync(product.ProductId, amount);
            await LoadStock();
        });
        Shown += async (_, _) => await LoadStock();
    }

    private async Task LoadStock() => await BusinessUi.RunAsync(this, async () =>
    {
        products = (await client.GetProductsAsync(null, null)).ToList();
        Bind();
    });

    private void Bind() => grid.DataSource = products.Where(p => !lowStock.Checked || p.StockQuantity < 10).ToList();
}
