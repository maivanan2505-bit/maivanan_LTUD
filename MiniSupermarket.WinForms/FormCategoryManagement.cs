using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace MiniSupermarket.WinForms;

public class FormCategoryManagement : Form
{
    // Cổng HTTPS này khớp với MiniSupermarket.API/Properties/launchSettings.json.
    private HttpClient GetAuthenticatedClient()
    {
        var client = new HttpClient { BaseAddress = new Uri("https://localhost:7123/api/") };
        if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return client;
    }

    private readonly DataGridView dgvCategories = new();
    private readonly TextBox txtId = new();
    private readonly TextBox txtCategoryName = new();
    private readonly TextBox txtDescription = new();
    private readonly TextBox txtKeyword = new();
    private readonly Button btnLoad = new();
    private readonly Button btnAdd = new();
    private readonly Button btnUpdate = new();
    private readonly Button btnDelete = new();
    private readonly Button btnSearch = new();
    private readonly Button btnOpenCustomers = new();
    public FormCategoryManagement(bool embedded = false)
    {
        InitializeComponent();
        btnOpenCustomers.Visible = !embedded;
        Activated += FormCategoryManagement_Activated;
        if (embedded)
            Shown += async (_, _) => await LoadDataAsync();
    }

    private void InitializeComponent()
    {
        Text = "Quản lý nhóm hàng | MiniSupermarket";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 620);
        Size = new Size(1180, 760);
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
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

