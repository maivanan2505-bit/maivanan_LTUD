namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly IHappyMartBusiness business;
    private readonly List<CartLine> cart = new();
    private readonly DataGridView grid = BusinessUi.Grid();
    private readonly TextBox barcode = new() { PlaceholderText = "Quét mã vạch rồi nhấn Enter", Dock = DockStyle.Top };
    private readonly TextBox phone = new() { PlaceholderText = "Số điện thoại khách hàng", Width = 230 };
    private readonly TextBox cash = new() { PlaceholderText = "Tiền khách đưa", Width = 230 };
    private readonly Label customer = new() { Text = "Khách vãng lai", AutoSize = true };
    private readonly Label total = new() { Text = "0 đ", AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.DarkGreen };
    private readonly Label change = new() { Text = "0 đ", AutoSize = true };

    public FormPOS(IHappyMartBusiness business)
    {
        this.business = business;
        Text = "Bán hàng POS";
        BusinessUi.Setup(this);
        KeyPreview = true;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        left.Controls.Add(grid); left.Controls.Add(barcode);
        layout.Controls.Add(left, 0, 0);
        var right = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12), BackColor = Color.White, AutoScroll = true };
        var lookup = BusinessUi.Button("Tra khách hàng", Color.SteelBlue);
        var checkout = BusinessUi.Button("THANH TOÁN (F9)", Color.DarkGreen);
        var clear = BusinessUi.Button("HỦY GIỎ HÀNG", Color.Firebrick);
        right.Controls.AddRange([new Label { Text = "Khách hàng", AutoSize = true }, phone, lookup, customer,
            new Label { Text = "Tổng tiền", AutoSize = true, Margin = new Padding(3, 20, 3, 3) }, total,
            new Label { Text = "Tiền khách đưa", AutoSize = true }, cash, new Label { Text = "Tiền thừa", AutoSize = true }, change, checkout, clear]);
        layout.Controls.Add(right, 1, 0);
        Controls.Add(layout);
        barcode.KeyDown += async (_, e) => {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await BusinessUi.RunAsync(this, async () => {
                var code = barcode.Text.Trim();
                if (code.Length == 0) return;
                var p = await business.FindProductAsync(code) ?? throw new InvalidOperationException("Không tìm thấy sản phẩm.");
                var line = cart.FirstOrDefault(x => x.ProductId == p.ProductId);
                if ((line?.Quantity ?? 0) >= p.StockQuantity) throw new InvalidOperationException("Không đủ tồn kho.");
                if (line is null) cart.Add(new CartLine { ProductId = p.ProductId, ProductName = p.ProductName, UnitPrice = p.Price, Quantity = 1 });
                else line.Quantity++;
                barcode.Clear(); RefreshCart();
            });
        };
        lookup.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var result = await business.FindCustomerAsync(phone.Text.Trim());
            customer.Text = result is null ? "Không tìm thấy khách hàng" : $"{result.FullName} | {result.MembershipRank}";
        });
        cash.TextChanged += (_, _) => CalculateChange();
        clear.Click += (_, _) => { cart.Clear(); RefreshCart(); };
        async Task Pay() => await BusinessUi.RunAsync(this, async () => {
            if (cart.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
            if (!decimal.TryParse(cash.Text, out var received) || received < cart.Sum(x => x.TotalPrice))
                throw new InvalidOperationException("Tiền khách đưa chưa đủ.");
            await business.CheckoutAsync(new CheckoutInput(string.IsNullOrWhiteSpace(phone.Text) ? null : phone.Text.Trim(),
                cart.Select(x => new CheckoutLine(x.ProductId, x.Quantity, x.UnitPrice)).ToList()));
            cart.Clear(); cash.Clear(); phone.Clear(); customer.Text = "Khách vãng lai"; RefreshCart();
            MessageBox.Show(this, "Thanh toán thành công.", "Happy Mart");
        });
        checkout.Click += async (_, _) => await Pay();
        KeyDown += async (_, e) => { if (e.KeyCode == Keys.F9) { e.SuppressKeyPress = true; await Pay(); } };
        RefreshCart();
    }

    private void RefreshCart()
    {
        grid.DataSource = null;
        grid.DataSource = cart.ToList();
        total.Text = $"{cart.Sum(x => x.TotalPrice):N0} đ";
        CalculateChange();
    }

    private void CalculateChange()
    {
        var amount = decimal.TryParse(cash.Text, out var received) ? received - cart.Sum(x => x.TotalPrice) : 0;
        change.Text = amount < 0 ? "Chưa đủ tiền" : $"{amount:N0} đ";
        change.ForeColor = amount < 0 ? Color.Firebrick : Color.Black;
    }

    private sealed class CartLine
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
