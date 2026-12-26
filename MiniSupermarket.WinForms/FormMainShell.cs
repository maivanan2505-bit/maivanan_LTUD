namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelSidebar = new() { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48) };
    private readonly Panel panelTopHeader = new() { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
    private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
    private readonly Label lblTitle = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    private readonly FlowLayoutPanel menu = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
    private readonly PosPracticeClient api = new();
    private Form? activeForm;
    private Button? activeButton;

    public FormMainShell()
    {
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini | Happy Mart";
        Size = new Size(1280, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var logo = new Label { Text = "HAPPY MART POS", Dock = DockStyle.Top, Height = 72,
            Padding = new Padding(18, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.White };
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        var logout = new Button { Text = "Đăng xuất", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White, BackColor = Color.FromArgb(41, 100, 180) };
        logout.FlatAppearance.BorderSize = 0;
        logout.Click += (_, _) => {
            if (MessageBox.Show(this, "Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        };
        footer.Controls.Add(logout);
        panelSidebar.Controls.Add(menu);
        panelSidebar.Controls.Add(footer);
        panelSidebar.Controls.Add(logo);
        panelTopHeader.Padding = new Padding(18, 0, 12, 0);
        var roleName = SessionManager.CurrentRole switch {
            "Admin" => "Quản trị viên", "Cashier" => "Thu ngân", "Warehouse" => "Thủ kho", _ => "Chưa cấp quyền"
        };
        var info = new Label { Text = $"Nhân viên: {SessionManager.CurrentUsername} | {roleName}",
            Dock = DockStyle.Right, Width = 310, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.DimGray };
        panelTopHeader.Controls.Add(lblTitle);
        panelTopHeader.Controls.Add(info);
        var workspace = new Panel { Dock = DockStyle.Fill };
        workspace.Controls.Add(panelMainContent);
        workspace.Controls.Add(panelTopHeader);
        Controls.Add(workspace);
        Controls.Add(panelSidebar);

        var pos = AddMenu("Bán hàng (POS)", "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", ["Admin", "Cashier"], () => new FormPOS(api));
        var category = AddMenu("Quản lý Danh mục", "QUẢN LÝ DANH MỤC NHÓM HÀNG", ["Admin", "Warehouse"], () => new FormCategoryManagement(true));
        var product = AddMenu("Quản lý Sản phẩm", "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", ["Admin", "Warehouse"], () => new FormProductManagement(api));
        AddMenu("Danh sách sản phẩm", "DANH SÁCH SẢN PHẨM", ["Cashier"], () => new FormProductCatalog(api));
        AddMenu("Quản lý Khách hàng", "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", ["Admin", "Cashier"], () => new FormCustomerManagement(true));
        AddMenu("Đơn hàng", "DANH SÁCH ĐƠN HÀNG", ["Admin", "Cashier"], () => new FormPracticeOrders(api));
        Button? reports = null;
        reports = AddMenu("Báo cáo Doanh thu", "BÁO CÁO DOANH THU & HIỆU SUẤT", ["Admin"],
            () => new FormQuickReport(api, () => {
                if (SessionManager.CurrentRole == "Admin" && reports is not null)
                    OpenChildForm(new FormPracticeOrders(api), "ĐƠN HÀNG", reports);
            }));
        AddMenu("Quản trị Tài khoản", "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", ["Admin"], () => new FormUserManagement(api));
        ApplyRolePermissions();
        Shown += (_, _) => {
            var initial = SessionManager.CurrentRole switch { "Admin" => category, "Cashier" => pos, "Warehouse" => product, _ => null };
            if (initial is null) { MessageBox.Show(this, "Tài khoản chưa được cấp quyền hợp lệ."); Close(); }
            else initial.PerformClick();
        };
    }

    private Button AddMenu(string text, string title, string[] roles, Func<Form> create)
    {
        var button = new Button { Text = text, Size = new Size(230, 45), Margin = Padding.Empty,
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(24, 30, 48), ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18, 0, 0, 0), Cursor = Cursors.Hand, Tag = roles };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => {
            if (!roles.Contains(SessionManager.CurrentRole)) {
                MessageBox.Show(this, "Bạn không có quyền mở chức năng này.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(create(), title, button);
        };
        menu.Controls.Add(button);
        return button;
    }

    private void ApplyRolePermissions()
    {
        foreach (var button in menu.Controls.OfType<Button>())
            button.Visible = button.Tag is string[] roles && roles.Contains(SessionManager.CurrentRole);
    }

    private void OpenChildForm(Form child, string title, Button button)
    {
        activeForm?.Close();
        activeForm?.Dispose();
        panelMainContent.Controls.Clear();
        if (activeButton is not null) activeButton.BackColor = Color.FromArgb(24, 30, 48);
        button.BackColor = Color.FromArgb(41, 100, 180);
        activeButton = button;
        activeForm = child;
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.MinimumSize = Size.Empty;
        child.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(child);
        lblTitle.Text = title;
        child.Show();
    }
}
