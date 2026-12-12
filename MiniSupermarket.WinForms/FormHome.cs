namespace MiniSupermarket.WinForms;

public sealed class FormHome : Form
{
    public FormHome()
    {
        Text = "Trang chủ | MiniSupermarket";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 480);
        Size = new Size(900, 560);
        BackColor = Color.FromArgb(246, 248, 251);
        Font = new Font("Segoe UI", 10F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(36),
            ColumnCount = 1,
            RowCount = 2,
            BackColor = BackColor
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Text = $"TRANG CHỦ\nXin chào! Chọn chức năng cần mở.  Quyền: {SessionManager.CurrentRole}",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 91)
        };

        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackColor
        };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cards.Controls.Add(CreateCard(
            "NHÓM HÀNG",
            "Quản lý danh mục hàng hóa: xem, thêm, cập nhật, tìm kiếm và xóa nhóm hàng.",
            Color.FromArgb(37, 112, 184), () => new FormCategoryManagement().Show(this)), 0, 0);
        cards.Controls.Add(CreateCard(
            "KHÁCH HÀNG",
            "Quản lý thông tin khách hàng, điểm thưởng và hạng thành viên.",
            Color.FromArgb(95, 83, 160), () => new FormCustomerManagement().Show(this)), 1, 0);

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(cards, 0, 1);
        Controls.Add(root);
    }

    private static Panel CreateCard(string heading, string description, Color accent, Action open)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10),
            Padding = new Padding(24),
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };

        var content = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

        var title = new Label
        {
            Text = heading,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = accent,
            Cursor = Cursors.Hand
        };
        var details = new Label
        {
            Text = description,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            Font = new Font("Segoe UI", 11F),
            ForeColor = Color.FromArgb(66, 78, 96),
            Cursor = Cursors.Hand
        };
        var button = new Button
        {
            Text = $"Mở {heading.ToLowerInvariant()}",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => open();
        content.Controls.Add(title, 0, 0);
        content.Controls.Add(details, 0, 1);
        content.Controls.Add(button, 0, 2);
        card.Controls.Add(content);
        card.Click += (_, _) => open();
        title.Click += (_, _) => open();
        details.Click += (_, _) => open();
        return card;
    }
}
