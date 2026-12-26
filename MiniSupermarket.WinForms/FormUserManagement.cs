namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : Form
{
    private record RoleOption(string Value, string Label);

    public FormUserManagement(PosPracticeClient client)
    {
        Text = "Quản trị tài khoản";
        BusinessUi.Setup(this);
        var grid = BusinessUi.Grid();
        var username = new TextBox { Width = 150, PlaceholderText = "Tên đăng nhập" };
        var name = new TextBox { Width = 180, PlaceholderText = "Họ và tên" };
        var password = new TextBox { Width = 140, UseSystemPasswordChar = true, PlaceholderText = "Mật khẩu" };
        var role = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(RoleOption.Label), ValueMember = nameof(RoleOption.Value) };
        role.DataSource = new[] { new RoleOption("Admin", "Quản trị viên"), new RoleOption("Cashier", "Thu ngân"),
            new RoleOption("Warehouse", "Thủ kho") };
        role.SelectedIndex = 1;
        var add = BusinessUi.Button("Thêm tài khoản", Color.SeaGreen);
        var reset = BusinessUi.Button("Đặt lại mật khẩu", Color.SteelBlue);
        var toggle = BusinessUi.Button("Khóa / Mở khóa", Color.Firebrick);
        var refresh = BusinessUi.Button("Tải lại", Color.SlateGray);
        var fields = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50 };
        fields.Controls.AddRange([username, name, password, role]);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52 };
        actions.Controls.AddRange([add, reset, toggle, refresh]);
        Controls.Add(grid);
        Controls.Add(actions);
        Controls.Add(fields);
        async Task Load() => grid.DataSource = (await client.GetEmployeesAsync()).ToList();
        int Selected() => grid.CurrentRow?.DataBoundItem is EmployeeRow user ? user.UserId :
            throw new InvalidOperationException("Chọn tài khoản trong danh sách.");
        Shown += async (_, _) => await BusinessUi.RunAsync(this, Load);
        refresh.Click += async (_, _) => await BusinessUi.RunAsync(this, Load);
        add.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(name.Text) ||
                password.Text.Length < 6 || role.SelectedItem is not RoleOption r)
                throw new InvalidOperationException("Nhập tên đăng nhập, họ tên, vai trò và mật khẩu ít nhất 6 ký tự.");
            await client.CreateUserAsync(username.Text.Trim(), name.Text.Trim(), password.Text, r.Value);
            username.Clear(); name.Clear(); password.Clear();
            await Load();
            MessageBox.Show(this, "Đã tạo tài khoản.");
        });
        reset.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var id = Selected();
            if (password.Text.Length < 6) throw new InvalidOperationException("Nhập mật khẩu mới ít nhất 6 ký tự.");
            if (MessageBox.Show(this, "Đặt lại mật khẩu tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            await client.ResetPasswordAsync(id, password.Text);
            password.Clear();
            MessageBox.Show(this, "Đã đặt lại mật khẩu.");
        });
        toggle.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var id = Selected();
            if (MessageBox.Show(this, "Thay đổi trạng thái tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            await client.ToggleUserAsync(id);
            await Load();
        });
    }
}
