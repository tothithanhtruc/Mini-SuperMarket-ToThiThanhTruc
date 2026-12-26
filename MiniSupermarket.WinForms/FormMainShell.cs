using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Màu giao diện
        private readonly Color sidebarColor = Color.FromArgb(24, 30, 48);
        private readonly Color activeColor = Color.FromArgb(41, 100, 180);
        private readonly Color contentColor = Color.FromArgb(244, 245, 247);

        // Các thành phần giao diện
        private Panel panelSidebar = null!;
        private Panel panelTopHeader = null!;
        private Panel panelMainContent = null!;
        private Panel panelUserFooter = null!;

        private Label lblLogo = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;

        private Button btnPOS = null!;
        private Button btnOrders = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Button btnLogout = null!;

        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;

        // Thông tin người đăng nhập
        private readonly string _username;
        private readonly string _role;

        // Constructor mặc định (lấy từ SessionManager nếu có)
        public FormMainShell()
            : this(
                string.IsNullOrWhiteSpace(SessionManager.CurrentUsername) ? "admin" : SessionManager.CurrentUsername,
                string.IsNullOrWhiteSpace(SessionManager.CurrentRole) ? "Admin" : SessionManager.CurrentRole)
        {
        }

        // Constructor nhận thông tin tài khoản sau khi đăng nhập
        public FormMainShell(string username, string role)
        {
            _username = username;
            _role = role;

            // Đồng bộ phiên đăng nhập khi khởi tạo trực tiếp
            SessionManager.CurrentUsername = username;
            SessionManager.CurrentRole = role;

            InitializeShell();
            Load += FormMainShell_Load;
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
            PositionUserInfo();

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            ApplyRolePermissions(SessionManager.CurrentRole);

            // 3. Mở màn hình mặc định tương ứng với vai trò
            if (!IsDisposed)
            {
                OpenDefaultScreenByRole(SessionManager.CurrentRole);
            }
        }

        // Khởi tạo giao diện Shell đơn khung
        private void InitializeShell()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Size = new Size(1280, 720);
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            CreateSidebar();
            CreateHeader();
            CreateMainContent();

            Resize += (_, _) => LayoutShell();
            LayoutShell();
        }

        // Đặt Header và vùng nghiệp vụ bên phải Sidebar để tránh chồng lấp
        private void LayoutShell()
        {
            const int sidebarWidth = 230;
            const int headerHeight = 60;

            panelSidebar.SetBounds(0, 0, sidebarWidth, ClientSize.Height);
            panelTopHeader.SetBounds(sidebarWidth, 0, Math.Max(0, ClientSize.Width - sidebarWidth), headerHeight);
            panelMainContent.SetBounds(
                sidebarWidth,
                headerHeight,
                Math.Max(0, ClientSize.Width - sidebarWidth),
                Math.Max(0, ClientSize.Height - headerHeight));

            panelMainContent.SendToBack();
            panelTopHeader.BringToFront();
            panelSidebar.BringToFront();
            PositionUserInfo();
        }

        private void PositionUserInfo()
        {
            if (panelTopHeader == null || lblUserInfo == null) return;
            lblUserInfo.Location = new Point(
                Math.Max(20, panelTopHeader.ClientSize.Width - lblUserInfo.Width - 20),
                20);
        }

        // Tạo thanh điều hướng bên trái
        private void CreateSidebar()
        {
            panelSidebar = new Panel
            {
                Dock = DockStyle.None,
                Width = 230,
                BackColor = sidebarColor
            };
            Controls.Add(panelSidebar);

            // Logo
            lblLogo = new Label
            {
                Text = "🛒 MiniMart POS",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(18, 22)
            };
            panelSidebar.Controls.Add(lblLogo);

            // Các nút menu điều hướng
            btnPOS = CreateMenuButton("🛒  Bán hàng (POS)", 90);
            btnOrders = CreateMenuButton("🧾  Hóa đơn & Chi tiết", 140);
            btnCategory = CreateMenuButton("📁  Quản lý Danh mục", 190);
            btnProduct = CreateMenuButton("📦  Quản lý Sản phẩm", 240);
            btnCustomer = CreateMenuButton("👥  Quản lý Khách hàng", 290);
            btnReports = CreateMenuButton("📊  Báo cáo Doanh thu", 340);
            btnUserManage = CreateMenuButton("🛡  Quản trị Tài khoản", 390);

            btnPOS.Click += btnPOS_Click;
            btnOrders.Click += btnOrders_Click;
            btnCategory.Click += btnCategory_Click;
            btnProduct.Click += btnProduct_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnReports.Click += btnReports_Click;
            btnUserManage.Click += btnUserManage_Click;

            // Đường phân cách nhẹ phía trên footer
            var separator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(48, 58, 86)
            };
            panelSidebar.Controls.Add(separator);

            // Khu vực đăng xuất ở đáy Sidebar
            panelUserFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = sidebarColor
            };
            panelSidebar.Controls.Add(panelUserFooter);

            btnLogout = new Button
            {
                Text = "🚪  Đăng xuất",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = sidebarColor,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(160, 45, 55);
            btnLogout.Click += btnLogout_Click;

            panelUserFooter.Controls.Add(btnLogout);
        }

        private Button CreateMenuButton(string text, int top)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(220, 45),
                Location = new Point(5, top),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = sidebarColor,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 48, 78);

            panelSidebar.Controls.Add(btn);
            return btn;
        }

        // Tạo Header trên cùng
        private void CreateHeader()
        {
            panelTopHeader = new Panel
            {
                Dock = DockStyle.None,
                Height = 60,
                BackColor = Color.White
            };
            Controls.Add(panelTopHeader);

            var borderBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            panelTopHeader.Controls.Add(borderBottom);

            lblTitle = new Label
            {
                Text = "BÀN LÀM VIỆC HỆ THỐNG",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                AutoSize = true,
                Location = new Point(20, 17)
            };
            panelTopHeader.Controls.Add(lblTitle);

            lblUserInfo = new Label
            {
                Text = $"Nhân viên: {_username} | Vai trò: [{_role}]",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            panelTopHeader.Controls.Add(lblUserInfo);

            panelTopHeader.Resize += (_, _) => PositionUserInfo();
        }

        // Tạo vùng hiển thị nội dung trung tâm
        private void CreateMainContent()
        {
            panelMainContent = new Panel
            {
                Dock = DockStyle.None,
                BackColor = contentColor
            };
            Controls.Add(panelMainContent);
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;                       // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                  // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;                      // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = sidebarColor;
                }
            }
            activeButton.BackColor = activeColor;
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            string normalizedRole = (role ?? string.Empty).Trim().ToUpperInvariant();

            switch (normalizedRole)
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnOrders.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnOrders.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnOrders.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show(
                        "Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
            }

            ArrangeSidebarButtons();
        }

        private void ArrangeSidebarButtons()
        {
            Button[] orderedButtons =
            {
                btnPOS,
                btnOrders,
                btnCategory,
                btnProduct,
                btnCustomer,
                btnReports,
                btnUserManage
            };

            int top = 90;
            foreach (var btn in orderedButtons)
            {
                if (!btn.Visible) continue;
                btn.Location = new Point(5, top);
                top += 50;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch ((role ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private static bool HasRole(params string[] allowedRoles)
        {
            string current = (SessionManager.CurrentRole ?? string.Empty).Trim();
            foreach (string allowed in allowedRoles)
            {
                if (string.Equals(current, allowed, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // 1. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền quản lý danh mục hàng hóa!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 2. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập màn hình bán hàng (POS)!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 2b. Tra cứu Hóa đơn & Chi tiết Đơn hàng (Admin & Cashier)
        private void btnOrders_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền xem hóa đơn và chi tiết đơn hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormOrderManagement(), "TRA CỨU HÓA ĐƠN & CHI TIẾT ĐƠN HÀNG", btnOrders);
        }

        // 3. Quản lý Sản phẩm (Admin & Warehouse: toàn quyền; Cashier: chỉ xem & tìm kiếm)
        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập sản phẩm và kho hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            string title = HasRole("Admin", "Warehouse")
                ? "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG"
                : "TRA CỨU THÔNG TIN SẢN PHẨM (CHỈ XEM)";
            OpenChildForm(new FormProductManagement(), title, btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền quản lý khách hàng thành viên!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin - Bảo vệ hai lớp Defense-in-Depth)
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Chỉ quản trị viên (Admin) mới được quản trị tài khoản!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.Clear();
                Close();
            }
        }
    }
}
