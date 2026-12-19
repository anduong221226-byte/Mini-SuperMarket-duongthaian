using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public class FormProductManagement : Form
    {
        private List<ProductDto> _allProducts = new();

        private readonly TextBox txtSearchBarcode = new();
        private readonly ComboBox cboFilterCategory = new();
        private readonly Button btnSearch = new();
        private readonly DataGridView dgvProducts = new();

        private readonly TextBox txtId = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductName = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly NumericUpDown nudStock = new();
        private readonly ComboBox cboCategory = new();
        private readonly Button btnLoad = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private readonly Button btnDelete = new();

        public FormProductManagement()
        {
            BuildUi();
            Load += FormProductManagement_Load;
        }

        private void BuildUi()
        {
            Text = "FormProductManagement";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(244, 245, 247);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(10) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);

            // Thanh trên
            var top = new FlowLayoutPanel { Dock = DockStyle.Fill };
            txtSearchBarcode.Width = 220;
            txtSearchBarcode.PlaceholderText = "Tìm theo mã vạch...";
            cboFilterCategory.Width = 200;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.AutoSize = true;
            btnSearch.Click += (s, e) => ApplyFilter();
            top.Controls.AddRange(new Control[] { txtSearchBarcode, cboFilterCategory, btnSearch });
            layout.Controls.Add(top, 0, 0);
            layout.SetColumnSpan(top, 2);

            // Lưới trung tâm
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 70 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã vạch", Width = 130 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", DataPropertyName = "Price", HeaderText = "Đơn giá", Width = 100, DefaultCellStyle = { Format = "N0" } });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "StockQuantity", DataPropertyName = "StockQuantity", HeaderText = "Tồn kho", Width = 80 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", Width = 130 });
            dgvProducts.CellClick += dgvProducts_CellClick;
            layout.Controls.Add(dgvProducts, 0, 1);

            // Chi tiết phải
            var detail = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 0, 0, 0) };
            txtId.ReadOnly = true;
            foreach (var c in new Control[] { txtId, txtBarcode, txtProductName, nudPrice, nudStock, cboCategory }) c.Width = 260;
            nudPrice.Maximum = 1_000_000_000; nudPrice.ThousandsSeparator = true;
            nudStock.Maximum = 1_000_000;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            AddField(detail, "ID", txtId);
            AddField(detail, "Mã vạch", txtBarcode);
            AddField(detail, "Tên sản phẩm", txtProductName);
            AddField(detail, "Đơn giá", nudPrice);
            AddField(detail, "Tồn kho", nudStock);
            AddField(detail, "Nhóm hàng", cboCategory);

            btnLoad.Text = "Tải lại"; btnAdd.Text = "Thêm"; btnUpdate.Text = "Sửa"; btnDelete.Text = "Xóa";
            var btns = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 12, 0, 0) };
            foreach (var b in new[] { btnLoad, btnAdd, btnUpdate, btnDelete }) { b.AutoSize = true; btns.Controls.Add(b); }
            btnLoad.Click += async (s, e) => { await LoadCategoriesAsync(); await LoadProductsAsync(); };
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            detail.Controls.Add(btns);
            layout.Controls.Add(detail, 1, 1);
        }

        private static void AddField(FlowLayoutPanel host, string caption, Control c)
        {
            host.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(3, 8, 3, 0), ForeColor = Color.DimGray });
            host.Controls.Add(c);
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();

                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                var filter = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filter.AddRange(categories);
                cboFilterCategory.DataSource = filter;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<ProductDto> q = _allProducts;
            var kw = txtSearchBarcode.Text.Trim();
            if (kw.Length > 0) q = q.Where(p => p.Barcode.Contains(kw, StringComparison.OrdinalIgnoreCase));
            if (cboFilterCategory.SelectedValue is int cid && cid > 0) q = q.Where(p => p.CategoryId == cid);
            dgvProducts.DataSource = q.ToList();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString();
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            nudPrice.Value = Convert.ToDecimal(row.Cells["Price"].Value ?? 0);
            nudStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0);
            if (row.DataBoundItem is ProductDto p) cboCategory.SelectedValue = p.CategoryId;
        }

        // Body gửi lên API (ProductRequest). Không có ProductId: ID lấy từ URL khi sửa, tự tăng khi thêm.
        private object BuildPayload() => new
        {
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = cboCategory.SelectedValue is int c ? c : 0
        };

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Mã vạch và tên sản phẩm không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            var res = await ApiClientService.Client.PostAsJsonAsync("products", BuildPayload());
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await ApiClientService.DescribeErrorAsync(res, "Thêm sản phẩm thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || !ValidateInputs()) return;
            int id = int.Parse(txtId.Text);
            var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", BuildPayload());
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else MessageBox.Show(await ApiClientService.DescribeErrorAsync(res, "Cập nhật thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await ApiClientService.DescribeErrorAsync(res, "Xóa thất bại!"), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear();
            nudPrice.Value = 0; nudStock.Value = 0;
        }
    }
}
