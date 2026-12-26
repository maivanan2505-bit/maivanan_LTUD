namespace MiniSupermarket.WinForms;

internal sealed class FormProductCatalog : Form
{
    private readonly DataGridView grid = BusinessUi.Grid();
    private readonly TextBox search = new() { Width = 240, PlaceholderText = "Tìm tên hoặc mã vạch" };
    private List<ProductRow> products = [];

    public FormProductCatalog(IHappyMartBusiness business)
    {
        Text = "Danh sách sản phẩm";
        BusinessUi.Setup(this);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52 };
        var find = BusinessUi.Button("Tìm kiếm", Color.SteelBlue);
        var refresh = BusinessUi.Button("Tải lại", Color.SlateGray);
        toolbar.Controls.AddRange([search, find, refresh]);
        Controls.Add(grid);
        Controls.Add(toolbar);
        void Filter()
        {
            var keyword = search.Text.Trim();
            grid.DataSource = products.Where(p => p.ProductName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase) ||
                p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        async Task Load() => await BusinessUi.RunAsync(this, async () => {
            products = (await business.GetProductsAsync(null, null)).ToList();
            Filter();
        });
        find.Click += (_, _) => Filter();
        search.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Filter(); } };
        refresh.Click += async (_, _) => await Load();
        Shown += async (_, _) => await Load();
    }
}
