using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Services;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin quản trị tài khoản
    public class UsersController : ControllerBase
    {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };

        // GET /api/users
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = UserStore.List()
                .Select(u => new { u.Id, u.Username, u.FullName, u.Role, u.IsActive })
                .ToList();
            return Ok(list);
        }

        // POST /api/users
        [HttpPost]
        public IActionResult Create([FromBody] CreateUserRequest req)
        {
            if (!ValidRoles.Contains(req.Role))
                return BadRequest(new { message = "Vai trò không hợp lệ (Admin / Cashier / Warehouse)!" });

            if (!UserStore.Add(req.Username.Trim(), req.Password, req.FullName.Trim(), req.Role))
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

            return Ok(new { message = "Tạo tài khoản thành công!" });
        }

        // PUT /api/users/{id}/reset-password
        [HttpPut("{id}/reset-password")]
        public IActionResult ResetPassword(int id, [FromBody] ResetPasswordRequest req)
        {
            if (!UserStore.SetPassword(id, req.NewPassword))
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            return NoContent();
        }

        // PUT /api/users/{id}/toggle-lock
        [HttpPut("{id}/toggle-lock")]
        public IActionResult ToggleLock(int id, [FromBody] ToggleLockRequest req)
        {
            var user = UserStore.GetById(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });

            // Không cho Admin tự khóa chính mình (tránh mất quyền quản trị)
            if (!req.IsActive && string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });

            UserStore.SetActive(id, req.IsActive);
            return NoContent();
        }
    }

    public class CreateUserRequest
    {
        [Required, StringLength(50, MinimumLength = 3)] public string Username { get; set; } = string.Empty;
        [Required, StringLength(100, MinimumLength = 4)] public string Password { get; set; } = string.Empty;
        [StringLength(100)] public string FullName { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordRequest
    {
        [Required, StringLength(100, MinimumLength = 4)] public string NewPassword { get; set; } = string.Empty;
    }

    public class ToggleLockRequest
    {
        public bool IsActive { get; set; }
    }
}