        var heading = new Label
        {
            Text = "QUẢN LÝ NHÓM HÀNG\nTạo, cập nhật, tìm kiếm và xóa danh mục qua Web API.",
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
            Padding = new Padding(0, 5, 0, 5)
        };
        txtId.ReadOnly = true;
        txtId.BackColor = Color.WhiteSmoke;
        txtCategoryName.PlaceholderText = "Tên nhóm hàng";
        txtDescription.PlaceholderText = "Mô tả";
        txtDescription.Multiline = true;
        txtDescription.Height = 52;
        txtDescription.ScrollBars = ScrollBars.Vertical;
        fields.Controls.Add(CreateField("Mã nhóm hàng", txtId, 115));
        fields.Controls.Add(CreateField("Tên nhóm hàng", txtCategoryName, 300));
        fields.Controls.Add(CreateField("Mô tả", txtDescription, 470));

        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.BorderStyle = BorderStyle.None;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.MultiSelect = false;
        dgvCategories.ReadOnly = true;
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.RowTemplate.Height = 34;
        dgvCategories.ColumnHeadersHeight = 40;
        dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(231, 238, 247);
        dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(25, 55, 91);
        dgvCategories.EnableHeadersVisualStyles = false;
        dgvCategories.AutoGenerateColumns = false;
        foreach (var (property, headingText) in new[]
        {
            (nameof(CategoryDto.CategoryId), "Mã nhóm hàng"),
            (nameof(CategoryDto.CategoryName), "Tên nhóm hàng"),
            (nameof(CategoryDto.Description), "Mô tả")
        })
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, Name = property, HeaderText = headingText });
        dgvCategories.CellClick += dgvCategories_CellClick;

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 8, 0, 0)
        };
        ConfigureButton(btnLoad, "Tải lại", Color.FromArgb(77, 110, 148), 92);
        ConfigureButton(btnAdd, "Thêm mới", Color.FromArgb(27, 130, 95), 104);
        ConfigureButton(btnUpdate, "Cập nhật", Color.FromArgb(37, 112, 184), 104);
        ConfigureButton(btnDelete, "Xóa", Color.FromArgb(190, 69, 69), 82);
        ConfigureButton(btnOpenCustomers, "Khách hàng", Color.FromArgb(95, 83, 160), 112);
        btnLoad.Click += btnLoad_Click;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnOpenCustomers.Click += (_, _) => new FormCustomerManagement().Show(this);
        txtKeyword.PlaceholderText = "Tìm theo tên nhóm hàng";
        txtKeyword.Width = 225;
        txtKeyword.Margin = new Padding(28, 3, 7, 3);
        btnSearch.Text = "Tìm kiếm";
        ConfigureButton(btnSearch, "Tìm kiếm", Color.FromArgb(49, 105, 171), 100);
        btnSearch.Click += btnSearch_Click;
        actions.Controls.AddRange([btnLoad, btnAdd, btnUpdate, btnDelete, btnOpenCustomers, txtKeyword, btnSearch]);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(fields, 0, 1);
        layout.Controls.Add(dgvCategories, 0, 2);
        layout.Controls.Add(actions, 0, 3);
        Controls.Add(layout);
    }

    private static Panel CreateField(string label, Control input, int width)
    {
        var panel = new Panel { Width = width, Height = 84, Margin = new Padding(0, 0, 14, 0) };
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
    private async void FormCategoryManagement_Activated(object? sender, EventArgs e)
    {
        var isAdmin = SessionManager.CurrentRole == "Admin";
        btnUpdate.Enabled = isAdmin;
        btnDelete.Enabled = isAdmin;
        if (!isAdmin)
        {
            btnUpdate.Text = "Sửa (Chỉ Admin)";
            btnDelete.Text = "Xóa (Chỉ Admin)";
        }
        Text = $"Quản lý nhóm hàng | MiniSupermarket - Quyền: {SessionManager.CurrentRole}";
        await LoadDataAsync();
    }

    // Gọi GET và hiển thị danh mục lên DataGridView.
    private async Task LoadDataAsync()
    {
        await RunSafelyAsync(async () =>
        {
            using var client = GetAuthenticatedClient();
            dgvCategories.DataSource = await client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];
        });
    }

    private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvCategories.Rows[e.RowIndex];
        txtId.Text = row.Cells[nameof(CategoryDto.CategoryId)].Value?.ToString() ?? string.Empty;
        txtCategoryName.Text = row.Cells[nameof(CategoryDto.CategoryName)].Value?.ToString() ?? string.Empty;
        txtDescription.Text = row.Cells[nameof(CategoryDto.Description)].Value?.ToString() ?? string.Empty;
    }

    private async void btnLoad_Click(object? sender, EventArgs e) => await LoadDataAsync();

    // POST /api/categories.
    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        await RunSafelyAsync(async () =>
        {
            var newCategory = new { CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim() };
            using var client = GetAuthenticatedClient();
            using var response = await client.PostAsJsonAsync("categories", newCategory);
            await EnsureSuccessAsync(response);
            MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync();
            ClearInputs();
        });
    }

    // PUT /api/categories/{id}.
    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out var id))
        {
            MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await RunSafelyAsync(async () =>
        {
            var updateCategory = new { CategoryId = id, CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim() };
            using var client = GetAuthenticatedClient();
            using var response = await client.PutAsJsonAsync($"categories/{id}", updateCategory);
            await EnsureSuccessAsync(response);
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync();
            ClearInputs();
        });
    }

    // DELETE /api/categories/{id}.
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out var id))
        {
            MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        await RunSafelyAsync(async () =>
        {
            using var client = GetAuthenticatedClient();
            using var response = await client.DeleteAsync($"categories/{id}");
            await EnsureSuccessAsync(response);
            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDataAsync();
            ClearInputs();
        });
    }

    // GET /api/categories/search?keyword=...
    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        var keyword = txtKeyword.Text.Trim();
        if (string.IsNullOrWhiteSpace(keyword))
        {
            await LoadDataAsync();
            return;
        }

        await RunSafelyAsync(async () =>
        {
            var encodedKeyword = Uri.EscapeDataString(keyword);
            using var client = GetAuthenticatedClient();
            dgvCategories.DataSource = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={encodedKeyword}") ?? [];
        });
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var detail = await response.Content.ReadAsStringAsync();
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
        txtId.Clear();
        txtCategoryName.Clear();
        txtDescription.Clear();
    }

    // DTO nhận dữ liệu JSON từ Web API.
    private sealed class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
