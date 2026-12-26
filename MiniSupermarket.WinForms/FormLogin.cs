using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms {
    public class FormLogin : Form {
        private static readonly HttpClient _client = new HttpClient {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };
        private readonly TextBox txtUser = new();
        private readonly TextBox txtPass = new();
        private readonly Button btnLogin = new();
        private bool loginInProgress;

        public FormLogin() { InitializeComponent(); }

        private void InitializeComponent() {
            Text = "Đăng nhập hệ thống siêu thị mini";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(420, 250);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), ColumnCount = 2, RowCount = 4 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.Controls.Add(new Label { Text = "ĐĂNG NHẬP", Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
            layout.SetColumnSpan(layout.GetControlFromPosition(0, 0)!, 2);
            layout.Controls.Add(new Label { Text = "Tài khoản", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            txtUser.Name = "txtUser"; txtUser.Dock = DockStyle.Fill; txtUser.PlaceholderText = "admin01, cashier01 hoặc ware01";
            layout.Controls.Add(txtUser, 1, 1);
            layout.Controls.Add(new Label { Text = "Mật khẩu", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            txtPass.Name = "txtPass"; txtPass.Dock = DockStyle.Fill; txtPass.UseSystemPasswordChar = true;
            layout.Controls.Add(txtPass, 1, 2);
            btnLogin.Name = "btnLogin"; btnLogin.Text = "Đăng nhập hệ thống"; btnLogin.Dock = DockStyle.Fill; btnLogin.Height = 40;
            btnLogin.Click += btnLogin_Click;
            layout.Controls.Add(btnLogin, 1, 3);
            Controls.Add(layout);
            AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object? sender, EventArgs e) {
            if (loginInProgress) return;
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            loginInProgress = true;
            btnLogin.Enabled = false;
            txtUser.ReadOnly = true;
            txtPass.ReadOnly = true;
            var shellOpened = false;
            try {
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);
                if (response.IsSuccessStatusCode) {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);
                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = (doc.RootElement.GetProperty("role").GetString() ?? string.Empty).Trim() switch {
                        var r when r.Equals("Admin", StringComparison.OrdinalIgnoreCase) => "Admin",
                        var r when r.Equals("Cashier", StringComparison.OrdinalIgnoreCase) => "Cashier",
                        var r when r.Equals("Warehouse", StringComparison.OrdinalIgnoreCase) => "Warehouse",
                        _ => string.Empty
                    };
                    if (SessionManager.CurrentRole.Length == 0 || SessionManager.JwtToken.Length == 0)
                        throw new InvalidOperationException("API trả về phiên đăng nhập không hợp lệ.");
                    SessionManager.CurrentUsername = doc.RootElement.GetProperty("username").GetString() ?? username;
                    var roleName = SessionManager.CurrentRole switch { "Admin" => "Quản trị viên", "Cashier" => "Thu ngân", "Warehouse" => "Thủ kho", _ => "Chưa cấp quyền" };
                    MessageBox.Show($"Đăng nhập thành công với quyền: {roleName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    var mainForm = new FormMainShell();
                    btnLogin.Enabled = false;
                    txtUser.ReadOnly = true;
                    txtPass.ReadOnly = true;
                    btnLogin.Text = "Đã đăng nhập";
                    mainForm.FormClosed += (_, _) => {
                        SessionManager.Clear();
                        loginInProgress = false;
                        txtPass.Clear();
                        btnLogin.Enabled = true;
                        txtUser.ReadOnly = false;
                        txtPass.ReadOnly = false;
                        btnLogin.Text = "Đăng nhập hệ thống";
                        Show();
                        Activate();
                    };
                    mainForm.Show();
                    shellOpened = true;
                    Hide();
                } else {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } finally {
                if (!shellOpened) {
                    SessionManager.Clear();
                    loginInProgress = false;
                    btnLogin.Enabled = true;
                    txtUser.ReadOnly = false;
                    txtPass.ReadOnly = false;
                    btnLogin.Text = "Đăng nhập hệ thống";
                }
            }
        }
    }
}
