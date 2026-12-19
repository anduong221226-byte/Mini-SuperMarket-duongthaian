using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Khung Single-Form Shell: Sidebar trái + Header trên + Main Content nhúng Form con động.
    /// UI dựng bằng code (không cần file Designer).
    /// </summary>
    public class FormMainShell : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(24, 30, 48);
        private static readonly Color ActiveColor = Color.FromArgb(41, 100, 180);

        // true khi người dùng bấm "Đăng xuất" (FormLogin dựa vào cờ này để hiện lại màn hình đăng nhập)
        public bool LoggedOut { get; private set; }

        private Form? _activeForm = null;

        private readonly Panel panelSidebar = new();
        private readonly Panel panelTopHeader = new();
        private readonly Panel panelMainContent = new();
        private readonly Panel panelUserFooter = new();
        private readonly Label lblLogo = new();
        private readonly Label lblTitle = new();
        private readonly Label lblUserInfo = new();

        private readonly Button btnPOS = new();
        private readonly Button btnCategory = new();
        private readonly Button btnProduct = new();
        private readonly Button btnCustomer = new();
        private readonly Button btnReports = new();
        private readonly Button btnUserManage = new();
        private readonly Button btnLogout = new();

        public FormMainShell()
        {
            BuildUi();
            Load += FormMainShell_Load;
        }

        // ---------------------------------------------------------------- UI
        private void BuildUi()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            // Thứ tự Add quan trọng với Dock: Fill add đầu tiên, Sidebar add cuối.
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            Controls.Add(panelMainContent);

            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Padding = new Padding(15, 15, 0, 0);
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.AutoSize = true;
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Padding = new Padding(0, 20, 15, 0);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            Controls.Add(panelTopHeader);

            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = SidebarColor;

            // Footer (Bottom) add trước, rồi các nút Top theo thứ tự ĐẢO NGƯỢC, logo cuối cùng (nằm trên cùng).
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.BackColor = SidebarColor;
            StyleButton(btnLogout, "🚪 Đăng xuất");
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.Click += btnLogout_Click;
            panelUserFooter.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(panelUserFooter);

            AddNav(btnUserManage, "🛡 Quản trị Tài khoản", btnUserManage_Click);
            AddNav(btnReports, "📊 Báo cáo Doanh thu", btnReports_Click);
            AddNav(btnCustomer, "👥 Quản lý Khách hàng", btnCustomer_Click);
            AddNav(btnProduct, "📦 Quản lý Sản phẩm", btnProduct_Click);
            AddNav(btnCategory, "📁 Quản lý Danh mục", btnCategory_Click);
            AddNav(btnPOS, "🛒 Bán hàng (POS)", btnPOS_Click);

            lblLogo.Text = "🛒 MiniMart POS";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 70;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            panelSidebar.Controls.Add(lblLogo);

            Controls.Add(panelSidebar);
        }

        private void AddNav(Button btn, string text, EventHandler onClick)
        {
            StyleButton(btn, text);
            btn.Dock = DockStyle.Top;
            btn.Click += onClick;
            panelSidebar.Controls.Add(btn);
        }

        private static void StyleButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.BackColor = SidebarColor;
            btn.Height = 45;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
        }

        // ------------------------------------------------------- Load / RBAC
        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            Text = $"Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini - {SessionManager.CurrentRole}";
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";

            if (!ApplyRolePermissions(SessionManager.CurrentRole)) return;
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>Ẩn/hiện nút Sidebar theo vai trò. Trả về false nếu vai trò không hợp lệ.</summary>
        private bool ApplyRolePermissions(string? role)
        {
            switch ((role ?? string.Empty).ToUpperInvariant())
            {
                case "ADMIN":
                    SetVisible(true, true, true, true, true, true);
                    return true;
                case "CASHIER":
                    SetVisible(pos: true, category: false, product: false, customer: true, reports: false, users: false);
                    return true;
                case "WAREHOUSE":
                    SetVisible(pos: false, category: true, product: true, customer: false, reports: false, users: false);
                    return true;
                case "CUSTOMER":
                    // Vai trò của Buổi 3: Khách hàng chỉ được XEM nhóm hàng (nút Thêm/Sửa/Xóa tự khóa trong FormCategoryManagement)
                    SetVisible(pos: false, category: true, product: false, customer: false, reports: false, users: false);
                    return true;
                default:
                    SetVisible(false, false, false, false, false, false);
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    BeginInvoke(new Action(Close));
                    return false;
            }
        }

        private void SetVisible(bool pos, bool category, bool product, bool customer, bool reports, bool users)
        {
            btnPOS.Visible = pos;
            btnCategory.Visible = category;
            btnProduct.Visible = product;
            btnCustomer.Visible = customer;
            btnReports.Visible = reports;
            btnUserManage.Visible = users;
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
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
                case "CUSTOMER":
                    OpenChildForm(new FormCategoryManagement(), "XEM NHÓM HÀNG (CHỈ ĐỌC)", btnCategory);
                    break;
            }
        }

        // ---------------------------------------------------- Nhúng Form con
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            _activeForm?.Close();   // giải phóng form cũ
            _activeForm?.Dispose();

            HighlightActiveButton(senderButton);
            _activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.AutoScroll = true; // form cũ (Buổi 3) dùng tọa độ tuyệt đối -> có thanh cuộn nếu màn hình nhỏ

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn) btn.BackColor = SidebarColor;
            }
            activeButton.BackColor = ActiveColor;
        }

        // ------------------------------------- Kiểm tra quyền cấp Action (lớp 2)
        private static bool HasRole(params string[] allowed)
        {
            foreach (var r in allowed)
                if (string.Equals(SessionManager.CurrentRole, r, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static bool Guard(params string[] allowed)
        {
            if (HasRole(allowed)) return true;
            MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        // ------------------------------------------------------ Sự kiện nút
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!Guard("Admin", "Warehouse", "Customer")) return;
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!Guard("Admin", "Cashier")) return;
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!Guard("Admin", "Warehouse")) return;
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!Guard("Admin", "Cashier")) return;
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!Guard("Admin")) return;
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            SessionManager.Clear(); // xóa Token + Role + Username
            LoggedOut = true;
            Close();                // FormLogin (đang ẩn) sẽ hiện lại nhờ cờ LoggedOut
        }
    }
}
