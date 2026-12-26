namespace MiniSupermarket.WinForms;

internal sealed class FormPracticeOrders : Form
{
    private readonly PosPracticeClient client;
    private readonly DataGridView orders = BusinessUi.Grid();
    private readonly DataGridView lines = BusinessUi.Grid();
    private readonly Label summary = new() { Dock = DockStyle.Fill, Padding = new Padding(8), TextAlign = ContentAlignment.MiddleLeft };

    public FormPracticeOrders(PosPracticeClient client)
    {
        this.client = client;
        Text = "Danh sách và chi tiết đơn hàng";
        BusinessUi.Setup(this);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var reload = BusinessUi.Button("Tải đơn hàng", Color.SteelBlue);
        toolbar.Controls.Add(reload);
        toolbar.Controls.Add(new Label { Text = "Chọn một đơn để xem các mặt hàng", AutoSize = true, Margin = new Padding(10, 12, 0, 0) });
        reload.Click += async (_, _) => await LoadOrders();
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(orders, 0, 1);
        layout.Controls.Add(summary, 0, 2);
        layout.Controls.Add(lines, 0, 3);

        orders.AutoGenerateColumns = false;
        orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        foreach (var (property, heading, format) in new[]
        {
            (nameof(PracticeOrderRow.OrderId), "Mã đơn", ""),
            (nameof(PracticeOrderRow.OrderDate), "Thời gian", "dd/MM/yyyy HH:mm"),
            (nameof(PracticeOrderRow.EmployeeCode), "Mã nhân viên", ""),
            (nameof(PracticeOrderRow.EmployeeName), "Nhân viên", ""),
            (nameof(PracticeOrderRow.CustomerId), "Mã khách", ""),
            (nameof(PracticeOrderRow.CustomerName), "Khách hàng", ""),
            (nameof(PracticeOrderRow.TotalAmount), "Tổng tiền", "N0")
        })
            orders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = heading,
                DefaultCellStyle = new DataGridViewCellStyle { Format = format } });
        lines.AutoGenerateColumns = false;
        lines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (var (property, heading, format) in new[]
        {
            (nameof(PracticeOrderLine.OrderDetailId), "Mã chi tiết", ""),
            (nameof(PracticeOrderLine.ProductId), "Mã sản phẩm", ""),
            (nameof(PracticeOrderLine.ProductName), "Tên sản phẩm", ""),
            (nameof(PracticeOrderLine.Quantity), "Số lượng", ""),
            (nameof(PracticeOrderLine.UnitPrice), "Đơn giá", "N0"),
            (nameof(PracticeOrderLine.TotalPrice), "Thành tiền", "N0")
        })
            lines.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = heading,
                DefaultCellStyle = new DataGridViewCellStyle { Format = format } });
        void ShowDetails()
        {
            if (orders.CurrentRow?.DataBoundItem is not PracticeOrderRow order)
            {
                summary.Text = "Chưa chọn đơn hàng.";
                lines.DataSource = null;
                return;
            }
            lines.DataSource = order.Details?.ToList() ?? [];
            summary.Text = $"CHI TIẾT ĐƠN #{order.OrderId}  |  {order.CustomerName ?? "Khách vãng lai"}" + Environment.NewLine +
                $"Điện thoại: {order.CustomerPhone ?? "Không có"}  |  Địa chỉ: {order.CustomerAddress ?? "Không có"}" + Environment.NewLine +
                $"Nhân viên: {order.EmployeeName ?? "Không có"}  |  Tổng đơn: {order.TotalAmount:N0} đ";
        }
        orders.SelectionChanged += (_, _) => ShowDetails();
        Controls.Add(layout);
        Shown += async (_, _) => { await LoadOrders(); ShowDetails(); };
    }

    private async Task LoadOrders() => await BusinessUi.RunAsync(this, async () =>
        orders.DataSource = (await client.GetOrdersAsync()).ToList());
}
