
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Màu giao diện
        private readonly Color sidebarColor =
            Color.FromArgb(24, 30, 48);

        private readonly Color activeColor =
            Color.FromArgb(41, 100, 180);

        private readonly Color contentColor =
            Color.FromArgb(244, 245, 247);

        // Các thành phần giao diện
        private Panel panelSidebar;
        private Panel panelTopHeader;
        private Panel panelMainContent;
        private Panel panelFooter;

        private Label lblLogo;
        private Label lblTitle;
        private Label lblUserInfo;

        private Button btnPOS;
        private Button btnCategory;
        private Button btnProduct;
        private Button btnCustomer;
        private Button btnReports;
        private Button btnUserManage;
        private Button btnLogout;

        private Form activeForm;

        // Thông tin người đăng nhập
        private string username;
        private string role;

        // Constructor mặc định
        public FormMainShell()
            : this("Admin", "Admin")
        {
        }

        // Constructor nhận thông tin tài khoản
        public FormMainShell(string username, string role)
        {
            this.username = username;
            this.role = role;

            InitializeShell();
            ApplyRolePermissions();
            OpenDefaultScreen();
        }

        // Khởi tạo giao diện
        private void InitializeShell()
        {
            this.Text =
                "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";

            this.Size = new Size(1280, 720);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            CreateSidebar();
            CreateHeader();
            CreateMainContent();
            Resize += (_, _) => LayoutShell();
            LayoutShell();
        }

        // Đặt Header và vùng nghiệp vụ bên phải Sidebar để các Form con
        // không bị Sidebar che khi được nhúng vào panelMainContent.
        private void LayoutShell()
        {
            if (panelSidebar == null || panelTopHeader == null || panelMainContent == null) return;

            const int sidebarWidth = 230;
            const int headerHeight = 60;
            panelSidebar.SetBounds(0, 0, sidebarWidth, ClientSize.Height);
            panelTopHeader.SetBounds(sidebarWidth, 0, Math.Max(0, ClientSize.Width - sidebarWidth), headerHeight);
            panelMainContent.SetBounds(sidebarWidth, headerHeight,
                Math.Max(0, ClientSize.Width - sidebarWidth), Math.Max(0, ClientSize.Height - headerHeight));
            panelSidebar.BringToFront();
            panelTopHeader.BringToFront();
            panelMainContent.SendToBack();
            panelSidebar.BringToFront();
        }

        // Tạo thanh Sidebar
        private void CreateSidebar()
        {
            panelSidebar = new Panel();

            panelSidebar.Dock = DockStyle.None;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = sidebarColor;

            this.Controls.Add(panelSidebar);

            // Logo
            lblLogo = new Label();

            lblLogo.Text = "MiniMart POS";
            lblLogo.Font = new Font(
                "Segoe UI", 16, FontStyle.Bold);

            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            lblLogo.Location = new Point(20, 25);

            panelSidebar.Controls.Add(lblLogo);

            // Các nút chức năng
            btnPOS = CreateMenuButton(
                "Bán hàng (POS)", 100);

            btnCategory = CreateMenuButton(
                "Quản lý Danh mục", 150);

            btnProduct = CreateMenuButton(
                "Quản lý Sản phẩm", 200);

            btnCustomer = CreateMenuButton(
                "Quản lý Khách hàng", 250);

            btnReports = CreateMenuButton(
                "Báo cáo Doanh thu", 300);

            btnUserManage = CreateMenuButton(
                "Quản trị Tài khoản", 350);

            btnPOS.Click += (s, e) =>
                OpenChildForm("FormPOS",
                    "BÁN HÀNG (POS)", btnPOS);

            btnCategory.Click += (s, e) =>
                OpenChildForm("FormCategoryManagement",
                    "QUẢN LÝ DANH MỤC", btnCategory);

            btnProduct.Click += (s, e) =>
                OpenChildForm("FormProductManagement",
                    "QUẢN LÝ SẢN PHẨM", btnProduct);

            btnCustomer.Click += (s, e) =>
                OpenChildForm("FormCustomerManagement",
                    "QUẢN LÝ KHÁCH HÀNG", btnCustomer);

            btnReports.Click += (s, e) =>
                OpenChildForm("FormQuickReport",
                    "BÁO CÁO DOANH THU", btnReports);

            btnUserManage.Click += (s, e) =>
                OpenChildForm("FormUserManagement",
                    "QUẢN TRỊ TÀI KHOẢN", btnUserManage);

            // Khu vực đăng xuất
            panelFooter = new Panel();

            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Height = 65;
            panelFooter.BackColor = sidebarColor;

            panelSidebar.Controls.Add(panelFooter);

            btnLogout = new Button();

            btnLogout.Text = "Đăng xuất";
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = sidebarColor;
            btnLogout.Font = new Font("Segoe UI", 10);

            btnLogout.Click += btnLogout_Click;

            panelFooter.Controls.Add(btnLogout);
        }

        // Tạo nút menu
        private Button CreateMenuButton(
            string text, int top)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Size = new Size(220, 45);
            btn.Location = new Point(5, top);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.ForeColor = Color.White;
            btn.BackColor = sidebarColor;

            btn.Font = new Font("Segoe UI", 10);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Cursor = Cursors.Hand;

            panelSidebar.Controls.Add(btn);

            return btn;
        }

        // Tạo Header
        private void CreateHeader()
        {
            panelTopHeader = new Panel();

            panelTopHeader.Dock = DockStyle.None;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;

            this.Controls.Add(panelTopHeader);

            lblTitle = new Label();

            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = new Font(
                "Segoe UI", 14, FontStyle.Bold);

            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 17);

            panelTopHeader.Controls.Add(lblTitle);

            lblUserInfo = new Label();

            lblUserInfo.Text =
                "Nhân viên: " + username +
                " | Vai trò: " + role;

            lblUserInfo.Font =
                new Font("Segoe UI", 10);

            lblUserInfo.AutoSize = true;
            lblUserInfo.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            panelTopHeader.Controls.Add(lblUserInfo);

            panelTopHeader.Resize += (s, e) =>
            {
                lblUserInfo.Location = new Point(
                    panelTopHeader.ClientSize.Width
                    - lblUserInfo.Width - 20,
                    22
                );
            };

            lblUserInfo.Location = new Point(
                800, 22);
        }

        // Tạo vùng nội dung
        private void CreateMainContent()
        {
            panelMainContent = new Panel();

            panelMainContent.Dock = DockStyle.None;
            panelMainContent.BackColor = contentColor;

            this.Controls.Add(panelMainContent);

            // Màn hình chào mừng
            ShowWelcomeScreen();
        }

        // Hiển thị màn hình chào mừng
        private void ShowWelcomeScreen()
        {
            panelMainContent.Controls.Clear();

            Label lblWelcome = new Label();

            lblWelcome.Text =
                "CHÀO MỪNG ĐẾN VỚI HỆ THỐNG MINIMART POS";

            lblWelcome.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);

            lblWelcome.ForeColor =
                Color.FromArgb(24, 30, 48);

            lblWelcome.AutoSize = true;

            lblWelcome.Location = new Point(100, 100);

            panelMainContent.Controls.Add(lblWelcome);
        }

        // Nhúng Form con
        private void OpenChildForm(
            string formName,
            string title,
            Button selectedButton)
        {
            HighlightActiveButton(selectedButton);

            // Đóng Form đang mở
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }

            panelMainContent.Controls.Clear();

            lblTitle.Text = title;

            // Tìm Form theo tên
            Type formType = Assembly.GetExecutingAssembly()
                .GetType("MiniSupermarket.WinForms." + formName);

            if (formType != null &&
                typeof(Form).IsAssignableFrom(formType))
            {
                try
                {
                    Form childForm =
                        Activator.CreateInstance(formType) as Form;

                    if (childForm != null)
                    {
                        activeForm = childForm;

                        childForm.TopLevel = false;
                        childForm.FormBorderStyle =
                            FormBorderStyle.None;

                        childForm.Dock = DockStyle.Fill;

                        panelMainContent.Controls.Add(childForm);

                        childForm.Show();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể mở màn hình: " + ex.Message);
                }
            }

            // Nếu Form chưa tồn tại
            Label lblMessage = new Label();

            lblMessage.Text =
                "Màn hình " + title +
                "\n\nChức năng đang được xây dựng.";

            lblMessage.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(100, 100);

            panelMainContent.Controls.Add(lblMessage);
        }

        // Đổi màu nút đang chọn
        private void HighlightActiveButton(
            Button activeButton)
        {
            Button[] buttons =
            {
                btnPOS,
                btnCategory,
                btnProduct,
                btnCustomer,
                btnReports,
                btnUserManage
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = sidebarColor;
            }

            activeButton.BackColor = activeColor;
        }

        // Phân quyền giao diện
        private void ApplyRolePermissions()
        {
            string currentRole =
                role.Trim().ToUpperInvariant();

            btnPOS.Visible = false;
            btnCategory.Visible = false;
            btnProduct.Visible = false;
            btnCustomer.Visible = false;
            btnReports.Visible = false;
            btnUserManage.Visible = false;

            switch (currentRole)
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    break;

                case "WAREHOUSE":
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show(
                        "Vai trò tài khoản không hợp lệ!");

                    this.Close();
                    break;
            }
        }

        // Màn hình mặc định
        private void OpenDefaultScreen()
        {
            switch (role.Trim().ToUpperInvariant())
            {
                case "ADMIN":
                    btnCategory.PerformClick();
                    break;

                case "CASHIER":
                    btnPOS.PerformClick();
                    break;

                case "WAREHOUSE":
                    btnProduct.PerformClick();
                    break;
            }
        }

        // Đăng xuất
        private void btnLogout_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (activeForm != null)
                {
                    activeForm.Close();
                    activeForm.Dispose();
                    activeForm = null;
                }

                this.Close();
            }
        }
    }
}
