# Mini-SuperMarket-hotensinhvien

Bài thực hành Buổi 1 + Buổi 2 – Lập trình Ứng dụng .NET Core (Buổi 2: Bảo mật & Phân quyền JWT).
Hệ thống quản lý siêu thị mini gồm **Web API (ASP.NET Core, .NET 8)** và **WinForms Client**.

> Sinh viên: *(họ tên)* – MSSV: *(mã số)* – Lớp: *(lớp)*

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | Web API, EF Core Code-First + SQL Server, Swagger UI |
| `MiniSupermarket.WinForms` | Giao diện WinForms gọi API bằng `HttpClient` |

## Chức năng

- **Categories (Nhóm hàng):** Xem, xem theo ID, tìm kiếm theo tên, thêm, sửa, xóa.
- **Customers (Khách hàng thân thiết):** Xem, xem theo ID, tìm kiếm theo tên/SĐT, thêm (kiểm tra trùng SĐT → `409 Conflict`), sửa, xóa.

- **Đăng xuất & phân quyền 3 vai trò:**
  - Thêm tài khoản `customer / 123456` (Customer – khách hàng): chỉ **xem** Nhóm hàng, không vào được Quản lý Khách hàng (API trả 403).
  - Nhóm hàng: GET mọi role đã đăng nhập; POST/PUT/DELETE: Admin, Cashier (Customer chỉ xem).
  - `FormMain` có nút **Đăng xuất**: xóa Token/Role trong `SessionManager`, đóng các form con, quay về `FormLogin`.

- **Phân trang:** `GET /api/customers` và `GET /api/categories` (cả `/search`) nhận `?page=1&pageSize=10` và trả `{ items, totalCount, page, pageSize, totalPages }`; không truyền `page` thì trả toàn bộ danh sách như cũ. WinForms có nút **< Trước / Sau >** và nhãn "Trang x/y" (đổi `PageSize` ở đầu mỗi Form).
  - `FormMain` có nút **Bảng điều khiển Admin** (gọi `/api/categories/admin-dashboard`), chỉ Admin dùng được.

- **Buổi 2 – Bảo mật JWT & Phân quyền:**
  - `AuthController` (`POST /api/auth/login`) cấp JWT (HS256, hạn 2 giờ). Tài khoản mẫu: `admin / 123456` (Admin), `cashier / 123456` (Cashier).
  - Cấu hình `JwtBearer` trong `Program.cs`; Swagger có nút **Authorize** để dán Bearer token.
  - `CategoriesController` gắn `[Authorize]`, thêm `admin-dashboard` (chỉ Admin) và `staff-pos` (Admin, Cashier).
  - `CustomersController` gắn `[Authorize(Roles = "Admin,Cashier")]`, `DELETE` cho **Admin** và **Cashier**.
  - `Customer.cs` có Data Annotations (`Required`, `StringLength`, `RegularExpression`, `Range`) → API tự trả `400 BadRequest`.
  - WinForms: `FormLogin` (màn hình khởi chạy), `SessionManager` + `ApiClientService`, đính kèm `Bearer Token` ở mọi lời gọi API, nút **Xóa** dùng được với Admin và Cashier.

## Buổi 3 – SQL Server & Entity Framework Core (Code-First)

- Thay dữ liệu In-Memory bằng **SQL Server** (CSDL `DuongThaiAnMiniSupermarketDb`), dữ liệu lưu vĩnh viễn sau khi tắt/mở lại API.
- Gói NuGet: `Microsoft.EntityFrameworkCore.SqlServer`, `.Tools`, `.Design` (8.0.11).
- **Models** (`Models/`): `Category`, `Product` (quan hệ 1-N với Category), `Customer` – dùng Data Annotations ánh xạ bảng (`[Table]`, `[Key]`, `[DatabaseGenerated(Identity)]`, `[Index(IsUnique)]` cho số điện thoại).
- **`Data/SupermarketDbContext.cs`**: 6 `DbSet` (`User`, `Category`, `Product`, `Customer`, `Order`, `OrderDetail`), Unique Index (Username, CategoryName, Barcode, PhoneNumber, OrderCode) + Data Seeding: 18 tài khoản, 15 nhóm hàng, 20 sản phẩm, 15 khách hàng, 15 hóa đơn, 26 dòng chi tiết hóa đơn.
- Ba bảng bổ sung `Users`, `Orders`, `OrderDetails` được tạo bằng migration `AddUsersOrdersOrderDetails` (xem lệnh bên dưới).
- Chuỗi kết nối trong `appsettings.json` (`ConnectionStrings:DefaultConnection`), đăng ký `AddDbContext<SupermarketDbContext>(UseSqlServer)` trong `Program.cs`.
- `CategoriesController` và `CustomersController` viết lại bằng EF Core + `async/await` (`ToListAsync`, `FindAsync`, `SaveChangesAsync`, `AsNoTracking`), vẫn giữ `[Authorize]` theo role; phân trang chạy ngay trên SQL Server (`Skip/Take`).
- **Tạo CSDL** (Package Manager Console, Default project = `MiniSupermarket.API`):
  ```
  Add-Migration InitialCreateDatabase
  Update-Database
  Add-Migration AddUsersOrdersOrderDetails
  Update-Database
  ```
  Dùng `sa` thay cho Windows Authentication: `Server=.;Database=DuongThaiAnMiniSupermarketDb;User Id=sa;Password=...;MultipleActiveResultSets=true;TrustServerCertificate=True` (SQL Express: `Server=.\SQLEXPRESS`).

## Endpoints

