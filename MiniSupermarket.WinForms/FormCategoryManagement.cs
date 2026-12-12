using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // HttpClient gắn sẵn Bearer Token lấy từ SessionManager (đăng nhập xong mới mở Form này)
        private readonly HttpClient _client;

        // Phân trang
        private const int PageSize = 3;      // số dòng mỗi trang (đổi tùy ý)
        private int _page = 1;
        private string _keyword = string.Empty;
        private PagerBar _pager = null!;

        // Cấu hình HttpClient có gắn kèm Token bảo mật (Bearer Authentication)
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri(ApiClientService.BaseUrl) };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        public FormCategoryManagement()
        {
            InitializeComponent();
            _client = GetAuthenticatedClient();
            _pager = new PagerBar(this,
                async () => { _page--; await LoadDataAsync(); },
                async () => { _page++; await LoadDataAsync(); });
        }

        // Form vừa bật: tự động tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            this.Text = $"Quản lý Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

            // Phân quyền giao diện: Customer chỉ xem; Admin và Cashier được thêm/sửa/xóa
            if (SessionManager.IsCustomer)
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                this.Text = "Xem Nhóm hàng (Khách hàng - chỉ đọc)";
            }

            await LoadDataAsync();
        }

        // Gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                string url = string.IsNullOrEmpty(_keyword)
                    ? $"categories?page={_page}&pageSize={PageSize}"
                    : $"categories/search?keyword={Uri.EscapeDataString(_keyword)}&page={_page}&pageSize={PageSize}";

                var result = await _client.GetFromJsonAsync<PagedResultDto<CategoryDto>>(url);
                if (result == null) return;

                // Xóa hết dòng ở trang cuối -> lùi về trang cuối còn dữ liệu
                int totalPages = Math.Max(1, result.TotalPages);
                if (_page > totalPages)
                {
                    _page = totalPages;
                    await LoadDataAsync();
                    return;
                }

                dgvCategories.DataSource = result.Items;
                _pager.Update(_page, totalPages, result.TotalCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Click một dòng: đưa dữ liệu lên các ô nhập để Sửa/Xóa
        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }

        // THÊM MỚI (POST)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            var newCat = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                var response = await _client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.DescribeErrorAsync(response, "Thêm mới thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CẬP NHẬT (PUT)
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                var response = await _client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.DescribeErrorAsync(response, "Cập nhật thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA (DELETE)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await _client.DeleteAsync($"categories/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.DescribeErrorAsync(response, "Xóa thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TÌM KIẾM (GET /api/categories/search?keyword=...)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            // Tìm kiếm mới -> về trang 1 (ô trống = xem toàn bộ)
            _keyword = txtKeyword.Text.Trim();
            _page = 1;
            await LoadDataAsync();
        }

        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }
    }

    // DTO hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
