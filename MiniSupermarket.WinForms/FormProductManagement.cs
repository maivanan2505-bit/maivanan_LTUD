namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly IHappyMartBusiness business;
    private readonly DataGridView grid = BusinessUi.Grid();
    private readonly TextBox search = new() { PlaceholderText = "Mã vạch", Width = 155 };
    private readonly ComboBox filter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
    private readonly TextBox barcode = new() { Width = 175 };
    private readonly TextBox name = new() { Width = 220 };
    private readonly NumericUpDown price = new() { Maximum = 100000000, ThousandsSeparator = true, Width = 140 };
    private readonly NumericUpDown stock = new() { Maximum = int.MaxValue, Width = 120 };
    private readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private int? selectedId;

    public FormProductManagement(IHappyMartBusiness business)
    {
        this.business = business;
        Text = "Quản lý sản phẩm và kho";
        BusinessUi.Setup(this);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var find = BusinessUi.Button("Tìm kiếm", Color.SteelBlue);
        find.Click += async (_, _) => await BusinessUi.RunAsync(this, LoadProducts);
        toolbar.Controls.AddRange([search, filter, find]);
        layout.Controls.Add(toolbar, 0, 0);
        layout.SetColumnSpan(toolbar, 2);
        layout.Controls.Add(grid, 0, 1);
        var details = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14), AutoScroll = true, BackColor = Color.White };
        var idLabel = new Label { Text = "Mã sản phẩm: Mới", AutoSize = true };
        foreach (var field in new (string, Control)[] { ("Mã vạch", barcode), ("Tên sản phẩm", name), ("Đơn giá", price), ("Tồn kho", stock), ("Nhóm hàng", category) })
        {
            details.Controls.Add(new Label { Text = field.Item1, AutoSize = true, Margin = new Padding(3, 12, 3, 3) });
            details.Controls.Add(field.Item2);
        }
        details.Controls.Add(idLabel);
        var actions = new FlowLayoutPanel { AutoSize = true, Width = 240 };
        var fresh = BusinessUi.Button("Mới", Color.SlateGray);
        var add = BusinessUi.Button("Thêm", Color.SeaGreen);
        var update = BusinessUi.Button("Cập nhật", Color.SteelBlue);
        var delete = BusinessUi.Button("Xóa", Color.Firebrick);
        var canManage = SessionManager.CurrentRole == "Admin";
        add.Enabled = update.Enabled = delete.Enabled = canManage;
        void Clear() { selectedId = null; idLabel.Text = "Mã sản phẩm: Mới"; barcode.Clear(); name.Clear(); price.Value = 0; stock.Value = 0; }
        fresh.Click += (_, _) => Clear();
        ProductInput Input()
        {
            if (string.IsNullOrWhiteSpace(barcode.Text) || string.IsNullOrWhiteSpace(name.Text) || category.SelectedItem is not CategoryOption c)
                throw new InvalidOperationException("Nhập mã vạch, tên và chọn nhóm hàng.");
            return new(barcode.Text.Trim(), name.Text.Trim(), price.Value, (int)stock.Value, c.CategoryId);
        }
        add.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => { await business.SaveProductAsync(null, Input()); await LoadProducts(); Clear(); });
        update.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => { if (selectedId is not int id) throw new InvalidOperationException("Chọn sản phẩm cần cập nhật."); await business.SaveProductAsync(id, Input()); await LoadProducts(); Clear(); });
        delete.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            if (selectedId is not int id) throw new InvalidOperationException("Chọn sản phẩm cần xóa.");
            if (MessageBox.Show(this, "Xác nhận xóa sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            await business.DeleteProductAsync(id); await LoadProducts(); Clear();
        });
        actions.Controls.AddRange([fresh, add, update, delete]);
        details.Controls.Add(actions);
        layout.Controls.Add(details, 1, 1);
        Controls.Add(layout);
        grid.SelectionChanged += (_, _) => {
            if (grid.CurrentRow?.DataBoundItem is not ProductRow p) return;
            selectedId = p.ProductId; idLabel.Text = $"Mã sản phẩm: {p.ProductId}";
            barcode.Text = p.Barcode; name.Text = p.ProductName;
            price.Value = Math.Clamp(p.Price, price.Minimum, price.Maximum);
            stock.Value = Math.Clamp(p.StockQuantity, (int)stock.Minimum, (int)stock.Maximum);
            category.SelectedValue = p.CategoryId;
        };
        Shown += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var categories = (await business.GetCategoriesAsync()).ToList();
            category.DisplayMember = nameof(CategoryOption.CategoryName); category.ValueMember = nameof(CategoryOption.CategoryId); category.DataSource = categories.ToList();
            filter.DisplayMember = nameof(CategoryOption.CategoryName); filter.ValueMember = nameof(CategoryOption.CategoryId);
            filter.DataSource = new[] { new CategoryOption(0, "Tất cả nhóm") }.Concat(categories).ToList();
            await LoadProducts();
        });
    }

    private async Task LoadProducts()
    {
        var id = (filter.SelectedItem as CategoryOption)?.CategoryId;
        grid.DataSource = (await business.GetProductsAsync(search.Text.Trim(), id > 0 ? id : null)).ToList();
    }
}
