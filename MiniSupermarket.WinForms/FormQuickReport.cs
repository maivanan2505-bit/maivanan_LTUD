namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly IHappyMartBusiness business;
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short, Width = 150 };
    private readonly Label orders = new();
    private readonly Label revenue = new();
    private readonly Label best = new();

    public FormQuickReport(IHappyMartBusiness business, Action? openOrders = null)
    {
        this.business = business;
        Text = "Báo cáo doanh thu";
        BusinessUi.Setup(this);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var run = BusinessUi.Button("Xem báo cáo", Color.SteelBlue);
        toolbar.Controls.AddRange([new Label { Text = "Ngày báo cáo", AutoSize = true, Margin = new Padding(3, 10, 3, 3) }, date, run]);
        if (openOrders is not null)
        {
            var history = BusinessUi.Button("Xem đơn hàng", Color.SlateGray);
            history.Click += (_, _) => openOrders();
            toolbar.Controls.Add(history);
        }
        layout.Controls.Add(toolbar, 0, 0);
        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 160, ColumnCount = 3 };
        for (var i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        cards.Controls.Add(Card("Tổng số hóa đơn", orders, Color.FromArgb(37, 112, 184)), 0, 0);
        cards.Controls.Add(Card("Tổng doanh thu", revenue, Color.FromArgb(25, 125, 92)), 1, 0);
        cards.Controls.Add(Card("Mặt hàng bán chạy nhất", best, Color.FromArgb(95, 83, 160)), 2, 0);
        var body = new Panel { Dock = DockStyle.Fill };
        body.Controls.Add(cards); layout.Controls.Add(body, 0, 1); Controls.Add(layout);
        async Task LoadReport() => await BusinessUi.RunAsync(this, async () => {
            var report = await business.GetRevenueAsync(date.Value.Date);
            orders.Text = report.TotalOrders.ToString("N0");
            revenue.Text = $"{report.TotalRevenue:N0} đ";
            best.Text = report.BestSeller ?? "Chưa có";
        });
        run.Click += async (_, _) => await LoadReport();
        Shown += async (_, _) => await LoadReport();
    }

    private static Panel Card(string heading, Label value, Color color)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(6), Padding = new Padding(14) };
        value.Text = "—"; value.Dock = DockStyle.Fill; value.ForeColor = Color.White;
        value.Font = new Font("Segoe UI", 17, FontStyle.Bold);
        var title = new Label { Text = heading, Dock = DockStyle.Top, Height = 30, ForeColor = Color.White };
        panel.Controls.Add(value); panel.Controls.Add(title);
        return panel;
    }
}
