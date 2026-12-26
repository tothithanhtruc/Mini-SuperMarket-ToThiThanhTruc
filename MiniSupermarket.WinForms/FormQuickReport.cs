using System;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new();
        private readonly Button btnRunReport = new();
        private readonly Label lblTotalOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblBestSeller = new();
        private readonly Label lblStatus = new();

        public FormQuickReport()
        {
            InitializeLayout();
            Load += async (_, _) => await LoadReportAsync();
        }

        private void InitializeLayout()
        {
            Text = "Báo cáo Doanh thu & Hiệu suất";
            BackColor = Color.FromArgb(244, 245, 247);
            Padding = new Padding(20);
            Font = new Font("Segoe UI", 10f);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));  // Heading
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));  // Filter bar
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 185)); // 3 KPI Cards
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Notes
            Controls.Add(root);

            var heading = new Label
            {
                Text = "BÁO CÁO DOANH THU NHANH THEO NGÀY",
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            root.Controls.Add(heading, 0, 0);

            // Thanh chọn ngày báo cáo
            var filterCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 0, 0, 14)
            };
            var filterBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            filterBar.Controls.Add(new Label
            {
                Text = "Chọn ngày báo cáo:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Margin = new Padding(0, 6, 8, 0)
            });

            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Width = 140;
            dtpReportDate.Value = DateTime.Today;
            dtpReportDate.Margin = new Padding(0, 3, 10, 0);
            filterBar.Controls.Add(dtpReportDate);

            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.Size = new Size(130, 32);
            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.Margin = new Padding(0, 1, 14, 0);
            btnRunReport.Click += async (_, _) => await LoadReportAsync();
            filterBar.Controls.Add(btnRunReport);

            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Margin = new Padding(4, 7, 0, 0);
            filterBar.Controls.Add(lblStatus);

            filterCard.Controls.Add(filterBar);
            root.Controls.Add(filterCard, 0, 1);

            // 3 thẻ tóm tắt KPI nền màu nổi bật
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 14)
            };
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            lblTotalOrders.Text = "—";
            lblTotalRevenue.Text = "—";
            lblBestSeller.Text = "—";

            kpiGrid.Controls.Add(CreateKpiCard("TỔNG SỐ HÓA ĐƠN", lblTotalOrders, Color.FromArgb(37, 99, 235), new Padding(0, 0, 8, 0), 32f), 0, 0);
            kpiGrid.Controls.Add(CreateKpiCard("TỔNG DOANH THU", lblTotalRevenue, Color.FromArgb(21, 128, 61), new Padding(8, 0, 8, 0), 26f), 1, 0);
            kpiGrid.Controls.Add(CreateKpiCard("MẶT HÀNG BÁN CHẠY NHẤT", lblBestSeller, Color.FromArgb(194, 65, 12), new Padding(8, 0, 0, 0), 15f), 2, 0);
            root.Controls.Add(kpiGrid, 0, 2);

            // Ghi chú dữ liệu mẫu & phân quyền
            var noteCard = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.White,
                Padding = new Padding(16)
            };
            noteCard.Controls.Add(new Label
            {
                //Text = "Lưu ý kiểm thử:\n" +
                //       "• Màn hình này được bảo vệ hai lớp (Defense-in-Depth): ẩn nút trên Sidebar, kiểm tra Role trong sự kiện bấm nút và xác thực [Authorize(Roles = \"Admin\")] tại API.\n" +
                //       "• Dữ liệu hóa đơn mẫu ban đầu nằm trong khoảng ngày 01/10/2026 – 07/10/2026 (hoặc hóa đơn vừa thanh toán từ quầy POS).",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 9.5f)
            });
            root.Controls.Add(noteCard, 0, 3);
        }

        private static Panel CreateKpiCard(string caption, Label valueLabel, Color backColor, Padding margin, float valueFontSize)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backColor,
                Padding = new Padding(18),
                Margin = margin
            };

            var lblCaption = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(226, 232, 240),
                Dock = DockStyle.Top,
                Height = 30
            };

            valueLabel.Font = new Font("Segoe UI", valueFontSize, FontStyle.Bold);
            valueLabel.ForeColor = Color.White;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblCaption);
            return card;
        }

        private async Task LoadReportAsync()
        {
            // Kiểm tra phân quyền phía Client trước khi gọi API
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                btnRunReport.Enabled = false;
                lblStatus.Text = "Đang tải báo cáo...";

                using var req = new HttpRequestMessage(HttpMethod.Get, $"reports/quick?date={dtpReportDate.Value:yyyy-MM-dd}");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

                using var res = await ApiClientService.Client.SendAsync(req);
                if (res.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = "Phiên đăng nhập hết hạn.";
                    return;
                }
                if (res.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Chỉ Admin mới có quyền truy cập báo cáo tài chính!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    lblStatus.Text = "Không đủ quyền truy cập.";
                    return;
                }

                res.EnsureSuccessStatusCode();
                var data = await res.Content.ReadFromJsonAsync<ReportDto>() ?? new ReportDto();

                lblTotalOrders.Text = $"{data.TotalOrders:N0}";
                lblTotalRevenue.Text = $"{data.TotalRevenue:N0} đ";
                lblBestSeller.Text = string.IsNullOrWhiteSpace(data.BestSeller) ? "Chưa có dữ liệu" : data.BestSeller;
                lblStatus.Text = $"Đã cập nhật lúc {DateTime.Now:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Không thể tải báo cáo.";
                MessageBox.Show("Không tải được báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        private sealed class ReportDto
        {
            public int TotalOrders { get; set; }
            public decimal TotalRevenue { get; set; }
            public string? BestSeller { get; set; }
        }
    }
}
