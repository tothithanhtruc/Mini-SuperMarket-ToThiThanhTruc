using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new();
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtPassword = new();
        private readonly ComboBox cboRole = new();
        private readonly Button btnRefresh = new();
        private readonly Button btnAddUser = new();
        private readonly Button btnResetPassword = new();
        private readonly Button btnToggleLock = new();
        private readonly Label lblStatus = new();

        private int? _selectedUserId;

        public FormUserManagement()
        {
            InitializeLayout();
            SetupUserGrid();

            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            Load += FormUserManagement_Load;
        }

        private void InitializeLayout()
        {
            Text = "Quản trị Tài khoản & Phân quyền";
            BackColor = Color.FromArgb(244, 245, 247);
            Padding = new Padding(12);
            Font = new Font("Segoe UI", 10f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            Controls.Add(root);

            // Thanh tiêu đề trên
            var topCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, 0, 10)
            };
            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            btnRefresh.Text = "Tải danh sách";
            btnRefresh.Size = new Size(125, 32);
            btnRefresh.BackColor = Color.FromArgb(41, 100, 180);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += async (_, _) => await LoadUsersAsync();
            topBar.Controls.Add(btnRefresh);

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Margin = new Padding(14, 7, 0, 0);
            topBar.Controls.Add(lblStatus);

            topCard.Controls.Add(topBar);
            root.Controls.Add(topCard, 0, 0);

            // Vùng chia đôi: Bảng tài khoản (68%) + Biểu mẫu thao tác (32%)
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.Controls.Add(split, 0, 1);

            var gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 8, 0)
            };
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.FixedSingle;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 30;
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvUsers.SelectionChanged += (_, _) => SelectGridUser();
            dgvUsers.CellFormatting += dgvUsers_CellFormatting;
            gridCard.Controls.Add(dgvUsers);
            split.Controls.Add(gridCard, 0, 0);

            var editorCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(8, 0, 0, 0)
            };
            split.Controls.Add(editorCard, 1, 0);

            var formLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 11
            };
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); // Title
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Username label
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Username input
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // FullName label
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // FullName input
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Password label
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); // Password input
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); // Role label
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); // Role combo
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Spacer
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134)); // Buttons
            editorCard.Controls.Add(formLayout);

            formLayout.Controls.Add(new Label
            {
                Text = "THÔNG TIN TÀI KHOẢN",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill
            }, 0, 0);

            txtUsername.Dock = DockStyle.Fill;
            txtUsername.PlaceholderText = "Ví dụ: cashier10";
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.PlaceholderText = "Họ và tên nhân viên";
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PlaceholderText = "Mật khẩu / mật khẩu mới";
            cboRole.Dock = DockStyle.Fill;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            formLayout.Controls.Add(MakeFieldLabel("Tên đăng nhập:"), 0, 1);
            formLayout.Controls.Add(txtUsername, 0, 2);
            formLayout.Controls.Add(MakeFieldLabel("Họ và tên:"), 0, 3);
            formLayout.Controls.Add(txtFullName, 0, 4);
            formLayout.Controls.Add(MakeFieldLabel("Mật khẩu:"), 0, 5);
            formLayout.Controls.Add(txtPassword, 0, 6);
            formLayout.Controls.Add(MakeFieldLabel("Vai trò phân quyền:"), 0, 7);
            formLayout.Controls.Add(cboRole, 0, 8);

            var buttonStack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            buttonStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            buttonStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
            buttonStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34f));

            StyleActionButton(btnAddUser, "Tạo tài khoản mới", Color.FromArgb(21, 128, 61));
            StyleActionButton(btnResetPassword, "Đặt lại mật khẩu", Color.FromArgb(41, 100, 180));
            StyleActionButton(btnToggleLock, "Khóa / Mở khóa tài khoản", Color.FromArgb(180, 83, 9));

            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;

            buttonStack.Controls.Add(btnAddUser, 0, 0);
            buttonStack.Controls.Add(btnResetPassword, 0, 1);
            buttonStack.Controls.Add(btnToggleLock, 0, 2);
            formLayout.Controls.Add(buttonStack, 0, 10);
        }

        private static Label MakeFieldLabel(string text) => new()
        {
            Text = text,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(51, 65, 85),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        };

        private static void StyleActionButton(Button btn, string text, Color backColor)
        {
            btn.Text = text;
            btn.Dock = DockStyle.Fill;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Margin = new Padding(0, 3, 0, 3);
            btn.Cursor = Cursors.Hand;
        }

        private void SetupUserGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "ID", Width = 50 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Username", Width = 135 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Vai trò", Width = 105 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Trạng thái", Width = 120 });
        }

        private void dgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsers.Columns[e.ColumnIndex].Name != "IsActive") return;
            if (e.Value is bool active)
            {
                e.Value = active ? "Hoạt động" : "Đã khóa";
                e.CellStyle!.ForeColor = active ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                e.FormattingApplied = true;
            }
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private static HttpRequestMessage CreateRequest(HttpMethod method, string path, object? body = null)
        {
            var request = new HttpRequestMessage(method, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            if (body != null)
            {
                request.Content = JsonContent.Create(body);
            }
            return request;
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var response = await ApiClientService.Client.SendAsync(CreateRequest(HttpMethod.Get, "users"));
                await EnsureResponseAsync(response);

                var users = await response.Content.ReadFromJsonAsync<List<UserDto>>() ?? new();
                dgvUsers.DataSource = users;
                lblStatus.Text = $"{users.Count} tài khoản";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
                };

                using var res = await ApiClientService.Client.SendAsync(CreateRequest(HttpMethod.Post, "users", newUser));
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    ClearInputs();
                }
                else if (res.StatusCode == HttpStatusCode.Conflict)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    await EnsureResponseAsync(res);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!_selectedUserId.HasValue)
            {
                MessageBox.Show("Chọn tài khoản cần đặt lại mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Nhập mật khẩu mới vào ô mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var response = await ApiClientService.Client.SendAsync(
                    CreateRequest(HttpMethod.Put, $"users/{_selectedUserId}/password", new { NewPassword = txtPassword.Text }));
                await EnsureResponseAsync(response);
                txtPassword.Clear();
                MessageBox.Show("Đã đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (!_selectedUserId.HasValue || dgvUsers.CurrentRow?.DataBoundItem is not UserDto user)
            {
                MessageBox.Show("Chọn tài khoản cần khóa hoặc mở khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = user.IsActive ? "khóa" : "mở khóa";
            if (MessageBox.Show($"Bạn muốn {action} tài khoản '{user.Username}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var response = await ApiClientService.Client.SendAsync(
                    CreateRequest(HttpMethod.Patch, $"users/{_selectedUserId}/status"));
                await EnsureResponseAsync(response);
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SelectGridUser()
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserDto user) return;
            _selectedUserId = user.UserId;
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            cboRole.SelectedItem = user.Role;
            txtPassword.Clear();
        }

        private void ClearInputs()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cboRole.SelectedIndex = 1;
            _selectedUserId = null;
        }

        private static async Task EnsureResponseAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return;
            var detail = await response.Content.ReadAsStringAsync();
            if (response.StatusCode == HttpStatusCode.Unauthorized)
                throw new InvalidOperationException("Phiên đăng nhập hết hạn. Hãy đăng nhập lại.");
            if (response.StatusCode == HttpStatusCode.Forbidden)
                throw new InvalidOperationException("Chỉ Admin được quản trị tài khoản.");
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(detail) ? $"API trả về {(int)response.StatusCode}." : detail);
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show(ex.Message, "Không thể thực hiện thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public int Id { get => UserId; set => UserId = value; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
