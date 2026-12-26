namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelSidebar = new() { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48) };
    private readonly Panel panelTopHeader = new() { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
    private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
    private readonly Label lblTitle = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(24, 30, 48) };
    private readonly Button btnCategory = new();
    private readonly Button btnCustomer = new();
    private Form? activeForm;

    public FormMainShell()
    {
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini | Happy Mart";
        Size = new Size(1280, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        var logo = new Label
        {
            Text = "HAPPY MART POS",
            Dock = DockStyle.Top,
            Height = 72,
            Padding = new Padding(18, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White
        };
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        var logout = new Button { Text = "Đăng xuất", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(41, 100, 180) };
        logout.FlatAppearance.BorderSize = 0;
        logout.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Bạn muốn đóng bàn làm việc và quay lại đăng nhập?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        };
        footer.Controls.Add(logout);
        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        ConfigureButton(btnCategory, "Quản lý Danh mục");
        ConfigureButton(btnCustomer, "Quản lý Khách hàng");
        btnCategory.Click += (_, _) => OpenChildForm(new FormCategoryManagement(true), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        btnCustomer.Click += (_, _) => OpenChildForm(new FormCustomerManagement(true), "QUẢN LÝ KHÁCH HÀNG", btnCustomer);
        menu.Controls.Add(btnCategory);
        menu.Controls.Add(btnCustomer);
        var practice = new PosPracticeClient();
        AddMenuButton(menu, "Bán hàng (POS)", "BÁN HÀNG (API)", () => new FormPOS(practice));
        AddMenuButton(menu, "Quản lý Sản phẩm", "QUẢN LÝ SẢN PHẨM", () => new FormProductManagement(practice));
        AddMenuButton(menu, "Quản lý Kho hàng", "QUẢN LÝ KHO HÀNG", () => new FormInventory(practice));
        AddMenuButton(menu, "Đơn hàng", "ĐƠN HÀNG", () => new FormPracticeOrders(practice));
        AddMenuButton(menu, "Báo cáo Doanh thu", "BÁO CÁO DOANH THU", () => new FormQuickReport(practice));
        if (SessionManager.CurrentRole == "Admin")
            AddMenuButton(menu, "Danh sách Nhân viên", "DANH SÁCH NHÂN VIÊN", () => new FormEmployees(practice));
        panelSidebar.Controls.Add(menu);
        panelSidebar.Controls.Add(footer);
        panelSidebar.Controls.Add(logo);

        panelTopHeader.Padding = new Padding(18, 0, 12, 0);
        var roleName = SessionManager.CurrentRole switch
        {
            "Admin" => "Quản trị viên", "Cashier" => "Thu ngân", "Warehouse" => "Thủ kho", _ => SessionManager.CurrentRole
        };
        var info = new Label { Text = $"Vai trò: {roleName}", Dock = DockStyle.Right, Width = 230, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.DimGray };
        panelTopHeader.Controls.Add(lblTitle);
        panelTopHeader.Controls.Add(info);
        var workspace = new Panel { Dock = DockStyle.Fill };
        workspace.Controls.Add(panelMainContent);
        workspace.Controls.Add(panelTopHeader);
        Controls.Add(workspace);
        Controls.Add(panelSidebar);
        Shown += (_, _) => OpenChildForm(new FormCategoryManagement(true), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
    }

    private static void ConfigureButton(Button button, string text)
    {
        button.Text = text;
        button.Size = new Size(230, 45);
        button.Margin = Padding.Empty;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = Color.FromArgb(24, 30, 48);
        button.ForeColor = Color.White;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(18, 0, 0, 0);
        button.Cursor = Cursors.Hand;
    }

    private void AddMenuButton(FlowLayoutPanel menu, string text, string title, Func<Form> create)
    {
        var button = new Button();
        ConfigureButton(button, text);
        button.Click += (_, _) => OpenChildForm(create(), title, button);
        menu.Controls.Add(button);
    }

    private void OpenChildForm(Form childForm, string title, Button activeButton)
    {
        activeForm?.Close();
        activeForm?.Dispose();
        panelMainContent.Controls.Clear();
        foreach (var button in panelSidebar.Controls.OfType<FlowLayoutPanel>().SelectMany(menu => menu.Controls.OfType<Button>()))
            button.BackColor = Color.FromArgb(24, 30, 48);
        activeButton.BackColor = Color.FromArgb(41, 100, 180);
        activeForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.MinimumSize = Size.Empty;
        childForm.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(childForm);
        lblTitle.Text = title;
        childForm.Show();
    }
}
