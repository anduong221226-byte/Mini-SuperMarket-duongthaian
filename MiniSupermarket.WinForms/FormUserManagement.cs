using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new();
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtPassword = new();
        private readonly ComboBox cboRole = new();
        private readonly Button btnAddUser = new();
        private readonly Button btnResetPassword = new();
        private readonly Button btnToggleLock = new();

        public FormUserManagement()
        {
            BuildUi();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            Load += async (s, e) => await LoadUsersAsync();
        }

        private void BuildUi()
        {
            Text = "FormUserManagement";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 245, 247);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            Controls.Add(layout);

            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Username", Width = 130 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Vai trò", Width = 100 });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Hoạt động", Width = 80 });
            layout.Controls.Add(dgvUsers, 0, 0);

            var right = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 0, 0, 0) };
            foreach (var c in new Control[] { txtUsername, txtFullName, txtPassword, cboRole }) c.Width = 260;
            txtPassword.UseSystemPasswordChar = true;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            Add(right, "Tên đăng nhập", txtUsername);
            Add(right, "Họ và tên", txtFullName);
            Add(right, "Mật khẩu (tạo mới / đặt lại)", txtPassword);
            Add(right, "Vai trò", cboRole);

            btnAddUser.Text = "Thêm tài khoản";
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnToggleLock.Text = "Khóa / Mở khóa";
            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;
            var btns = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0), WrapContents = true, Width = 270 };
            foreach (var b in new[] { btnAddUser, btnResetPassword, btnToggleLock }) { b.AutoSize = true; btns.Controls.Add(b); }
            right.Controls.Add(btns);
            layout.Controls.Add(right, 1, 0);
        }

        private static void Add(FlowLayoutPanel host, string caption, Control c)
        {
            host.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(3, 8, 3, 0), ForeColor = Color.DimGray });
            host.Controls.Add(c);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                dgvUsers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private UserDto? SelectedUser() => dgvUsers.CurrentRow?.DataBoundItem as UserDto;

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };
            var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear(); txtPassword.Clear(); txtFullName.Clear();
            }
            else MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // LƯU Ý: endpoint dưới đây là phỏng đoán, hãy đổi cho khớp API Backend của bạn.
        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            var u = SelectedUser();
            if (u == null || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Chọn một tài khoản và nhập mật khẩu mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var res = await ApiClientService.Client.PutAsJsonAsync($"users/{u.Id}/reset-password", new { NewPassword = txtPassword.Text.Trim() });
            MessageBox.Show(res.IsSuccessStatusCode ? "Đã đặt lại mật khẩu!" : "Đặt lại mật khẩu thất bại!", "Thông báo",
                MessageBoxButtons.OK, res.IsSuccessStatusCode ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (res.IsSuccessStatusCode) txtPassword.Clear();
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            var u = SelectedUser();
            if (u == null) return;
            if (string.Equals(u.Username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var res = await ApiClientService.Client.PutAsJsonAsync($"users/{u.Id}/toggle-lock", new { IsActive = !u.IsActive });
            if (res.IsSuccessStatusCode) await LoadUsersAsync();
            else MessageBox.Show("Thao tác thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