| Method | URL | Mô tả |
|---|---|---|
| POST | `/api/auth/login` | Đăng nhập, nhận JWT |
| GET | `/api/categories/admin-dashboard` | Chỉ Admin |
| GET | `/api/categories/staff-pos` | Admin, Cashier |
| GET | `/api/categories` | Danh sách nhóm hàng |
| GET | `/api/categories/{id}` | Chi tiết |
| GET | `/api/categories/search?keyword=` | Tìm kiếm |
| POST / PUT / DELETE | `/api/categories[/{id}]` | Thêm / Sửa / Xóa |
| GET | `/api/customers` | Danh sách khách hàng |
| GET | `/api/customers/{id}` | Chi tiết |
| GET | `/api/customers/search?keyword=` | Tìm theo tên hoặc SĐT |
| POST / PUT / DELETE | `/api/customers[/{id}]` | Thêm / Sửa / Xóa |

## Công nghệ

.NET 8, ASP.NET Core Web API, Swashbuckle (Swagger), Windows Forms, `System.Net.Http.Json`.

## Cách chạy

1. Mở `Mini-SuperMarket-hotensinhvien.sln` bằng Visual Studio 2022 (cần workload *ASP.NET* và *.NET desktop*) và cài SQL Server; chạy `Add-Migration` + `Update-Database` (xem mục Buổi 3).
2. Chuột phải Solution → **Configure Startup Projects** → **Multiple startup projects** → đặt cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start** (API đặt lên trước).
3. Nhấn **F5**. Swagger mở tại `https://localhost:7123/swagger`.
4. WinForms mở màn hình **Đăng nhập** (`admin / 123456` hoặc `cashier / 123456`), sau đó chọn *Quản lý Nhóm hàng* hoặc *Quản lý Khách hàng*.

> Nếu API chạy port khác 7123, sửa `BaseAddress` trong `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

## Kết quả kiểm thử Buổi 2 (Swagger)

| Kịch bản | Kết quả |
|---|---|
| `GET /api/categories` không token | 401 Unauthorized |
| cashier → `GET /api/categories/staff-pos` | 200 OK |
| cashier → `GET /api/categories/admin-dashboard` | 403 Forbidden |
| admin → `GET /api/categories/admin-dashboard` | 200 OK |
| `GET /api/customers` không token | 401 Unauthorized |
| cashier → `POST /api/customers` (SĐT `12345` hoặc RewardPoints `-10`) | 400 BadRequest |
| cashier → `DELETE /api/customers/1` | 204 NoContent |
| admin → `DELETE /api/customers/1` | 204 NoContent |

## Ảnh chụp kết quả

*(Chèn ảnh Swagger và giao diện WinForms vào thư mục `docs/` rồi nhúng vào đây.)*

## Buổi 4 – Single-Form Shell & Phân quyền RBAC (3 vai trò)

### Kiến trúc `FormMainShell`
```
┌────────────────────┬──────────────────────────────────────┐
│ panelSidebar (230) │ panelTopHeader (lblTitle, lblUserInfo)│
│ Logo, 6 nút, Logout├──────────────────────────────────────┤
│                    │ panelMainContent (Dock = Fill)        │
│                    │ → nhúng động Form con                 │
└────────────────────┴──────────────────────────────────────┘
```
Form con nhúng bằng `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`; form cũ được đóng trước khi mở form mới; nút đang chọn đổi màu bằng `HighlightActiveButton`. `FormLogin` mở `FormMainShell` (thay cho `FormMain` của Buổi 3).

### Danh sách Form con động
| Form | Chức năng |
|---|---|
| FormPOS | Bán hàng, quét mã vạch, tra cứu khách hàng theo SĐT, thanh toán (F9) |
| FormProductManagement | CRUD sản phẩm, tìm theo mã vạch, lọc nhóm hàng |
| FormCategoryManagement | Quản lý nhóm hàng (Buổi 3) |
| FormCustomerManagement | Quản lý khách hàng (Buổi 3) |
| FormUserManagement | Tạo tài khoản, đặt lại mật khẩu, khóa/mở khóa |
| FormQuickReport | KPI doanh thu theo ngày (chỉ Admin) |

### Bảng phân quyền
| Vai trò | Form mặc định | Được phép | Bị chặn |
|---|---|---|---|
| Admin | FormCategoryManagement | Tất cả 6 form | Không |
| Cashier | FormPOS | POS, Khách hàng | Kho, sửa giá, báo cáo, tài khoản |
| Warehouse | FormProductManagement | Sản phẩm, Danh mục | POS, doanh thu, tạo tài khoản, khách hàng |
| Customer (Buổi 3) | FormCategoryManagement (chỉ đọc) | Xem nhóm hàng | Mọi chức năng còn lại |

Phân quyền **2 lớp**: (1) ẩn nút ở Sidebar, (2) kiểm tra `SessionManager.CurrentRole` ngay trong sự kiện click; ngoài ra API cũng chặn bằng `[Authorize(Roles = ...)]`.

### API bổ sung ở Buổi 4
- `AuthController`: đăng nhập bằng 15 tài khoản mẫu (mật khẩu `123456`), tài khoản bị khóa không đăng nhập được.
- `UsersController` (Admin), `ProductsController` (Admin/Warehouse sửa; Cashier tra mã vạch), `OrdersController` (checkout: trừ tồn kho, cộng điểm), `ReportsController` (Admin).
- Tài khoản và hóa đơn lưu **trong bộ nhớ** (mất khi tắt API) – Buổi 5 chuyển sang SQL Server + SqlTransaction.
