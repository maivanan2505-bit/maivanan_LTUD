namespace MiniSupermarket.WinForms;

internal sealed class FormPracticeOrders : Form
{
    private readonly PosPracticeClient client;
    private readonly DataGridView orders = BusinessUi.Grid();
    private readonly DataGridView lines = BusinessUi.Grid();

    public FormPracticeOrders(PosPracticeClient client)
    {
        this.client = client;
        Text = "Đơn hàng thực hành";
        BusinessUi.Setup(this);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var reload = BusinessUi.Button("Tải đơn hàng", Color.SteelBlue);
        reload.Click += async (_, _) => await LoadOrders();
        layout.Controls.Add(reload, 0, 0);
        layout.Controls.Add(orders, 0, 1);
        layout.Controls.Add(lines, 0, 2);
        orders.AutoGenerateColumns = false;
        foreach (var (property, heading) in new[]
        {
            (nameof(PracticeOrderRow.OrderId), "Mã đơn"),
            (nameof(PracticeOrderRow.OrderDate), "Ngày lập"),
            (nameof(PracticeOrderRow.TotalAmount), "Tổng tiền")
        })
            orders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = heading });
        orders.SelectionChanged += (_, _) => {
            lines.DataSource = (orders.CurrentRow?.DataBoundItem as PracticeOrderRow)?.Details.ToList();
        };
        Controls.Add(layout);
        Shown += async (_, _) => await LoadOrders();
    }

    private async Task LoadOrders() => await BusinessUi.RunAsync(this, async () =>
        orders.DataSource = (await client.GetOrdersAsync()).ToList());
}
