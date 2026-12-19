namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                bool ok = await ApiClientService.LoginAsync(username, password);
                if (ok)
                {
                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var mainForm = new FormMainShell(); // Buổi 4: khung Single-Form Shell thay cho FormMain
                    this.Hide();
                    mainForm.ShowDialog();

                    if (mainForm.LoggedOut)
                    {
                        // Đăng xuất: quay lại màn hình đăng nhập, xóa thông tin cũ
                        txtUser.Clear();
                        txtPass.Clear();
                        this.Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        this.Close(); // Tắt bằng nút X -> đóng ứng dụng
                    }
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnLogin.Enabled = true;
            }
        }
    }
}
