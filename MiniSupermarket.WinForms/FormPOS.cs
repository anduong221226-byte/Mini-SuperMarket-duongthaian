using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public class FormPOS : Form
    {
        private readonly BindingList<CartItemDto> _cart = new();

        private readonly TextBox txtBarcode = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();

        public FormPOS()
        {
            BuildUi();
            SetupCartGrid();
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F9) { btnCheckout.PerformClick(); e.Handled = true; } };
            Shown += (s, e) => txtBarcode.Focus();
        }

        private void BuildUi()
        {
            Text = "FormPOS";
            BackColor = Color.FromArgb(244, 245, 247);
            Font = new Font("Segoe UI", 10F);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            Controls.Add(layout);

            // Khu vực trái: giỏ hàng
            var left = new Panel { Dock = DockStyle.Fill };
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.RowHeadersVisible = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            var barcodePanel = new Panel { Dock = DockStyle.Top, Height = 45 };
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Segoe UI", 14F);
            txtBarcode.PlaceholderText = "Quét mã vạch rồi nhấn Enter...";
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            barcodePanel.Controls.Add(txtBarcode);
            left.Controls.Add(dgvCart);
            left.Controls.Add(barcodePanel);
            layout.Controls.Add(left, 0, 0);

            // Khu vực phải: khách hàng & thanh toán
            var right = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, Padding = new Padding(15, 0, 0, 0)
            };
            right.Controls.Add(MakeCaption("SĐT khách hàng thân thiết"));
            txtCustomerPhone.Width = 280;
            txtCustomerPhone.Leave += async (s, e) => await LookupCustomerAsync();
            txtCustomerPhone.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LookupCustomerAsync(); }
            };
            right.Controls.Add(txtCustomerPhone);
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            right.Controls.Add(lblCustomerName);

            right.Controls.Add(MakeCaption("TỔNG TIỀN"));
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(200, 50, 50);
            right.Controls.Add(lblTotalAmount);

            right.Controls.Add(MakeCaption("Tiền khách đưa"));
            txtCashReceived.Width = 280;
            txtCashReceived.TextChanged += (s, e) => CalculateChange();
            right.Controls.Add(txtCashReceived);

            right.Controls.Add(MakeCaption("Tiền thừa trả khách"));
            lblChange.Text = "0 đ";
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            right.Controls.Add(lblChange);

            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Size = new Size(280, 55);
            btnCheckout.BackColor = Color.FromArgb(25, 135, 84);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Margin = new Padding(3, 20, 3, 5);
            btnCheckout.Click += btnCheckout_Click;
            right.Controls.Add(btnCheckout);

            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Size = new Size(280, 45);
            btnClearCart.BackColor = Color.FromArgb(200, 50, 50);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Click += (s, e) => { _cart.Clear(); UpdateCartDisplay(); txtBarcode.Focus(); };
            right.Controls.Add(btnClearCart);

            layout.Controls.Add(right, 1, 0);
        }

        private static Label MakeCaption(string text) =>
            new() { Text = text, AutoSize = true, Margin = new Padding(3, 12, 3, 2), ForeColor = Color.DimGray };

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110, DefaultCellStyle = { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120, DefaultCellStyle = { Format = "N0" } });
            dgvCart.DataSource = _cart;
        }

        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var res = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!res.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.DescribeErrorAsync(res, "Không tra cứu được sản phẩm!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var product = await res.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) return;

                var existing = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existing != null)
                {
                    existing.Quantity++;
                    _cart.ResetBindings();
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            lblTotalAmount.Text = $"{_cart.Sum(x => x.TotalPrice):N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text, out decimal cash))
            {
                decimal change = cash - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // Tra cứu khách hàng thân thiết theo SĐT (API customers/search - Admin/Cashier)
        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (phone.Length == 0) { lblCustomerName.Text = "Khách vãng lai"; return; }
            try
            {
                var res = await ApiClientService.Client.GetAsync($"customers/search?keyword={Uri.EscapeDataString(phone)}&page=1&pageSize=5");
                if (!res.IsSuccessStatusCode) { lblCustomerName.Text = "Không tra cứu được khách hàng"; return; }
                var paged = await res.Content.ReadFromJsonAsync<PagedResultDto<CustomerDto>>();
                var c = paged?.Items.FirstOrDefault(x => x.PhoneNumber == phone);
                lblCustomerName.Text = c != null
                    ? $"{c.CustomerName} - Hạng {c.MembershipRank} ({c.RewardPoints} điểm)"
                    : "Không tìm thấy thẻ - tính khách vãng lai";
            }
            catch { lblCustomerName.Text = "Không tra cứu được khách hàng"; }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công và đã in hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                    txtBarcode.Focus();
                }
                else
                {
                    MessageBox.Show(await ApiClientService.DescribeErrorAsync(response, "Thanh toán thất bại từ máy chủ!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
