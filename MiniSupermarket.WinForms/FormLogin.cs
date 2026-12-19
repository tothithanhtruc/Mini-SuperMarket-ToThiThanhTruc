
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "ĐANG ĐĂNG NHẬP...";

                bool loginSuccess = await ApiClientService.LoginAsync(
                    username,
                    password
                );

                if (loginSuccess &&
                    !string.IsNullOrEmpty(SessionManager.JwtToken))
                {
                    MessageBox.Show(
                        $"Đăng nhập thành công!\nQuyền: {SessionManager.CurrentRole}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    Hide();
                    using (var mainForm = new FormMainShell(SessionManager.CurrentUsername, SessionManager.CurrentRole))
                        mainForm.ShowDialog();
                    SessionManager.Clear();
                    txtPass.Clear();
                    Show();
                    txtPass.Focus();
                }
                else
                {
                    MessageBox.Show(
                        "Sai tài khoản hoặc mật khẩu!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối đến Server!\n" + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            }
        }
    }
}
