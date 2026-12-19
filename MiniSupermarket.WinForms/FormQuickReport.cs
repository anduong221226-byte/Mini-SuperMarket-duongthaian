using System;
using System.Drawing;
using System.Net.Http.Json;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    /// <summary>Báo cáo doanh thu nhanh. Chỉ Admin (khóa 2 lớp: ẩn nút + kiểm tra ngay trong form).</summary>
    public class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new();
        private readonly Button btnRunReport = new();
        private readonly Label lblTotalOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblBestSeller = new();

        public FormQuickReport()
        {
            BuildUi();
            Load += (s, e) =>
            {
                if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Close();
                }
            };
        }

        private void BuildUi()
        {
            Text = "FormQuickReport";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 245, 247);

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Width = 160;
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.AutoSize = true;
            btnRunReport.Click += btnRunReport_Click;
            top.Controls.Add(dtpReportDate);
            top.Controls.Add(btnRunReport);

            var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 150, ColumnCount = 3, Padding = new Padding(10) };
            for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            cards.Controls.Add(MakeCard("Tổng số hóa đơn", lblTotalOrders, Color.FromArgb(41, 100, 180)), 0, 0);
            cards.Controls.Add(MakeCard("Tổng doanh thu", lblTotalRevenue, Color.FromArgb(25, 135, 84)), 1, 0);
            cards.Controls.Add(MakeCard("Mặt hàng bán chạy nhất", lblBestSeller, Color.FromArgb(214, 120, 20)), 2, 0);

            Controls.Add(cards);
            Controls.Add(top);
        }

        private static Panel MakeCard(string caption, Label value, Color color)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(6) };
            var cap = new Label { Text = caption, ForeColor = Color.White, Dock = DockStyle.Top, Height = 32, Padding = new Padding(10, 8, 0, 0) };
            value.Text = "—";
            value.ForeColor = Color.White;
            value.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleCenter;
            p.Controls.Add(value);
            p.Controls.Add(cap);
            return p;
        }

        // LƯU Ý: endpoint "reports/quick?date=yyyy-MM-dd" là phỏng đoán, hãy đổi cho khớp Backend của bạn.
        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            try
            {
                var r = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(
                    $"reports/quick?date={dtpReportDate.Value:yyyy-MM-dd}");
                if (r == null) return;
                lblTotalOrders.Text = r.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{r.TotalRevenue:N0} đ";
                lblBestSeller.Text = string.IsNullOrWhiteSpace(r.BestSeller) ? "Chưa có" : r.BestSeller;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
