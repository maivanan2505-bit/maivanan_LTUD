namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly IPosBusiness business;
    private readonly List<CartLine> cart = new();
    private readonly DataGridView grid = BusinessUi.Grid();
    private readonly TextBox barcode = new() { PlaceholderText = "Nhập mã vạch rồi nhấn Enter", Dock = DockStyle.Top };
    private readonly TextBox phone = new() { PlaceholderText = "Số điện thoại khách hàng", Width = 230 };
    private readonly TextBox cash = new() { PlaceholderText = "Tiền khách đưa", Width = 230 };
    private readonly Label customer = new() { Text = "Khách vãng lai", AutoSize = true };
    private readonly Label total = new() { Text = "0 đ", AutoSize = true, Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.DarkGreen };
    private readonly Label change = new() { Text = "0 đ", AutoSize = true };
    private bool checkingOut;

    public FormPOS(IPosBusiness business)
    {
        this.business = business;
        Text = "Bán hàng POS";
        BusinessUi.Setup(this);
        KeyPreview = true;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };
        var cartActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50 };
        var increase = BusinessUi.Button("+ 1", Color.SeaGreen);
        var decrease = BusinessUi.Button("− 1", Color.SteelBlue);
        var remove = BusinessUi.Button("Bỏ dòng", Color.Firebrick);
        cartActions.Controls.AddRange([increase, decrease, remove]);
        left.Controls.Add(grid); left.Controls.Add(barcode); left.Controls.Add(cartActions);
        grid.AutoGenerateColumns = false;
        foreach (var (property, heading) in new[]
        {
            (nameof(CartLine.ProductId), "Mã SP"), (nameof(CartLine.ProductName), "Tên sản phẩm"),
            (nameof(CartLine.UnitPrice), "Đơn giá"), (nameof(CartLine.Quantity), "SL"),
            (nameof(CartLine.TotalPrice), "Thành tiền")
        })
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = property, DataPropertyName = property, HeaderText = heading });
        increase.Click += (_, _) => {
            if (grid.CurrentRow?.DataBoundItem is not CartLine line) return;
            if (line.Quantity >= line.MaxQuantity) { MessageBox.Show(this, "Không đủ tồn kho."); return; }
            line.Quantity++; RefreshCart();
        };
        decrease.Click += (_, _) => {
            if (grid.CurrentRow?.DataBoundItem is not CartLine line) return;
            if (line.Quantity > 1) line.Quantity--; else cart.Remove(line);
            RefreshCart();
        };
        remove.Click += (_, _) => {
            if (grid.CurrentRow?.DataBoundItem is CartLine line) { cart.Remove(line); RefreshCart(); }
        };
        layout.Controls.Add(left, 0, 0);
        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
        var paymentInfo = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(12), BackColor = Color.White, AutoScroll = true };
        var lookup = BusinessUi.Button("Tra khách hàng", Color.SteelBlue);
        var checkout = BusinessUi.Button("THANH TOÁN (F9)", Color.DarkGreen);
        var clear = BusinessUi.Button("HỦY GIỎ HÀNG", Color.Firebrick);
        paymentInfo.Controls.AddRange([new Label { Text = "Khách hàng", AutoSize = true }, phone, lookup, customer,
            new Label { Text = "Tổng tiền", AutoSize = true, Margin = new Padding(3, 20, 3, 3) }, total,
            new Label { Text = "Tiền khách đưa", AutoSize = true }, cash, new Label { Text = "Tiền thừa", AutoSize = true }, change]);
        var paymentActions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
            Padding = new Padding(8), BackColor = Color.White };
        paymentActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        paymentActions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        foreach (var button in new[] { checkout, clear })
        {
            button.AutoSize = false;
            button.Dock = DockStyle.Fill;
            button.Cursor = Cursors.Hand;
            button.Enabled = true;
            button.UseVisualStyleBackColor = false;
        }
        paymentActions.Controls.Add(checkout, 0, 0);
        paymentActions.Controls.Add(clear, 0, 1);
        right.Controls.Add(paymentInfo, 0, 0);
        right.Controls.Add(paymentActions, 0, 1);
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
                if (line is null) cart.Add(new CartLine { ProductId = p.ProductId, ProductName = p.ProductName, UnitPrice = p.Price, Quantity = 1, MaxQuantity = p.StockQuantity });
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
            if (checkingOut) return;
            checkingOut = true;
            checkout.Enabled = false;
            try
            {
            if (cart.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
            if (!decimal.TryParse(cash.Text, out var received) || received < cart.Sum(x => x.TotalPrice))
                throw new InvalidOperationException("Tiền khách đưa chưa đủ.");
            var totalAmount = cart.Sum(x => x.TotalPrice);
            var customerPhone = phone.Text.Trim();
            if (customerPhone.Length > 0 && await business.FindCustomerAsync(customerPhone) is null)
                throw new InvalidOperationException("Không tìm thấy khách hàng. Kiểm tra số điện thoại hoặc để trống cho khách vãng lai.");
            var summary = string.Join(Environment.NewLine, cart.Select(x =>
                $"{x.ProductName} × {x.Quantity} = {x.TotalPrice:N0} đ"));
            var confirmation = $"Chi tiết hóa đơn:{Environment.NewLine}{summary}{Environment.NewLine}{Environment.NewLine}" +
                $"Khách hàng: {(customerPhone.Length == 0 ? "Khách vãng lai" : customerPhone)}{Environment.NewLine}" +
                $"Tổng tiền: {totalAmount:N0} đ{Environment.NewLine}Tiền khách đưa: {received:N0} đ{Environment.NewLine}" +
                $"Tiền thừa: {received - totalAmount:N0} đ{Environment.NewLine}{Environment.NewLine}" +
                "Xác nhận lưu hóa đơn và cập nhật tồn kho?";
            if (MessageBox.Show(this, confirmation, "Xác nhận hóa đơn", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
                await business.CheckoutAsync(new CheckoutInput(string.IsNullOrWhiteSpace(phone.Text) ? null : phone.Text.Trim(),
                    cart.Select(x => new CheckoutLine(x.ProductId, x.Quantity, x.UnitPrice)).ToList()));
            cart.Clear(); cash.Clear(); phone.Clear(); customer.Text = "Khách vãng lai"; RefreshCart();
            MessageBox.Show(this, "Đã lưu đơn hàng và cập nhật tồn kho.", "Happy Mart");
            }
            finally { checkingOut = false; if (!checkout.IsDisposed) checkout.Enabled = true; }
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
        public int MaxQuantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
