using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/categories
    [ApiController]
    [Authorize] // Có Token hợp lệ (mọi role, kể cả Customer) mới XEM được; thêm/sửa/xóa có [Authorize(Roles)] riêng bên dưới
    public class CategoriesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ RAM (In-Memory) phục vụ kiểm thử khi chưa có Database
        private static readonly List<Category> _categories = new()
        {
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
            new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
        };

        // 1. READ: Lấy toàn bộ danh sách nhóm hàng (GET /api/categories)
        // Không có page -> trả toàn bộ; có ?page=1&pageSize=10 -> trả kết quả phân trang
        [HttpGet]
        public IActionResult GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
        {
            var ordered = _categories.OrderBy(c => c.CategoryId);
            if (page == null) return Ok(ordered.ToList()); // 200 OK kèm danh sách JSON
            return Ok(PagedResult<Category>.Create(ordered, page.Value, pageSize ?? 10));
        }

        // 2. READ: Lấy chi tiết một nhóm hàng theo ID (GET /api/categories/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" }); // 404
            }
            return Ok(cat);
        }

        // 3. SEARCH: Tìm kiếm theo từ khóa (GET /api/categories/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword, [FromQuery] int? page, [FromQuery] int? pageSize)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            // Lọc theo tên chứa từ khóa (không phân biệt hoa/thường)
            var result = _categories
                .Where(c => c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.CategoryId)
                .ToList();

            if (page == null) return Ok(result);
            return Ok(PagedResult<Category>.Create(result, page.Value, pageSize ?? 10));
        }

        // 4. CREATE: Thêm mới nhóm hàng (POST /api/categories) - Admin, Cashier
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult Create([FromBody] Category newCat)
        {
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new { message = "Tên không được trống!" });
            }

            // Tự động tăng ID tiếp theo
            newCat.CategoryId = _categories.Count > 0 ? _categories.Max(c => c.CategoryId) + 1 : 1;
            _categories.Add(newCat);

            // 201 Created kèm đường dẫn tới bản ghi mới tạo
            return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
        }

        // 5. UPDATE: Cập nhật nhóm hàng (PUT /api/categories/{id}) - Admin, Cashier
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult Update(int id, [FromBody] Category updateCat)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;

            return NoContent(); // 204
        }

        // 6. DELETE: Xóa nhóm hàng (DELETE /api/categories/{id}) - Admin, Cashier
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult Delete(int id)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            _categories.Remove(cat);
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}
