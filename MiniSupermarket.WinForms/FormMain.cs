namespace MiniSupermarket.WinForms
{
    // Form menu chính (tạo bằng code): hiển thị theo vai trò + nút Đăng xuất
    public class FormMain : Form
    {
        // true khi người dùng bấm "Đăng xuất" (khác với việc tắt cửa sổ bằng nút X)
        public bool LoggedOut { get; private set; }

        public FormMain()
        {
            Text = $"Mini Supermarket - Menu chính ({SessionManager.CurrentRole})";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(360, 350);

            var lblRole = new Label
            {
                Text = $"Vai trò hiện tại: {SessionManager.CurrentRole}",
                Location = new Point(60, 12),
                Size = new Size(240, 22),
                Font = new Font(Font, FontStyle.Bold)
            };
            var btnCategory = new Button { Text = SessionManager.IsCustomer ? "Xem Nhóm hàng" : "Quản lý Nhóm hàng", Location = new Point(60, 45), Size = new Size(240, 45) };
            var btnCustomer = new Button { Text = "Quản lý Khách hàng", Location = new Point(60, 105), Size = new Size(240, 45) };
            var btnAdmin = new Button { Text = "Bảng điều khiển Admin", Location = new Point(60, 165), Size = new Size(240, 45) };
            var btnLogout = new Button { Text = "Đăng xuất", Location = new Point(60, 275), Size = new Size(240, 45) };

            // Chỉ Admin được dùng chức năng quản trị (API /categories/admin-dashboard trả 403 với role khác)
            if (!SessionManager.IsAdmin)
            {
                btnAdmin.Enabled = false;
                btnAdmin.Text = "Bảng điều khiển (Chỉ Admin)";
            }

            // Phân quyền giao diện: Customer không được vào phân hệ Quản lý Khách hàng (API cũng trả 403)
            if (SessionManager.IsCustomer)
            {
                btnCustomer.Enabled = false;
                btnCustomer.Text = "Quản lý Khách hàng (Admin/Cashier)";
            }

            // Show(this): form con thuộc FormMain -> tự đóng theo khi đăng xuất
            btnCategory.Click += (s, e) => new FormCategoryManagement().Show(this);
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show(this);
            btnAdmin.Click += async (s, e) =>
            {
                try
                {
                    string json = await ApiClientService.GetDataWithTokenAsync("categories/admin-dashboard");
                    using var doc = System.Text.Json.JsonDocument.Parse(json);
                    MessageBox.Show(doc.RootElement.GetProperty("message").GetString(), "Admin",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            btnLogout.Click += (s, e) => Logout();

            Controls.Add(lblRole);
            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);
            Controls.Add(btnAdmin);
            Controls.Add(btnLogout);
        }

        private void Logout()
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            SessionManager.Clear(); // Xóa Token + Role khỏi phiên làm việc
            LoggedOut = true;
            Close();                // Đóng luôn các form con đang mở
        }
    }
}
