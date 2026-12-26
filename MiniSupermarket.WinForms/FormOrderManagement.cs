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
    public class FormOrderManagement : Form
    {
        private readonly TextBox txtKeyword = new();
        private readonly CheckBox chkFilterDate = new();
        private readonly DateTimePicker dtpFromDate = new();
        private readonly DateTimePicker dtpToDate = new();
        private readonly Button btnSearch = new();
        private readonly Button btnRefresh = new();
        private readonly Label lblStatus = new();

        private readonly DataGridView dgvOrders = new();
        private readonly Label lblSelectedOrder = new();
        private readonly Label lblDetailStatus = new();
        private readonly DataGridView dgvOrderDetails = new();

        private bool _isBindingOrders;
        private int _detailRequestVersion;

        public FormOrderManagement()
        {
            InitializeLayout();
            SetupOrdersGrid();
            SetupOrderDetailsGrid();
            Load += async (_, _) => await InitializeAndLoadAsync();
        }

        private void InitializeLayout()
        {
            Text = "Tra cứu Hóa đơn & Chi tiết Đơn hàng";
            BackColor = Color.FromArgb(244, 245, 247);
            Padding = new Padding(12);
            Font = new Font("Segoe UI", 10f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 54f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 46f));
            Controls.Add(root);

            // ===== THANH TÌM KIẾM & BỘ LỌC =====
            var filterCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 8),
                Margin = new Padding(0, 0, 0, 10)
            };

            var filterLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var filterRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0)
            };

            txtKeyword.Width = 280;
            txtKeyword.PlaceholderText = "Tìm mã HĐ, khách hàng, SĐT, thu ngân...";
            txtKeyword.Margin = new Padding(0, 3, 12, 0);
            txtKeyword.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadOrdersAsync();
                }
            };
            filterRow.Controls.Add(txtKeyword);

            chkFilterDate.Text = "Lọc ngày:";
            chkFilterDate.AutoSize = true;
            chkFilterDate.Margin = new Padding(0, 5, 6, 0);
            chkFilterDate.CheckedChanged += (_, _) =>
            {
                dtpFromDate.Enabled = chkFilterDate.Checked;
                dtpToDate.Enabled = chkFilterDate.Checked;
            };
            filterRow.Controls.Add(chkFilterDate);

            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.CustomFormat = "dd/MM/yyyy";
            dtpFromDate.Width = 115;
            dtpFromDate.Value = new DateTime(2026, 10, 1);
            dtpFromDate.Enabled = false;
            dtpFromDate.Margin = new Padding(0, 3, 6, 0);
            filterRow.Controls.Add(dtpFromDate);

            filterRow.Controls.Add(new Label
            {
                Text = "đến",
                AutoSize = true,
                Margin = new Padding(0, 6, 6, 0),
                ForeColor = Color.FromArgb(71, 85, 105)
            });

            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.CustomFormat = "dd/MM/yyyy";
            dtpToDate.Width = 115;
            dtpToDate.Value = DateTime.Today;
            dtpToDate.Enabled = false;
            dtpToDate.Margin = new Padding(0, 3, 12, 0);
            filterRow.Controls.Add(dtpToDate);

            btnSearch.Text = "Tìm kiếm";
            btnSearch.Size = new Size(100, 31);
            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.ForeColor = Color.White;
            btnSearch.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.Margin = new Padding(0, 1, 8, 0);
            btnSearch.Click += async (_, _) => await LoadOrdersAsync();
            filterRow.Controls.Add(btnSearch);

            btnRefresh.Text = "Làm mới";
            btnRefresh.Size = new Size(96, 31);
            btnRefresh.BackColor = Color.FromArgb(100, 116, 139);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Margin = new Padding(0, 1, 0, 0);
            btnRefresh.Click += async (_, _) =>
            {
                txtKeyword.Clear();
                chkFilterDate.Checked = false;
                await LoadOrdersAsync();
            };
            filterRow.Controls.Add(btnRefresh);

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Font = new Font("Segoe UI", 9.5f);
            lblStatus.Margin = new Padding(2, 4, 0, 0);
            lblStatus.Text = "Đang chuẩn bị dữ liệu...";

            filterLayout.Controls.Add(filterRow, 0, 0);
            filterLayout.Controls.Add(lblStatus, 0, 1);
            filterCard.Controls.Add(filterLayout);
            root.Controls.Add(filterCard, 0, 0);

            // ===== DANH SÁCH HÓA ĐƠN (ORDERS) =====
            var ordersCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 0, 10)
            };

            var ordersLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            ordersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            ordersLayout.Controls.Add(new Label
            {
                Text = "DANH SÁCH HÓA ĐƠN (ORDER)",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            ConfigureGridStyle(dgvOrders);
            dgvOrders.SelectionChanged += async (_, _) =>
            {
                if (_isBindingOrders) return;
                await LoadSelectedOrderDetailsAsync();
            };
            ordersLayout.Controls.Add(dgvOrders, 0, 1);
            ordersCard.Controls.Add(ordersLayout);
            root.Controls.Add(ordersCard, 0, 1);

            // ===== CHI TIẾT HÓA ĐƠN (ORDER DETAILS) =====
            var detailsCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            var detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            lblSelectedOrder.Text = "CHI TIẾT HÓA ĐƠN (ORDER DETAIL)";
            lblSelectedOrder.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            lblSelectedOrder.ForeColor = Color.FromArgb(24, 30, 48);
            lblSelectedOrder.Dock = DockStyle.Fill;
            lblSelectedOrder.TextAlign = ContentAlignment.MiddleLeft;
            detailsLayout.Controls.Add(lblSelectedOrder, 0, 0);

            lblDetailStatus.Text = "Chọn một hóa đơn ở bảng trên để xem chi tiết sản phẩm.";
            lblDetailStatus.Font = new Font("Segoe UI", 9.5f);
            lblDetailStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetailStatus.Dock = DockStyle.Fill;
            lblDetailStatus.TextAlign = ContentAlignment.MiddleLeft;
            detailsLayout.Controls.Add(lblDetailStatus, 0, 1);

            ConfigureGridStyle(dgvOrderDetails);
            detailsLayout.Controls.Add(dgvOrderDetails, 0, 2);
            detailsCard.Controls.Add(detailsLayout);
            root.Controls.Add(detailsCard, 0, 2);
        }

        private static void ConfigureGridStyle(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 30;
            grid.ColumnHeadersHeight = 34;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 48);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 30, 48);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderCode",
                HeaderText = "Mã hóa đơn",
                Width = 170
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedDate",
                HeaderText = "Ngày lập",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerName",
                HeaderText = "Khách hàng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 160
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerPhone",
                HeaderText = "Số điện thoại",
                Width = 120
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CashierUsername",
                HeaderText = "Thu ngân",
                Width = 110
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalItems",
                HeaderText = "SL món",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FinalAmount",
                HeaderText = "Tổng tiền (đ)",
                Width = 125,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RewardPoints",
                HeaderText = "Điểm",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void SetupOrderDetailsGrid()
        {
            dgvOrderDetails.AutoGenerateColumns = false;
            dgvOrderDetails.Columns.Clear();
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 75
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Mã vạch",
                Width = 140
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên sản phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 220
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá (đ)",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LineTotal",
                HeaderText = "Thành tiền (đ)",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private static bool IsAuthorizedRole()
        {
            return string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(SessionManager.CurrentRole, "Cashier", StringComparison.OrdinalIgnoreCase);
        }

        private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string endpoint)
        {
            var req = new HttpRequestMessage(method, endpoint);
            if (!string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return req;
        }

        private async Task InitializeAndLoadAsync()
        {
            if (!IsAuthorizedRole())
            {
                MessageBox.Show("Bạn không có quyền xem danh sách hóa đơn!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                lblStatus.Text = "Không đủ quyền truy cập.";
                return;
            }

            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            if (!IsAuthorizedRole())
            {
                MessageBox.Show("Bạn không có quyền xem danh sách hóa đơn!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (chkFilterDate.Checked && dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;
                lblStatus.Text = "Đang tải danh sách hóa đơn...";

                var queryParts = new List<string>();
                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                    queryParts.Add($"keyword={Uri.EscapeDataString(keyword)}");

                if (chkFilterDate.Checked)
                {
                    queryParts.Add($"fromDate={dtpFromDate.Value:yyyy-MM-dd}");
                    queryParts.Add($"toDate={dtpToDate.Value:yyyy-MM-dd}");
                }

                string endpoint = queryParts.Count > 0 ? $"orders?{string.Join("&", queryParts)}" : "orders";
                using var req = CreateAuthorizedRequest(HttpMethod.Get, endpoint);
                using var res = await ApiClientService.Client.SendAsync(req);

                if (HandleAuthError(res)) return;

                res.EnsureSuccessStatusCode();
                var orders = await res.Content.ReadFromJsonAsync<List<OrderSummaryDto>>() ?? new List<OrderSummaryDto>();

                _isBindingOrders = true;
                try
                {
                    dgvOrders.DataSource = null;
                    dgvOrders.DataSource = orders;
                }
                finally
                {
                    _isBindingOrders = false;
                }

                lblStatus.Text = $"Tìm thấy {orders.Count:N0} hóa đơn (cập nhật lúc {DateTime.Now:HH:mm:ss}).";

                if (orders.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    dgvOrders.CurrentCell = dgvOrders.Rows[0].Cells[0];
                    await LoadSelectedOrderDetailsAsync();
                }
                else
                {
                    ResetDetailView("Không có hóa đơn nào phù hợp với điều kiện lọc.");
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Không thể tải danh sách hóa đơn.";
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSearch.Enabled = true;
                btnRefresh.Enabled = true;
            }
        }

        private async Task LoadSelectedOrderDetailsAsync()
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderSummaryDto selected)
            {
                ResetDetailView("Chọn một hóa đơn ở bảng trên để xem chi tiết sản phẩm.");
                return;
            }

            int requestVersion = ++_detailRequestVersion;
            lblSelectedOrder.Text = $"CHI TIẾT HÓA ĐƠN: {selected.OrderCode}";
            lblDetailStatus.Text = "Đang tải chi tiết hóa đơn...";

            try
            {
                using var req = CreateAuthorizedRequest(HttpMethod.Get, $"orders/{selected.OrderId}");
                using var res = await ApiClientService.Client.SendAsync(req);

                if (requestVersion != _detailRequestVersion || IsDisposed) return;
                if (HandleAuthError(res)) return;

                if (res.StatusCode == HttpStatusCode.NotFound)
                {
                    ResetDetailView($"Không tìm thấy hóa đơn {selected.OrderCode}.");
                    return;
                }

                res.EnsureSuccessStatusCode();
                var order = await res.Content.ReadFromJsonAsync<OrderDetailResponseDto>();
                if (requestVersion != _detailRequestVersion || IsDisposed) return;

                var details = order?.OrderDetails ?? new List<OrderDetailItemDto>();
                dgvOrderDetails.DataSource = null;
                dgvOrderDetails.DataSource = details;

                string customerDisplay = string.IsNullOrWhiteSpace(selected.CustomerPhone)
                    ? selected.CustomerName
                    : $"{selected.CustomerName} ({selected.CustomerPhone})";

                if (details.Count == 0)
                {
                    lblDetailStatus.Text = $"Khách: {customerDisplay} | Thu ngân: {selected.CashierUsername} | Hóa đơn này chưa có dòng chi tiết sản phẩm.";
                }
                else
                {
                    lblDetailStatus.Text = $"Khách: {customerDisplay} | Thu ngân: {selected.CashierUsername} | {details.Count:N0} mặt hàng | Tổng: {selected.FinalAmount:N0} đ (+{selected.RewardPoints} điểm)";
                }
            }
            catch (Exception ex)
            {
                if (requestVersion != _detailRequestVersion || IsDisposed) return;
                lblDetailStatus.Text = "Không thể tải chi tiết hóa đơn.";
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetDetailView(string statusMessage)
        {
            lblSelectedOrder.Text = "CHI TIẾT HÓA ĐƠN (ORDER DETAIL)";
            lblDetailStatus.Text = statusMessage;
            dgvOrderDetails.DataSource = null;
        }

        private bool HandleAuthError(HttpResponseMessage res)
        {
            if (res.StatusCode == HttpStatusCode.Unauthorized)
            {
                MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Phiên đăng nhập hết hạn.";
                return true;
            }
            if (res.StatusCode == HttpStatusCode.Forbidden)
            {
                MessageBox.Show("Bạn không có quyền xem hóa đơn và chi tiết đơn hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                lblStatus.Text = "Không đủ quyền truy cập.";
                return true;
            }
            return false;
        }

        private sealed class OrderSummaryDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public string CashierUsername { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public decimal FinalAmount { get; set; }
            public int RewardPoints { get; set; }
        }

        private sealed class OrderDetailResponseDto
        {
            public int OrderId { get; set; }
            public List<OrderDetailItemDto> OrderDetails { get; set; } = new();
        }

        private sealed class OrderDetailItemDto
        {
            public int OrderDetailId { get; set; }
            public int OrderId { get; set; }
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}
