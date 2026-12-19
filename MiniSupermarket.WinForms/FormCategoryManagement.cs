
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // HttpClient dùng chung cho toàn bộ Form
        // Chỉ bỏ qua SSL khi phát triển trên máy local
        private static readonly HttpClientHandler handler =
            new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (sender, cert, chain, errors) => true
            };

        private static readonly HttpClient client =
            new HttpClient(handler)
            {
                BaseAddress = new Uri("https://localhost:7153/api/")
            };

        private TextBox txtId = new TextBox();
        private TextBox txtCategoryName = new TextBox();
        private TextBox txtDescription = new TextBox();
        private TextBox txtKeyword = new TextBox();

        private DataGridView dgvCategories = new DataGridView();

        private Button btnLoad = new Button();
        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnSearch = new Button();

        private Button btnSwitchCustomer = new Button();

        public FormCategoryManagement()
        {
            InitializeComponent();

            BuildUI();

            Load += FormCategoryManagement_Load;
        }

        // =========================
        // THIẾT KẾ GIAO DIỆN
        // =========================

        private void BuildUI()
        {
            Text = "Quản lý danh mục - MiniSupermarket";
            Size = new Size(960, 660);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            KeyDown += FormCategoryManagement_KeyDown;

            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ DANH MỤC",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(330, 20),
                AutoSize = true
            };

            Controls.Add(lblTitle);

            AddLabel("Mã danh mục:", 80, 88);
            txtId.Location = new Point(210, 85);
            txtId.Size = new Size(210, 26);
            txtId.Font = new Font("Segoe UI", 10);
            txtId.ReadOnly = true;
            Controls.Add(txtId);

            AddLabel("Tên danh mục:", 80, 133);
            txtCategoryName.Location = new Point(210, 130);
            txtCategoryName.Size = new Size(280, 26);
            txtCategoryName.Font = new Font("Segoe UI", 10);
            Controls.Add(txtCategoryName);

            AddLabel("Mô tả:", 80, 178);
            txtDescription.Location = new Point(210, 175);
            txtDescription.Size = new Size(550, 75);
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Multiline = true;
            Controls.Add(txtDescription);

            // Nút tải danh sách
            btnLoad.Text = "Tải danh sách";
            btnLoad.Location = new Point(80, 275);
            btnLoad.Size = new Size(135, 38);
            btnLoad.Font = new Font("Segoe UI", 10);
            btnLoad.Click += btnLoad_Click;
            Controls.Add(btnLoad);

            // Nút thêm
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(235, 275);
            btnAdd.Size = new Size(135, 38);
            btnAdd.Font = new Font("Segoe UI", 10);
            btnAdd.Click += btnAdd_Click;
            Controls.Add(btnAdd);

            // Nút cập nhật
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new Point(390, 275);
            btnUpdate.Size = new Size(135, 38);
            btnUpdate.Font = new Font("Segoe UI", 10);
            btnUpdate.Click += btnUpdate_Click;
            Controls.Add(btnUpdate);

            // Nút xóa
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(545, 275);
            btnDelete.Size = new Size(135, 38);
            btnDelete.Font = new Font("Segoe UI", 10);
            btnDelete.Click += btnDelete_Click;
            Controls.Add(btnDelete);

            // Nút chuyển sang Quản lý Khách hàng
            btnSwitchCustomer.Text = "Quản lý Khách hàng";
            btnSwitchCustomer.Location = new Point(730, 20);
            btnSwitchCustomer.Size = new Size(180, 38);
            btnSwitchCustomer.Font = new Font("Segoe UI", 10);
            btnSwitchCustomer.Click += btnSwitchCustomer_Click;
            Controls.Add(btnSwitchCustomer);

            // Tìm kiếm
            AddLabel("Tìm kiếm:", 80, 343);
            txtKeyword.Location = new Point(210, 340);
            txtKeyword.Size = new Size(380, 26);
            txtKeyword.Font = new Font("Segoe UI", 10);
            txtKeyword.KeyDown += txtKeyword_KeyDown;
            Controls.Add(txtKeyword);

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(620, 336);
            btnSearch.Size = new Size(140, 38);
            btnSearch.Font = new Font("Segoe UI", 10);
            btnSearch.Click += btnSearch_Click;
            Controls.Add(btnSearch);

            // Tiêu đề danh sách
            Label lblListTitle = new Label
            {
                Text = "DANH SÁCH DANH MỤC",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(80, 392),
                AutoSize = true
            };

            Controls.Add(lblListTitle);

            // Bảng dữ liệu
            dgvCategories.Location = new Point(80, 425);
            dgvCategories.Size = new Size(780, 175);
            dgvCategories.Font = new Font("Segoe UI", 9.5f);
            dgvCategories.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.CellClick += dgvCategories_CellClick;

            Controls.Add(dgvCategories);
        }

        // =========================
        // GỌI API CÓ JWT TOKEN
        // =========================

        private async Task<HttpResponseMessage> SendApiAsync(
            HttpMethod method,
            string endpoint,
            object? data = null)
        {
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                throw new Exception(
                    "Bạn chưa đăng nhập hoặc không có JWT Token!"
                );
            }

            using var request = new HttpRequestMessage(method, endpoint);

            // Gắn JWT vào Header
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            // Nếu có dữ liệu thì gửi JSON
            if (data != null)
            {
                request.Content = JsonContent.Create(data);
            }

            HttpResponseMessage response =
                await client.SendAsync(request);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                response.Dispose();

                throw new Exception(
                    "Phiên làm việc hết hạn hoặc Token không hợp lệ!"
                );
            }

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                response.Dispose();

                throw new Exception(
                    "Bạn không có quyền thực hiện chức năng này!"
                );
            }

            return response;
        }

        // =========================
        // HỖ TRỢ GIAO DIỆN
        // =========================

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            Controls.Add(label);
        }

        private void FormatGridColumns()
        {
            if (dgvCategories.Columns["CategoryId"] != null)
            {
                dgvCategories.Columns["CategoryId"].HeaderText =
                    "Mã danh mục";

                dgvCategories.Columns["CategoryId"].FillWeight = 20;
            }

            if (dgvCategories.Columns["CategoryName"] != null)
            {
                dgvCategories.Columns["CategoryName"].HeaderText =
                    "Tên danh mục";

                dgvCategories.Columns["CategoryName"].FillWeight = 35;
            }

            if (dgvCategories.Columns["Description"] != null)
            {
                dgvCategories.Columns["Description"].HeaderText =
                    "Mô tả";

                dgvCategories.Columns["Description"].FillWeight = 45;
            }
        }

        // =========================
        // SỰ KIỆN FORM
        // =========================

        private void FormCategoryManagement_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                ClearInputs();
            }
        }

        private async void FormCategoryManagement_Load(
            object? sender,
            EventArgs e)
        {
            // Ẩn nút mở cửa sổ rời khi đang nhúng bên trong FormMainShell
            if (!TopLevel)
            {
                btnSwitchCustomer.Visible = false;
            }

            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa danh mục
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            this.Text = $"Quản lý danh mục - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadDataAsync();
        }

        private async void txtKeyword_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchDataAsync();
            }
        }

        // =========================
        // READ - TẢI DANH SÁCH
        // =========================

        private async Task LoadDataAsync()
        {
            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    "categories"
                );

                response.EnsureSuccessStatusCode();

                var data =
                    await response.Content.ReadFromJsonAsync<List<CategoryDto>>();

                dgvCategories.DataSource = data;

                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách danh mục: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // CHỌN DÒNG TRÊN BẢNG
        // =========================

        private void dgvCategories_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvCategories.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CategoryId"].Value?.ToString() ?? "";

            txtCategoryName.Text =
                row.Cells["CategoryName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";
        }

        // =========================
        // CREATE - THÊM DANH MỤC
        // =========================

        private async void btnAdd_Click(
            object? sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtCategoryName.Focus();
                return;
            }

            try
            {
                var category = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                using var response = await SendApiAsync(
                    HttpMethod.Post,
                    "categories",
                    category
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm danh mục thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm thất bại: " + response.StatusCode
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm danh mục: " + ex.Message
                );
            }
        }

        // =========================
        // UPDATE - CẬP NHẬT
        // =========================

        private async void btnUpdate_Click(
            object? sender,
            EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục cần cập nhật!"
                );

                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtCategoryName.Focus();
                return;
            }

            try
            {
                var category = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                using var response = await SendApiAsync(
                    HttpMethod.Put,
                    $"categories/{id}",
                    category
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Cập nhật thất bại: " + response.StatusCode
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật danh mục: " + ex.Message
                );
            }
        }

        // =========================
        // DELETE - XÓA
        // =========================

        private async void btnDelete_Click(
            object? sender,
            EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa danh mục này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Delete,
                    $"categories/{id}"
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Xóa thất bại: " + response.StatusCode
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa danh mục: " + ex.Message
                );
            }
        }

        // =========================
        // SEARCH - TÌM KIẾM
        // =========================

        private async Task SearchDataAsync()
        {
            string rawKeyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(rawKeyword))
            {
                await LoadDataAsync();
                return;
            }

            string keyword = Uri.EscapeDataString(rawKeyword);

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    $"categories/search?keyword={keyword}"
                );

                response.EnsureSuccessStatusCode();

                var data =
                    await response.Content.ReadFromJsonAsync<List<CategoryDto>>();

                dgvCategories.DataSource = data;

                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message
                );
            }
        }

        private async void btnSearch_Click(
            object? sender,
            EventArgs e)
        {
            await SearchDataAsync();
        }

        // =========================
        // TẢI LẠI DANH SÁCH
        // =========================

        private async void btnLoad_Click(
            object? sender,
            EventArgs e)
        {
            txtKeyword.Clear();
            ClearInputs();

            await LoadDataAsync();
        }

        // =========================
        // XÓA Ô NHẬP
        // =========================

   
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();

            txtCategoryName.Focus();
        }

        // // Chuyển sang màn hình Quản lý Khách hàng
        private void btnSwitchCustomer_Click(object sender, EventArgs e)
        {
            FormCustomerManagement frmcustomer = new FormCustomerManagement();
            this.Hide();
            frmcustomer.ShowDialog();
            this.Show();
        }
    }

    // DTO danh mục
    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = "";

        public string? Description { get; set; }
    }
}

