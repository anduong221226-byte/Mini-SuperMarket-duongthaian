using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server (6 bảng)
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo 6 bảng dữ liệu ánh xạ từ Model
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== A. Chỉ mục duy nhất (Unique Index) =====
            // (Customer.PhoneNumber đã khai báo bằng [Index] ngay trên class Customer)
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // ===== B. Data Seeding =====

            // 1. USERS: 18 tài khoản (khớp UserStore hiện tại). Mật khẩu mẫu "123456" lưu dạng SHA-256 (64 ký tự hex)
            const string demoHash = "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92";
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = demoHash, FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", PasswordHash = demoHash, FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = demoHash, FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = demoHash, FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = demoHash, FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = demoHash, FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = demoHash, FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "ware01", PasswordHash = demoHash, FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 9, Username = "ware02", PasswordHash = demoHash, FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 10, Username = "ware03", PasswordHash = demoHash, FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "ware04", PasswordHash = demoHash, FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", PasswordHash = demoHash, FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { UserId = 13, Username = "cashier06", PasswordHash = demoHash, FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "ware05", PasswordHash = demoHash, FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "supervisor", PasswordHash = demoHash, FullName = "Mai Giám Sát", Role = "Admin", IsActive = true },
                new User { UserId = 16, Username = "admin", PasswordHash = demoHash, FullName = "Admin (Buổi 2)", Role = "Admin", IsActive = true },
                new User { UserId = 17, Username = "cashier", PasswordHash = demoHash, FullName = "Cashier (Buổi 2)", Role = "Cashier", IsActive = true },
                new User { UserId = 18, Username = "customer", PasswordHash = demoHash, FullName = "Khách hàng (Buổi 3)", Role = "Customer", IsActive = true }
            );

            // 2. CATEGORIES: 15 nhóm hàng (5 nhóm cũ + 10 nhóm mới)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
                new Category { CategoryId = 6, CategoryName = "Đồ hộp & Chế biến sẵn", Description = "Cá hộp sốt cà, thịt heo hầm hộp, pate gan, xúc xích ăn liền" },
                new Category { CategoryId = 7, CategoryName = "Hóa phẩm tẩy rửa", Description = "Nước giặt xả, nước lau sàn nhà, nước rửa chén, bột tẩy" },
                new Category { CategoryId = 8, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội đầu, sữa tắm dưỡng ẩm, kem đánh răng, xà phòng" },
                new Category { CategoryId = 9, CategoryName = "Đồ gia dụng tiện ích", Description = "Màng bọc thực phẩm, túi rác sinh học, khăn giấy rút, pin tiểu" },
                new Category { CategoryId = 10, CategoryName = "Rau củ tươi sạch", Description = "Cà chua bi, rau cải xanh, khoai tây, cà rốt Đà Lạt" },
                new Category { CategoryId = 11, CategoryName = "Thịt tươi & Thủy sản", Description = "Thịt ba chỉ heo, ức gà phi lê, cá phi lê tươi sống" },
                new Category { CategoryId = 12, CategoryName = "Thực phẩm đông lạnh", Description = "Bánh bao nhân thịt, há cảo hấp, cá viên, bò viên chiên" },
                new Category { CategoryId = 13, CategoryName = "Cà phê & Ngũ cốc", Description = "Cà phê hòa tan 3in1, bột yến mạch, bột ngũ cốc dinh dưỡng" },
                new Category { CategoryId = 14, CategoryName = "Văn phòng phẩm mini", Description = "Bút bi bấm, vở viết học sinh, kéo cắt giấy văn phòng" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói POS", Description = "Bao xốp quầy thu ngân, giấy in bill nhiệt k80, tem dán nhãn" }
            );

            // 3. PRODUCTS: 20 mặt hàng
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Snack Khoai Tây O'Star Gói 60g", Price = 12500m, StockQuantity = 150, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Bánh Quy Bơ Danisa Hộp Thiếc 454g", Price = 135000m, StockQuantity = 40, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Kẹo Dẻo Chupa Chups Hương Trái Cây 90g", Price = 15000m, StockQuantity = 120, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Bánh Chocopie Orion Hộp 12 Cái", Price = 54000m, StockQuantity = 60, CategoryId = 1 },
                new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Nước Ngọt Coca Cola Lon 320ml", Price = 10000m, StockQuantity = 320, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Nước Khoáng Thiên Nhiên Lavie Chai 500ml", Price = 6000m, StockQuantity = 200, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Trà Xanh Không Độ Chai 455ml", Price = 11000m, StockQuantity = 180, CategoryId = 2 },
                new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Nước Tăng Lực Red Bull Lon 250ml", Price = 14500m, StockQuantity = 150, CategoryId = 2 },
                new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Sữa Tươi Tiệt Trùng Vinamilk Có Đường 1L", Price = 34500m, StockQuantity = 85, CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Phô Mai Con Bò Cười Hộp 8 Miếng", Price = 39000m, StockQuantity = 60, CategoryId = 3 },
                new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Sữa Chua Ăn Vinamilk Có Đường Lốc 4 Hộp", Price = 28000m, StockQuantity = 95, CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Sữa Đặc Có Đường Ông Thọ Lon 380g", Price = 26000m, StockQuantity = 110, CategoryId = 3 },
                new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Mì Tôm Hảo Hảo Chua Cay Gói 75g", Price = 4500m, StockQuantity = 500, CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Phở Bò Đệ Nhất Gói 68g", Price = 8500m, StockQuantity = 140, CategoryId = 4 },
                new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Mì Trộn Tương Đen Koreno Gói 115g", Price = 14000m, StockQuantity = 80, CategoryId = 4 },
                new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Dầu Ăn Simply Nguyên Chất Can 2L", Price = 125000m, StockQuantity = 45, CategoryId = 5 },
                new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Nước Mắm Nam Ngư Đệ Nhị Chai 900ml", Price = 30000m, StockQuantity = 90, CategoryId = 5 },
                new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Hạt Nêm Knorr Từ Thịt Thăn Gói 400g", Price = 36000m, StockQuantity = 75, CategoryId = 5 },
                new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Cá Nục Sốt Cà Ba Cô Gái Hộp 155g", Price = 19000m, StockQuantity = 130, CategoryId = 6 },
                new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Nước Rửa Chén Sunlight Chanh Chai 750g", Price = 29000m, StockQuantity = 80, CategoryId = 7 }
            );

            // 4. CUSTOMERS: 15 khách hàng (3 khách cũ + 12 khách mới)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", RewardPoints = 50, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", RewardPoints = 10, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Quận Gò Vấp, TPHCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Quận Phú Nhuận, TPHCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TPHCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TPHCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Quận Bình Tân, TPHCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TPHCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TPHCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, TP. Thủ Đức, TPHCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Quận Tân Phú, TPHCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TPHCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TPHCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 5. ORDERS: 15 hóa đơn. TotalItems = tổng Quantity, FinalAmount = tổng LineTotal, RewardPoints = FinalAmount / 10.000
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
                new Order { OrderId = 2, OrderCode = "HD20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 145000m, RewardPoints = 14 },
                new Order { OrderId = 3, OrderCode = "HD20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 4, OrderCode = "HD20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 138000m, RewardPoints = 13 },
                new Order { OrderId = 5, OrderCode = "HD20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 73500m, RewardPoints = 7 },
                new Order { OrderId = 6, OrderCode = "HD20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 1, FinalAmount = 54000m, RewardPoints = 5 },
                new Order { OrderId = 7, OrderCode = "HD20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 8, OrderCode = "HD20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 155000m, RewardPoints = 15 },
                new Order { OrderId = 9, OrderCode = "HD20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 55500m, RewardPoints = 5 },
                new Order { OrderId = 10, OrderCode = "HD20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 4, FinalAmount = 180000m, RewardPoints = 18 },
                new Order { OrderId = 11, OrderCode = "HD20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 8, FinalAmount = 36000m, RewardPoints = 3 },
                new Order { OrderId = 12, OrderCode = "HD20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 4, FinalAmount = 94000m, RewardPoints = 9 },
                new Order { OrderId = 13, OrderCode = "HD20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 46000m, RewardPoints = 4 },
                new Order { OrderId = 14, OrderCode = "HD20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier01", TotalItems = 1, FinalAmount = 125000m, RewardPoints = 12 },
                new Order { OrderId = 15, OrderCode = "HD20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 38000m, RewardPoints = 3 }
            );

            // 6. ORDERDETAILS: 26 dòng chi tiết, UnitPrice lấy đúng giá trong bảng Products
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 12500m, LineTotal = 12500m },
                new OrderDetail { OrderDetailId = 3, OrderId = 1, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 135000m, LineTotal = 135000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 10000m, LineTotal = 10000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 13, Quantity = 10, UnitPrice = 4500m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 9, Quantity = 4, UnitPrice = 34500m, LineTotal = 138000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 34500m, LineTotal = 34500m },
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 10, Quantity = 1, UnitPrice = 39000m, LineTotal = 39000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 4, Quantity = 1, UnitPrice = 54000m, LineTotal = 54000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 6, Quantity = 5, UnitPrice = 6000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 17, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 7, Quantity = 1, UnitPrice = 11000m, LineTotal = 11000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 9, ProductId = 8, Quantity = 1, UnitPrice = 14500m, LineTotal = 14500m },
                new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 4, Quantity = 2, UnitPrice = 54000m, LineTotal = 108000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 10, ProductId = 18, Quantity = 2, UnitPrice = 36000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 11, ProductId = 13, Quantity = 8, UnitPrice = 4500m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 12, ProductId = 11, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 12, ProductId = 19, Quantity = 2, UnitPrice = 19000m, LineTotal = 38000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 13, ProductId = 20, Quantity = 1, UnitPrice = 29000m, LineTotal = 29000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 13, ProductId = 14, Quantity = 2, UnitPrice = 8500m, LineTotal = 17000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 14, ProductId = 16, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 25, OrderId = 15, ProductId = 12, Quantity = 1, UnitPrice = 26000m, LineTotal = 26000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 15, ProductId = 6, Quantity = 2, UnitPrice = 6000m, LineTotal = 12000m }
            );
        }
    }
}
