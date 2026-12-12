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
            ClientSize = new Size(360, 290);

            var lblRole = new Label
            {
                Text = $"Vai trò hiện tại: {SessionManager.CurrentRole}",
                Location = new Point(60, 12),
                Size = new Size(240, 22),
                Font = new Font(Font, FontStyle.Bold)
            };
            var btnCategory = new Button { Text = SessionManager.IsCustomer ? "Xem Nhóm hàng" : "Quản lý Nhóm hàng", Location = new Point(60, 45), Size = new Size(240, 45) };
            var btnCustomer = new Button { Text = "Quản lý Khách hàng", Location = new Point(60, 105), Size = new Size(240, 45) };
            var btnLogout = new Button { Text = "Đăng xuất", Location = new Point(60, 215), Size = new Size(240, 45) };

            // Phân quyền giao diện: Customer không được vào phân hệ Quản lý Khách hàng (API cũng trả 403)
            if (SessionManager.IsCustomer)
            {
                btnCustomer.Enabled = false;
                btnCustomer.Text = "Quản lý Khách hàng (Admin/Cashier)";
            }

            // Show(this): form con thuộc FormMain -> tự đóng theo khi đăng xuất
            btnCategory.Click += (s, e) => new FormCategoryManagement().Show(this);
            btnCustomer.Click += (s, e) => new FormCustomerManagement().Show(this);
            btnLogout.Click += (s, e) => Logout();

            Controls.Add(lblRole);
            Controls.Add(btnCategory);
            Controls.Add(btnCustomer);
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
