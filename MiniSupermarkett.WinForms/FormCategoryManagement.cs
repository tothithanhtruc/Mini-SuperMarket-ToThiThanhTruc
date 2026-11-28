
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormCategoryManagement : Form
    {
        // ==========================================
        // 1. KẾT NỐI WEB API
        // ==========================================

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        // ==========================================
        // 2. KHAI BÁO ĐIỀU KHIỂN
        // ==========================================

        private Label lblTitle;
        private Label lblId;
        private Label lblName;
        private Label lblDescription;
        private Label lblKeyword;
        private Label lblListTitle;

        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;

        private DataGridView dgvCategories;

        // ==========================================
        // 3. KHỞI TẠO FORM
        // ==========================================

        public FormCategoryManagement()
        {
            InitializeForm();
            CreateControls();
            StyleForm();
            RegisterEvents();
        }

        private void InitializeForm()
        {
            this.Text = "Quản lý danh mục - MiniSupermarket";
            this.Size = new Size(1050, 760);
            this.MinimumSize = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Segoe UI", 10);
        }

        // ==========================================
        // 4. TẠO GIAO DIỆN
        // ==========================================

        private void CreateControls()
        {
            // Tiêu đề chính
            lblTitle = new Label
            {
                Text = "QUẢN LÝ DANH MỤC",
                Location = new Point(300, 20),
                Size = new Size(450, 45),
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Các nhãn
            lblId = CreateLabel("Mã danh mục:", 65, 105);
            lblName = CreateLabel("Tên danh mục:", 65, 155);
            lblDescription = CreateLabel("Mô tả:", 65, 210);
            lblKeyword = CreateLabel("Tìm kiếm:", 65, 395);

            lblListTitle = new Label
            {
                Text = "DANH SÁCH DANH MỤC",
                Location = new Point(65, 465),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };

            // Các ô nhập liệu
            txtId = CreateTextBox(205, 105, 280, 28);
            txtCategoryName = CreateTextBox(205, 155, 280, 28);
            txtDescription = CreateTextBox(205, 210, 600, 65);
            txtKeyword = CreateTextBox(205, 395, 400, 28);

            txtId.ReadOnly = true;
            txtDescription.Multiline = true;

            // Các nút chức năng
            btnLoad = CreateButton(
                "Tải danh sách", 65, 305, 135, 42);

            btnAdd = CreateButton(
                "Thêm", 225, 305, 135, 42);

            btnUpdate = CreateButton(
                "Cập nhật", 385, 305, 135, 42);

            btnDelete = CreateButton(
                "Xóa", 545, 305, 135, 42);

            btnClear = CreateButton(
                "Làm mới", 705, 305, 135, 42);

            btnSearch = CreateButton(
                "Tìm kiếm", 635, 390, 135, 42);

            // Bảng danh sách
            dgvCategories = new DataGridView
            {
                Location = new Point(65, 500),
                Size = new Size(900, 190),

                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,

                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,

                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,

                MultiSelect = false,
                RowHeadersVisible = false,

                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Thêm tất cả điều khiển vào Form
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblId,
                lblName,
                lblDescription,
                lblKeyword,
                lblListTitle,

                txtId,
                txtCategoryName,
                txtDescription,
                txtKeyword,

                btnLoad,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnSearch,
                btnClear,

                dgvCategories
            });
        }

        // ==========================================
        // 5. HÀM TẠO LABEL
        // ==========================================

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(130, 30),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Black
            };
        }

        // ==========================================
        // 6. HÀM TẠO TEXTBOX
        // ==========================================

        private TextBox CreateTextBox(
            int x, int y, int width, int height)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White,
                ForeColor = Color.Black
            };
        }

        // ==========================================
        // 7. HÀM TẠO BUTTON
        // ==========================================

        private Button CreateButton(
            string text, int x, int y, int width, int height)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Segoe UI", 9),
                BackColor = SystemColors.Control,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Standard,
                Cursor = Cursors.Hand
            };
        }

        // ==========================================
        // 8. ĐỊNH DẠNG GIAO DIỆN
        // ==========================================

        private void StyleForm()
        {
            // Tiêu đề
            lblTitle.ForeColor = Color.Black;

            // Các ô nhập liệu
            txtId.BackColor = Color.White;
            txtCategoryName.BackColor = Color.White;
            txtDescription.BackColor = Color.White;
            txtKeyword.BackColor = Color.White;

            // Các nút mặc định
            btnLoad.UseVisualStyleBackColor = true;
            btnAdd.UseVisualStyleBackColor = true;
            btnUpdate.UseVisualStyleBackColor = true;
            btnDelete.UseVisualStyleBackColor = true;
            btnSearch.UseVisualStyleBackColor = true;
            btnClear.UseVisualStyleBackColor = true;

            // Bảng dữ liệu
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.EnableHeadersVisualStyles = true;

            dgvCategories.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvCategories.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvCategories.RowTemplate.Height = 30;
        }

        // ==========================================
        // 9. ĐĂNG KÝ SỰ KIỆN
        // ==========================================

        private void RegisterEvents()
        {
            this.Load += FormCategoryManagement_Load;

            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;

            dgvCategories.CellClick +=
                dgvCategories_CellClick;
        }

        // ==========================================
        // 10. TỰ ĐỘNG TẢI DỮ LIỆU KHI MỞ FORM
        // ==========================================

        private async void FormCategoryManagement_Load(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // ==========================================
        // 11. TẢI DANH SÁCH DANH MỤC
        // ==========================================

        private async Task LoadDataAsync()
        {
            try
            {
                var categories =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(
                        "categories");

                dgvCategories.DataSource =
                    categories ?? new List<CategoryDto>();

                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server:\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Đặt tên tiếng Việt cho các cột
        private void SetColumnHeaders()
        {
            if (dgvCategories.Columns.Contains("CategoryId"))
                dgvCategories.Columns["CategoryId"].HeaderText =
                    "Mã danh mục";

            if (dgvCategories.Columns.Contains("CategoryName"))
                dgvCategories.Columns["CategoryName"].HeaderText =
                    "Tên danh mục";

            if (dgvCategories.Columns.Contains("Description"))
                dgvCategories.Columns["Description"].HeaderText =
                    "Mô tả";
        }

        // ==========================================
        // 12. NÚT TẢI DANH SÁCH
        // ==========================================

        private async void btnLoad_Click(
            object sender, EventArgs e)
        {
            await LoadDataAsync();
            ClearInputs();
        }

        // ==========================================
        // 13. CHỌN DÒNG TRÊN BẢNG
        // ==========================================

        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row =
                dgvCategories.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CategoryId"].Value?.ToString() ?? "";

            txtCategoryName.Text =
                row.Cells["CategoryName"].Value?.ToString() ?? "";

            txtDescription.Text =
                row.Cells["Description"].Value?.ToString() ?? "";
        }

        // ==========================================
        // 14. THÊM DANH MỤC
        // ==========================================

        private async void btnAdd_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtCategoryName.Focus();
                return;
            }

            try
            {
                var newCategory = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await _client.PostAsJsonAsync(
                    "categories", newCategory);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm danh mục thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show("Thêm thất bại:\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm danh mục:\n" + ex.Message);
            }
        }

        // ==========================================
        // 15. CẬP NHẬT DANH MỤC
        // ==========================================

        private async void btnUpdate_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }

            try
            {
                var updateCategory = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await _client.PutAsJsonAsync(
                    $"categories/{id}", updateCategory);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        "Cập nhật thất bại:\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật:\n" + ex.Message);
            }
        }

        // ==========================================
        // 16. XÓA DANH MỤC
        // ==========================================

        private async void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc muốn xóa danh mục ID = " + id + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var response =
                    await _client.DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa danh mục thành công!");

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string error =
                        await response.Content.ReadAsStringAsync();

                    MessageBox.Show("Xóa thất bại:\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa:\n" + ex.Message);
            }
        }

        // ==========================================
        // 17. TÌM KIẾM DANH MỤC
        // ==========================================

        private async void btnSearch_Click(
            object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                string url =
                    "categories/search?keyword=" +
                    Uri.EscapeDataString(keyword);

                var result =
                    await _client.GetFromJsonAsync<List<CategoryDto>>(url);

                dgvCategories.DataSource =
                    result ?? new List<CategoryDto>();

                SetColumnHeaders();

                if (result == null || result.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy danh mục phù hợp!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm:\n" + ex.Message);
            }
        }

        // ==========================================
        // 18. NÚT LÀM MỚI
        // ==========================================

        private void btnClear_Click(
            object sender, EventArgs e)
        {
            ClearInputs();
        }

        // ==========================================
        // 19. XÓA TRẮNG CÁC Ô NHẬP
        // ==========================================

        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            txtKeyword.Clear();

            dgvCategories.ClearSelection();

            txtCategoryName.Focus();
        }
    }

    // ==========================================
    // 20. LỚP DTO DANH MỤC
    // ==========================================

    public class CategoryDto
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = "";

        public string Description { get; set; }
    }
}
