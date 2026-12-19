using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Thực thể Tài khoản nhân viên - ánh xạ bảng Users trong SQL Server
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tên tài khoản không được để trống!")]
        [StringLength(50, ErrorMessage = "Tên tài khoản không vượt quá 50 ký tự!")]
        public string Username { get; set; } = string.Empty; // Duy nhất (Unique Index trong DbContext)

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(256)]
        public string PasswordHash { get; set; } = string.Empty; // Chuỗi băm mật khẩu (SHA-256 hex)

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vai trò không được để trống!")]
        [StringLength(50)]
        public string Role { get; set; } = string.Empty; // Admin, Cashier, Warehouse, Customer

        public bool IsActive { get; set; } = true; // true = đang hoạt động, false = bị khóa
    }
}
