using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy danh sách khách hàng từ SQL Server (GET /api/customers)
        //    Không có page -> trả toàn bộ; có ?page=1&pageSize=10 -> trả kết quả phân trang
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
        {
            var query = _context.Customers.AsNoTracking().OrderBy(c => c.CustomerId);
            if (page == null) return Ok(await query.ToListAsync());
            return Ok(await PagedResult<Customer>.FromQueryAsync(query, page.Value, pageSize ?? 10));
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // 3. SEARCH: Tìm theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword, [FromQuery] int? page, [FromQuery] int? pageSize)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            var query = _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .OrderBy(c => c.CustomerId);

            if (page == null) return Ok(await query.ToListAsync());
            return Ok(await PagedResult<Customer>.FromQueryAsync(query, page.Value, pageSize ?? 10));
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            // Dữ liệu sai định dạng đã bị [ApiController] chặn với 400 BadRequest

            // Kiểm tra trùng số điện thoại -> 409 Conflict
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            newCustomer.CustomerId = 0; // ID do SQL Server tự tăng (Identity)
            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            // Đổi sang số điện thoại đã thuộc về khách hàng khác -> 409 Conflict
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == updateCustomer.PhoneNumber && c.CustomerId != id))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng - Admin, Cashier (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
