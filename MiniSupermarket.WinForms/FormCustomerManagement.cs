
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
    public partial class FormCustomerManagement : Form
    {
        // Sửa port theo địa chỉ API Swagger của bạn
        private static readonly HttpClientHandler _handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, errors) => true
        };

        private static readonly HttpClient _client = new HttpClient(_handler)
        {
            BaseAddress = new Uri("https://localhost:7153/api/")
        };

        private TextBox txtCustomerId = new TextBox();
        private TextBox txtCustomerName = new TextBox();
        private TextBox txtPhoneNumber = new TextBox();
        private TextBox txtAddress = new TextBox();
        private TextBox txtRewardPoints = new TextBox();
        private TextBox txtKeyword = new TextBox();

        private ComboBox cboMembershipRank = new ComboBox();
        private DataGridView dgvCustomers = new DataGridView();

        private Button btnLoad = new Button();
        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnSearch = new Button();
        private Button btnSwitchCategory = new Button();

        public FormCustomerManagement()
        {
            InitializeComponent();
            BuildUI();

            Load += FormCustomerManagement_Load;
        }

        // Tạo giao diện
        private void BuildUI()
        {
            Text = "QUẢN LÝ KHÁCH HÀNG";
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ KHÁCH HÀNG",
                Font = new Font("Arial", 20, FontStyle.Bold),
                Location = new Point(350, 20),
                AutoSize = true
            };
            Controls.Add(lblTitle);

            AddLabel("Mã khách hàng:", 40, 90);
            txtCustomerId.SetBounds(170, 85, 250, 28);
            txtCustomerId.ReadOnly = true;
            Controls.Add(txtCustomerId);

            AddLabel("Tên khách hàng:", 40, 130);
            txtCustomerName.SetBounds(170, 125, 250, 28);
            Controls.Add(txtCustomerName);

            AddLabel("Số điện thoại:", 40, 170);
            txtPhoneNumber.SetBounds(170, 165, 250, 28);
            Controls.Add(txtPhoneNumber);

            AddLabel("Địa chỉ:", 40, 210);
            txtAddress.SetBounds(170, 205, 250, 28);
            Controls.Add(txtAddress);

            AddLabel("Điểm thưởng:", 500, 90);
            txtRewardPoints.SetBounds(620, 85, 250, 28);
            txtRewardPoints.Text = "0";
            Controls.Add(txtRewardPoints);

            AddLabel("Hạng thành viên:", 500, 130);
            cboMembershipRank.SetBounds(620, 125, 250, 28);
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(
                new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.SelectedIndex = 0;
            Controls.Add(cboMembershipRank);

            btnAdd.Text = "Thêm";
            btnAdd.SetBounds(40, 260, 100, 35);
            btnAdd.Click += btnAdd_Click;
            Controls.Add(btnAdd);

            btnUpdate.Text = "Sửa";
            btnUpdate.SetBounds(150, 260, 100, 35);
            btnUpdate.Click += btnUpdate_Click;
            Controls.Add(btnUpdate);

            btnDelete.Text = "Xóa";
            btnDelete.SetBounds(260, 260, 100, 35);
            btnDelete.Click += btnDelete_Click;
            Controls.Add(btnDelete);

            btnLoad.Text = "Tải lại";
            btnLoad.SetBounds(370, 260, 100, 35);
            btnLoad.Click += btnLoad_Click;
            Controls.Add(btnLoad);

            txtKeyword.SetBounds(550, 260, 220, 35);
            Controls.Add(txtKeyword);

            btnSearch.Text = "Tìm kiếm";
            btnSearch.SetBounds(780, 260, 100, 35);
            btnSearch.Click += btnSearch_Click;
            Controls.Add(btnSearch);

            // Nút chuyển sang Quản lý Danh mục
            btnSwitchCategory.Text = "Quản lý Danh mục";
            btnSwitchCategory.Location = new Point(800, 10);
            btnSwitchCategory.Size = new Size(180, 38);
            btnSwitchCategory.Font = new Font("Segoe UI", 10);
            btnSwitchCategory.Click += btnSwitchCategory_Click;
            Controls.Add(btnSwitchCategory);

            dgvCustomers.SetBounds(40, 320, 940, 300);
            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            Controls.Add(dgvCustomers);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };

            Controls.Add(label);
        }

        // Tải dữ liệu khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            // Ẩn nút đóng form khi đang nhúng bên trong FormMainShell
            if (!TopLevel)
            {
                btnSwitchCategory.Visible = false;
            }

            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            await LoadCustomersAsync();
        }


        private async Task<HttpResponseMessage> SendApiAsync(
            HttpMethod method,
            string endpoint,
            object? data = null)
        {
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                throw new Exception("Bạn chưa đăng nhập hoặc không có JWT Token!");
            }

            using var request = new HttpRequestMessage(method, endpoint);
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            if (data != null)
            {
                request.Content = JsonContent.Create(data);
            }

            HttpResponseMessage response = await _client.SendAsync(request);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                throw new Exception("Phiên làm việc hết hạn hoặc Token không hợp lệ!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                response.Dispose();
                throw new Exception("Bạn không có quyền thực hiện chức năng này!");
            }

            return response;
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                using var response = await SendApiAsync(HttpMethod.Get, "customers");
                response.EnsureSuccessStatusCode();

                var customers =
                    await response.Content.ReadFromJsonAsync<List<CustomerDto>>();

                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Chọn dòng trên bảng
        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text =
                row.Cells["CustomerId"].Value?.ToString() ?? "";

            txtCustomerName.Text =
                row.Cells["CustomerName"].Value?.ToString() ?? "";

            txtPhoneNumber.Text =
                row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString() ?? "";

            txtRewardPoints.Text =
                row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            string rank =
                row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";

            cboMembershipRank.SelectedItem = rank;
        }

        // Thêm khách hàng
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại!");
                return;
            }

            if (!int.TryParse(txtRewardPoints.Text, out int points))
            {
                MessageBox.Show("Điểm thưởng phải là số nguyên!");
                return;
            }

            var customer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var response =
                    await SendApiAsync(HttpMethod.Post, "customers", customer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else if ((int)response.StatusCode == 409)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại!");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Cập nhật khách hàng
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            if (!int.TryParse(txtRewardPoints.Text, out int points))
            {
                MessageBox.Show("Điểm thưởng phải là số nguyên!");
                return;
            }

            var customer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.Text
            };

            try
            {
                using var response =
                    await SendApiAsync(HttpMethod.Put, $"customers/{id}", customer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else if ((int)response.StatusCode == 409)
                {
                    MessageBox.Show("Số điện thoại đã thuộc khách hàng khác!");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Xóa khách hàng
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using var response =
                    await SendApiAsync(HttpMethod.Delete, $"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!");
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Tìm kiếm theo tên hoặc số điện thoại
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var response = await SendApiAsync(
                    HttpMethod.Get,
                    "customers/search?keyword=" +
                    Uri.EscapeDataString(keyword));

                response.EnsureSuccessStatusCode();

                var result =
                    await response.Content.ReadFromJsonAsync<List<CustomerDto>>();

                dgvCustomers.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
            txtCustomerName.Focus();
        }

        // Chuyển sang màn hình Quản lý Nhóm hàng
        private void btnSwitchCategory_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
