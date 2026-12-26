using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms;

public class FormCustomerManagement : Form
{
    // Cùng địa chỉ API với form quản lý nhóm hàng.
    private HttpClient GetAuthenticatedClient()
    {
        var client = new HttpClient { BaseAddress = new Uri("https://localhost:7123/api/") };
        if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return client;
    }

    private readonly DataGridView dgvCustomers = new();
    private readonly TextBox txtCustomerId = new();
    private readonly TextBox txtCustomerName = new();
    private readonly TextBox txtPhoneNumber = new();
    private readonly TextBox txtAddress = new();
    private readonly TextBox txtRewardPoints = new();
    private readonly TextBox txtKeyword = new();
    private readonly ComboBox cboMembershipRank = new();
    private readonly Button btnLoad = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnSearch = new();
    private readonly Button btnOpenCategories = new();
    public FormCustomerManagement(bool embedded = false)
    {
        InitializeComponent();
        btnOpenCategories.Visible = !embedded;
        Activated += FormCustomerManagement_Activated;
        if (embedded)
            Shown += async (_, _) => await LoadCustomersAsync();
    }

    private void InitializeComponent()
    {
        Text = "Quản lý khách hàng | MiniSupermarket";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1050, 680);
        Size = new Size(1280, 800);
        BackColor = Color.FromArgb(246, 248, 251);
        Font = new Font("Segoe UI", 9.5F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22),
            ColumnCount = 1,
            RowCount = 4,
            BackColor = BackColor
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

