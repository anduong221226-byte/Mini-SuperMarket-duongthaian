namespace MiniSupermarket.API.Services
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Demo đồ án: lưu thô trong bộ nhớ (thực tế phải băm)
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    // Kho tài khoản trong bộ nhớ (15 tài khoản của Buổi 4 + 3 tài khoản cũ của Buổi 2/3).
    // Dữ liệu mất khi tắt API - đủ để demo phân quyền; sau này có thể chuyển sang bảng Users trong SQL Server.
    public static class UserStore
    {
        private static readonly object _lock = new();
        private static int _nextId = 1;
        private static readonly List<AppUser> _users = new();

        static UserStore()
        {
            Seed("admin01", "Nguyễn Quản Trị", "Admin");
            Seed("admin02", "Trần Giám Đốc", "Admin");
            Seed("cashier01", "Lê Thu Ngân", "Cashier");
            Seed("cashier02", "Phạm Bán Hàng", "Cashier");
            Seed("cashier03", "Hoàng Thu Ngân", "Cashier");
            Seed("cashier04", "Vũ Thị Quầy", "Cashier");
            Seed("cashier05", "Đỗ Bán Lẻ", "Cashier");
            Seed("ware01", "Ngô Quản Kho", "Warehouse");
            Seed("ware02", "Bùi Kiểm Kê", "Warehouse");
            Seed("ware03", "Dương Thủ Kho", "Warehouse");
            Seed("ware04", "Lý Nhập Hàng", "Warehouse");
            Seed("admin_backup", "Đặng Hỗ Trợ", "Admin");
            Seed("cashier06", "Hồ Ca Chiều", "Cashier");
            Seed("ware05", "Trương Vận Chuyển", "Warehouse");
            Seed("supervisor", "Mai Giám Sát", "Admin");
            // Tài khoản cũ (Buổi 2/3) - giữ lại để các bài trước vẫn chạy
            Seed("admin", "Admin (Buổi 2)", "Admin");
            Seed("cashier", "Cashier (Buổi 2)", "Cashier");
            Seed("customer", "Khách hàng (Buổi 3)", "Customer");
        }

        private static void Seed(string username, string fullName, string role)
        {
            _users.Add(new AppUser { Id = _nextId++, Username = username, Password = "123456", FullName = fullName, Role = role, IsActive = true });
        }

        private static AppUser Copy(AppUser u) => new AppUser
        {
            Id = u.Id, Username = u.Username, Password = u.Password, FullName = u.FullName, Role = u.Role, IsActive = u.IsActive
        };

        public static AppUser? Find(string username)
        {
            lock (_lock)
            {
                var u = _users.FirstOrDefault(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase));
                return u == null ? null : Copy(u);
            }
        }

        public static List<AppUser> List()
        {
            lock (_lock) return _users.Select(Copy).ToList();
        }

        public static bool Add(string username, string password, string fullName, string role)
        {
            lock (_lock)
            {
                if (_users.Any(x => string.Equals(x.Username, username, StringComparison.OrdinalIgnoreCase))) return false;
                _users.Add(new AppUser { Id = _nextId++, Username = username, Password = password, FullName = fullName, Role = role, IsActive = true });
                return true;
            }
        }

        public static AppUser? GetById(int id)
        {
            lock (_lock)
            {
                var u = _users.FirstOrDefault(x => x.Id == id);
                return u == null ? null : Copy(u);
            }
        }

        public static bool SetPassword(int id, string newPassword)
        {
            lock (_lock)
            {
                var u = _users.FirstOrDefault(x => x.Id == id);
                if (u == null) return false;
                u.Password = newPassword;
                return true;
            }
        }

        public static bool SetActive(int id, bool isActive)
        {
            lock (_lock)
            {
                var u = _users.FirstOrDefault(x => x.Id == id);
                if (u == null) return false;
                u.IsActive = isActive;
                return true;
            }
        }
    }
}
