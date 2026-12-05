
namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlMain;
        private Panel pnlLogin;
        private Label lblLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblFooter;
        private Label lblBrand;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlMain = new Panel();
            pnlLogin = new Panel();
            lblLogo = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            lblFooter = new Label();
            lblBrand = new Label();

            pnlMain.SuspendLayout();
            pnlLogin.SuspendLayout();
            SuspendLayout();

            // FormLogin
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            BackColor = Color.FromArgb(15, 32, 55);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSupermarket - Đăng nhập";
            Font = new Font("Segoe UI", 10F);

            // pnlMain
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = Color.FromArgb(15, 32, 55);

            // lblBrand
            lblBrand.Text = "MINI SUPERMARKET";
            lblBrand.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(85, 75);

            // lblLogo
            lblLogo.Text = "M";
            lblLogo.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.BackColor = Color.FromArgb(37, 99, 235);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Size = new Size(85, 85);
            lblLogo.Location = new Point(455, 65);

            // pnlLogin
            pnlLogin.BackColor = Color.White;
            pnlLogin.Size = new Size(450, 410);
            pnlLogin.Location = new Point(275, 175);

            // lblTitle
            lblTitle.Text = "ĐĂNG NHẬP";
            lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(25, 45, 75);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(105, 35);

            // lblSubtitle
            lblSubtitle.Text = "Chào mừng bạn đến với hệ thống quản lý";
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(66, 83);

            // lblUser
            lblUser.Text = "TÀI KHOẢN";
            lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(60, 70, 85);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(48, 135);

            // txtUser
            txtUser.Font = new Font("Segoe UI", 12F);
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Size = new Size(350, 38);
            txtUser.Location = new Point(48, 162);
            txtUser.PlaceholderText = "Nhập tên tài khoản";

            // lblPass
            lblPass.Text = "MẬT KHẨU";
            lblPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(60, 70, 85);
            lblPass.AutoSize = true;
            lblPass.Location = new Point(48, 218);

            // txtPass
            txtPass.Font = new Font("Segoe UI", 12F);
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Size = new Size(350, 38);
            txtPass.Location = new Point(48, 245);
            txtPass.UseSystemPasswordChar = true;
            txtPass.PlaceholderText = "Nhập mật khẩu";

            // btnLogin
            btnLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Size = new Size(350, 48);
            btnLogin.Location = new Point(48, 310);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // lblFooter
            lblFooter.Text = "© 2026 MINI SUPERMARKET";
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(180, 195, 215);
            lblFooter.AutoSize = true;
            lblFooter.Location = new Point(400, 610);

            // Thêm control vào pnlLogin
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblUser);
            pnlLogin.Controls.Add(txtUser);
            pnlLogin.Controls.Add(lblPass);
            pnlLogin.Controls.Add(txtPass);
            pnlLogin.Controls.Add(btnLogin);

            // Thêm control vào pnlMain
            pnlMain.Controls.Add(lblBrand);
            pnlMain.Controls.Add(lblLogo);
            pnlMain.Controls.Add(pnlLogin);
            pnlMain.Controls.Add(lblFooter);

            Controls.Add(pnlMain);

            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }
    }
}