        var heading = new Label
        {
            Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT\nTìm theo tên hoặc số điện thoại; số điện thoại phải duy nhất.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 91),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var fields = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 5, 0, 5),
            AutoScroll = true
        };
        txtCustomerId.ReadOnly = true;
        txtCustomerId.BackColor = Color.WhiteSmoke;
        txtCustomerName.PlaceholderText = "Họ tên";
        txtPhoneNumber.PlaceholderText = "Số điện thoại";
        txtAddress.PlaceholderText = "Địa chỉ";
        txtAddress.Multiline = true;
        txtAddress.Height = 52;
        txtRewardPoints.Text = "0";
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        cboMembershipRank.SelectedIndex = 0;
        fields.Controls.Add(CreateField("Mã khách hàng", txtCustomerId, 110));
        fields.Controls.Add(CreateField("Tên khách hàng", txtCustomerName, 205));
        fields.Controls.Add(CreateField("Số điện thoại", txtPhoneNumber, 150));
        fields.Controls.Add(CreateField("Địa chỉ", txtAddress, 260));
        fields.Controls.Add(CreateField("Điểm tích lũy", txtRewardPoints, 110));
        fields.Controls.Add(CreateField("Hạng thành viên", cboMembershipRank, 145));

        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.BackgroundColor = Color.White;
        dgvCustomers.BorderStyle = BorderStyle.None;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.MultiSelect = false;
        dgvCustomers.ReadOnly = true;
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.RowTemplate.Height = 34;
        dgvCustomers.ColumnHeadersHeight = 40;
        dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(231, 238, 247);
        dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(25, 55, 91);
        dgvCustomers.EnableHeadersVisualStyles = false;
        dgvCustomers.AutoGenerateColumns = false;
        foreach (var (property, headingText) in new[]
        {
            (nameof(CustomerDto.CustomerId), "Mã khách"),
            (nameof(CustomerDto.CustomerName), "Tên khách hàng"),
            (nameof(CustomerDto.PhoneNumber), "Số điện thoại"),
            (nameof(CustomerDto.Address), "Địa chỉ"),
            (nameof(CustomerDto.RewardPoints), "Điểm tích lũy"),
            (nameof(CustomerDto.MembershipRank), "Hạng thành viên")
        })
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, Name = property, HeaderText = headingText });
        dgvCustomers.Columns[nameof(CustomerDto.Address)].FillWeight = 250;
        dgvCustomers.Columns[nameof(CustomerDto.Address)].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        dgvCustomers.SelectionChanged += (_, _) =>
        {
            if (dgvCustomers.CurrentRow?.DataBoundItem is CustomerDto customer)
                ShowCustomer(customer);
        };

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 0),
            AutoScroll = true
        };
        ConfigureButton(btnLoad, "Tải lại", Color.FromArgb(77, 110, 148), 92);
        ConfigureButton(btnAdd, "Thêm mới", Color.FromArgb(27, 130, 95), 104);
        ConfigureButton(btnUpdate, "Cập nhật", Color.FromArgb(37, 112, 184), 104);
        ConfigureButton(btnDelete, "Xóa", Color.FromArgb(190, 69, 69), 82);
        ConfigureButton(btnOpenCategories, "Nhóm hàng", Color.FromArgb(95, 83, 160), 112);
        btnLoad.Click += btnLoad_Click;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnOpenCategories.Click += (_, _) => new FormCategoryManagement().Show(this);
        txtKeyword.PlaceholderText = "Tên hoặc số điện thoại";
        txtKeyword.Width = 220;
        txtKeyword.Margin = new Padding(24, 3, 7, 3);
        ConfigureButton(btnSearch, "Tìm kiếm", Color.FromArgb(49, 105, 171), 100);
        btnSearch.Click += btnSearch_Click;
        actions.Controls.AddRange([btnLoad, btnAdd, btnUpdate, btnDelete, btnOpenCategories, txtKeyword, btnSearch]);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(fields, 0, 1);
        layout.Controls.Add(dgvCustomers, 0, 2);
        layout.Controls.Add(actions, 0, 3);
        Controls.Add(layout);
    }

    private static Panel CreateField(string label, Control input, int width)
    {
        var panel = new Panel { Width = width, Height = 88, Margin = new Padding(0, 0, 11, 0) };
        var caption = new Label
        {
            Text = label,
            Dock = DockStyle.Top,
            Height = 25,
            ForeColor = Color.FromArgb(66, 78, 96),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        input.Dock = DockStyle.Top;
        input.Height = Math.Max(input.Height, 32);
        panel.Controls.Add(input);
        panel.Controls.Add(caption);
        return panel;
    }

    private static void ConfigureButton(Button button, string text, Color color, int width)
    {
        button.Text = text;
        button.Width = width;
        button.Height = 36;
        button.Margin = new Padding(0, 0, 8, 0);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
        button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
    }

    // Tự động tải danh sách khi form vừa mở.
    private async void FormCustomerManagement_Activated(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            btnDelete.Enabled = false;
            btnDelete.Text = "Xóa (Chỉ Admin)";
        }
        Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        await RunSafelyAsync(async () =>
        {
            using var client = GetAuthenticatedClient();
            dgvCustomers.DataSource = await client.GetFromJsonAsync<List<CustomerDto>>("customers") ?? [];
        });
    }

    private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerDto customer)
            ShowCustomer(customer);
    }

    private void ShowCustomer(CustomerDto customer)
    {
        txtCustomerId.Text = customer.CustomerId.ToString();
        txtCustomerName.Text = customer.CustomerName;
        txtPhoneNumber.Text = customer.PhoneNumber;
        txtAddress.Text = customer.Address ?? string.Empty;
        txtRewardPoints.Text = customer.RewardPoints.ToString();
        var rank = customer.MembershipRank;
        cboMembershipRank.SelectedItem = cboMembershipRank.Items.Contains(rank) ? rank : "Chuẩn";
    }

    private async void btnLoad_Click(object? sender, EventArgs e) => await LoadCustomersAsync();

    // POST /api/customers.
    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateCustomerInputs()) return;
        await RunSafelyAsync(async () =>
        {
            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = ReadPoints(),
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };
            using var client = GetAuthenticatedClient();
            using var response = await client.PostAsJsonAsync("customers", newCustomer);
            await EnsureSuccessAsync(response);
            MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadCustomersAsync();
            ClearInputs();
        });
    }

    // PUT /api/customers/{id}.
    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out var id))
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!ValidateCustomerInputs()) return;

        await RunSafelyAsync(async () =>
        {
            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = ReadPoints(),
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };
            using var client = GetAuthenticatedClient();
            using var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
            await EnsureSuccessAsync(response);
            MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadCustomersAsync();
            ClearInputs();
        });
    }

    // DELETE /api/customers/{id}.
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out var id))
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        await RunSafelyAsync(async () =>
        {
            using var client = GetAuthenticatedClient();
            using var response = await client.DeleteAsync($"customers/{id}");
            await EnsureSuccessAsync(response);
            MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadCustomersAsync();
            ClearInputs();
        });
    }

    // GET /api/customers/search?keyword=...
    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        var keyword = txtKeyword.Text.Trim();
        if (string.IsNullOrWhiteSpace(keyword))
        {
            await LoadCustomersAsync();
            return;
        }

        await RunSafelyAsync(async () =>
        {
            var encodedKeyword = Uri.EscapeDataString(keyword);
            using var client = GetAuthenticatedClient();
            dgvCustomers.DataSource = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={encodedKeyword}") ?? [];
        });
    }

    private bool ValidateCustomerInputs()
    {
        bool Warn(Control field, string message)
        {
            MessageBox.Show(this, message, "Kiểm tra thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
            if (field is TextBox box) box.SelectAll();
            return false;
        }

        var name = txtCustomerName.Text.Trim();
        if (name.Length < 2 || name.Length > 100)
            return Warn(txtCustomerName, "Nhập tên khách hàng từ 2 đến 100 ký tự.");
        if (!System.Text.RegularExpressions.Regex.IsMatch(txtPhoneNumber.Text.Trim(), @"^0[0-9]{9}$"))
            return Warn(txtPhoneNumber, "Nhập số điện thoại gồm 10 chữ số, bắt đầu bằng 0.");
        if (txtAddress.Text.Trim().Length > 200)
            return Warn(txtAddress, "Địa chỉ tối đa 200 ký tự.");
        if (!int.TryParse(txtRewardPoints.Text, out var points) || points < 0 || points > 1000000)
            return Warn(txtRewardPoints, "Điểm tích lũy phải là số nguyên từ 0 đến 1.000.000.");
        return true;
    }

    private int ReadPoints() => int.TryParse(txtRewardPoints.Text, out var points) ? points : 0;

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var detail = await response.Content.ReadAsStringAsync();
        try
        {
            using var json = System.Text.Json.JsonDocument.Parse(detail);
            if (json.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                var messages = errors.EnumerateObject()
                    .Where(p => p.Value.ValueKind == System.Text.Json.JsonValueKind.Array)
                    .SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString()))
                    .Where(m => !string.IsNullOrWhiteSpace(m)).ToArray();
                if (messages.Length > 0)
                    throw new InvalidOperationException(string.Join(Environment.NewLine, messages));
            }
        }
        catch (System.Text.Json.JsonException) { }
        throw new InvalidOperationException($"Máy chủ trả về {(int)response.StatusCode}: {detail}");
    }

    private async Task RunSafelyAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể hoàn thành thao tác. Hãy kiểm tra Web API đang chạy.\n\n{ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearInputs()
    {
        txtCustomerId.Clear();
        txtCustomerName.Clear();
        txtPhoneNumber.Clear();
        txtAddress.Clear();
        txtRewardPoints.Text = "0";
        cboMembershipRank.SelectedIndex = 0;
    }

    // DTO nhận dữ liệu JSON từ Web API.
    private sealed class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
