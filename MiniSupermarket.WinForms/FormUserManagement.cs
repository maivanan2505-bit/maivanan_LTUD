namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : Form
{
    public FormUserManagement(PosPracticeClient client)
    {
        Text = "Quản trị tài khoản";
        BusinessUi.Setup(this);
        var grid = BusinessUi.Grid();
        var username = new TextBox { Width = 155 };
        var name = new TextBox { Width = 190 };
        var password = new TextBox { Width = 150, UseSystemPasswordChar = true };
        var role = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        role.Items.AddRange(["Quản trị viên", "Thu ngân", "Thủ kho"]);
        role.SelectedIndex = 1;
        string[] roles = ["Admin", "Cashier", "Warehouse"];
        int? selectedId = null;
        string? selectedUsername = null;
        var fields = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 72, WrapContents = false, AutoScroll = true };
        foreach (var (caption, control) in new (string, Control)[] {
            ("Tên đăng nhập", username), ("Họ và tên", name), ("Mật khẩu", password), ("Vai trò", role) })
        {
            var field = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Width = control.Width + 12, Height = 60, Margin = new Padding(3) };
            field.Controls.Add(new Label { Text = caption, AutoSize = true });
            field.Controls.Add(control);
            fields.Controls.Add(field);
        }
        var fresh = BusinessUi.Button("Mới", Color.SlateGray);
        var add = BusinessUi.Button("Thêm tài khoản", Color.SeaGreen);
        var update = BusinessUi.Button("Cập nhật", Color.SteelBlue);
        var reset = BusinessUi.Button("Đặt lại mật khẩu", Color.SteelBlue);
        var toggle = BusinessUi.Button("Khóa / Mở khóa", Color.Firebrick);
        var refresh = BusinessUi.Button("Tải lại", Color.SlateGray);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, AutoScroll = true, WrapContents = false };
        actions.Controls.AddRange([fresh, add, update, reset, toggle, refresh]);
        Controls.Add(grid);
        Controls.Add(actions);
        Controls.Add(fields);

        void NewEntry()
        {
            grid.ClearSelection();
            selectedId = null; selectedUsername = null;
            username.ReadOnly = false; username.Clear(); name.Clear(); password.Clear(); role.SelectedIndex = 1;
            update.Enabled = reset.Enabled = toggle.Enabled = false;
            add.Enabled = true;
        }
        void SelectEntry()
        {
            if (grid.SelectedRows.Count == 0 || grid.CurrentRow?.DataBoundItem is not EmployeeRow user) return;
            selectedId = user.UserId; selectedUsername = user.Username;
            username.Text = user.Username ?? ""; username.ReadOnly = true;
            name.Text = user.FullName; password.Clear();
            role.SelectedIndex = Array.IndexOf(roles, user.Role);
            var own = string.Equals(user.Username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase);
            role.Enabled = !own;
            add.Enabled = false; update.Enabled = reset.Enabled = true; toggle.Enabled = !own;
        }
        async Task Load()
        {
            grid.DataSource = (await client.GetEmployeesAsync()).ToList();
            SelectEntry();
        }
        int Selected() => selectedId ?? throw new InvalidOperationException("Chọn tài khoản trong danh sách.");
        string SelectedRole() => role.SelectedIndex >= 0 ? roles[role.SelectedIndex] :
            throw new InvalidOperationException("Chọn vai trò.");
        grid.SelectionChanged += (_, _) => SelectEntry();
        fresh.Click += (_, _) => { NewEntry(); role.Enabled = true; username.Focus(); };
        Shown += async (_, _) => await BusinessUi.RunAsync(this, Load);
        refresh.Click += async (_, _) => await BusinessUi.RunAsync(this, Load);
        add.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(name.Text) || password.Text.Length < 6)
                throw new InvalidOperationException("Nhập tên đăng nhập, họ tên và mật khẩu ít nhất 6 ký tự.");
            await client.CreateUserAsync(username.Text.Trim(), name.Text.Trim(), password.Text, SelectedRole());
            await Load();
            MessageBox.Show(this, "Đã tạo tài khoản.");
        });
        update.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            if (string.IsNullOrWhiteSpace(name.Text)) throw new InvalidOperationException("Nhập họ tên.");
            await client.UpdateUserAsync(Selected(), name.Text.Trim(), SelectedRole());
            await Load();
            MessageBox.Show(this, "Đã cập nhật tài khoản.");
        });
        reset.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var id = Selected();
            if (password.Text.Length < 6) throw new InvalidOperationException("Nhập mật khẩu mới ít nhất 6 ký tự.");
            if (MessageBox.Show(this, "Đặt lại mật khẩu tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            await client.ResetPasswordAsync(id, password.Text);
            password.Clear();
            var own = string.Equals(selectedUsername, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase);
            MessageBox.Show(this, own ? "Đã đổi mật khẩu. Vui lòng đăng nhập lại." : "Đã đặt lại mật khẩu.");
            if (own) Parent?.FindForm()?.Close();
        });
        toggle.Click += async (_, _) => await BusinessUi.RunAsync(this, async () => {
            var id = Selected();
            if (MessageBox.Show(this, "Thay đổi trạng thái tài khoản đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            await client.ToggleUserAsync(id);
            await Load();
        });
        update.Enabled = reset.Enabled = toggle.Enabled = false;
    }
}
