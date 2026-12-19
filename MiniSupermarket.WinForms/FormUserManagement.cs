using System.Drawing;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormUserManagement : Form
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AllowUserToAddRows = false, BackgroundColor = Color.White
    };
    private readonly TextBox username = new() { PlaceholderText = "Tên đăng nhập", Width = 150 };
    private readonly TextBox fullName = new() { PlaceholderText = "Họ tên nhân viên", Width = 190 };
    private readonly TextBox password = new() { PlaceholderText = "Mật khẩu / mật khẩu mới", Width = 180, UseSystemPasswordChar = true };
    private readonly ComboBox role = new() { Width = 125, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label status = new() { AutoSize = true, ForeColor = Color.DimGray, Padding = new Padding(8) };
    private int? selectedUserId;

    public FormUserManagement()
    {
        Text = "Quản trị tài khoản An Lạc"; BackColor = Color.FromArgb(246, 247, 249); Padding = new Padding(18);
        role.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" }); role.SelectedIndex = 1;
        var heading = new Label { Text = "QUẢN TRỊ TÀI KHOẢN & PHÂN QUYỀN", Font = new Font("Segoe UI", 17, FontStyle.Bold), Dock = DockStyle.Top, Height = 48 };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
        var refresh = MakeButton("Tải danh sách"); refresh.Click += async (_, _) => await LoadUsers();
        toolbar.Controls.Add(refresh); toolbar.Controls.Add(status);
        var editor = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 100, Padding = new Padding(0, 10, 0, 0), WrapContents = true };
        var add = MakeButton("Tạo tài khoản"); add.Click += async (_, _) => await CreateUser();
        var reset = MakeButton("Đặt lại mật khẩu"); reset.Click += async (_, _) => await ResetPassword();
        var toggle = MakeButton("Khóa / Mở khóa"); toggle.Click += async (_, _) => await ToggleStatus();
        editor.Controls.AddRange(new Control[] { username, fullName, password, role, add, reset, toggle });
        grid.SelectionChanged += (_, _) => SelectGridUser();
        Controls.Add(grid); Controls.Add(editor); Controls.Add(toolbar); Controls.Add(heading);
        Load += async (_, _) => await LoadUsers();
    }

    private static Button MakeButton(string text) => new() { Text = text, AutoSize = true, Height = 32, Margin = new Padding(4), BackColor = Color.FromArgb(41, 100, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

    private HttpRequestMessage Request(HttpMethod method, string path, object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        if (body != null) request.Content = JsonContent.Create(body);
        return request;
    }

    private async Task LoadUsers()
    {
        try
        {
            using var response = await ApiClientService.Client.SendAsync(Request(HttpMethod.Get, "users"));
            await EnsureResponse(response);
            grid.DataSource = await response.Content.ReadFromJsonAsync<List<UserRow>>() ?? new();
            status.Text = $"{grid.Rows.Count} tài khoản";
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task CreateUser()
    {
        if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(fullName.Text) || string.IsNullOrWhiteSpace(password.Text))
        { MessageBox.Show("Nhập tên đăng nhập, họ tên và mật khẩu.", "An Lạc"); return; }
        try
        {
            using var response = await ApiClientService.Client.SendAsync(Request(HttpMethod.Post, "users", new { Username = username.Text.Trim(), FullName = fullName.Text.Trim(), Password = password.Text, Role = role.Text }));
            await EnsureResponse(response); ClearInputs(); await LoadUsers();
            MessageBox.Show("Đã tạo tài khoản.", "An Lạc", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ResetPassword()
    {
        if (!selectedUserId.HasValue) { MessageBox.Show("Chọn tài khoản cần đặt lại mật khẩu.", "An Lạc"); return; }
        if (string.IsNullOrWhiteSpace(password.Text)) { MessageBox.Show("Nhập mật khẩu mới vào ô mật khẩu.", "An Lạc"); return; }
        try
        {
            using var response = await ApiClientService.Client.SendAsync(Request(HttpMethod.Put, $"users/{selectedUserId}/password", new { NewPassword = password.Text }));
            await EnsureResponse(response); password.Clear(); MessageBox.Show("Đã đặt lại mật khẩu.", "An Lạc");
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ToggleStatus()
    {
        if (!selectedUserId.HasValue) { MessageBox.Show("Chọn tài khoản cần khóa hoặc mở khóa.", "An Lạc"); return; }
        var current = grid.CurrentRow?.Cells[nameof(UserRow.IsActive)].Value is bool active && active;
        var action = current ? "khóa" : "mở khóa";
        if (MessageBox.Show($"Bạn muốn {action} tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            using var response = await ApiClientService.Client.SendAsync(Request(HttpMethod.Patch, $"users/{selectedUserId}/status"));
            await EnsureResponse(response); await LoadUsers();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SelectGridUser()
    {
        if (grid.CurrentRow?.DataBoundItem is not UserRow user) return;
        selectedUserId = user.UserId; username.Text = user.Username; fullName.Text = user.FullName;
        role.SelectedItem = user.Role; password.Clear();
    }

    private void ClearInputs() { username.Clear(); fullName.Clear(); password.Clear(); role.SelectedIndex = 1; selectedUserId = null; }

    private static async Task EnsureResponse(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var detail = await response.Content.ReadAsStringAsync();
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) throw new InvalidOperationException("Phiên đăng nhập hết hạn. Hãy đăng nhập lại.");
        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden) throw new InvalidOperationException("Chỉ Admin được quản trị tài khoản.");
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(detail) ? $"API trả về {(int)response.StatusCode}." : detail);
    }

    private static void ShowError(Exception ex) => MessageBox.Show(ex.Message, "Không thể thực hiện thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private sealed class UserRow
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
