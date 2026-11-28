# Mini-SuperMarket-hotensinhvien

Bài thực hành Buổi 1 – Lập trình Ứng dụng .NET Core.
Hệ thống quản lý siêu thị mini gồm **Web API (ASP.NET Core, .NET 8)** và **WinForms Client**.

> Sinh viên: *(họ tên)* – MSSV: *(mã số)* – Lớp: *(lớp)*

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | Web API, dữ liệu In-Memory, Swagger UI |
| `MiniSupermarket.WinForms` | Giao diện WinForms gọi API bằng `HttpClient` |

## Chức năng

- **Categories (Nhóm hàng):** Xem, xem theo ID, tìm kiếm theo tên, thêm, sửa, xóa.
- **Customers (Khách hàng thân thiết):** Xem, xem theo ID, tìm kiếm theo tên/SĐT, thêm (kiểm tra trùng SĐT → `409 Conflict`), sửa, xóa.

## Endpoints

| Method | URL | Mô tả |
|---|---|---|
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

1. Mở `Mini-SuperMarket-hotensinhvien.sln` bằng Visual Studio 2022 (cần workload *ASP.NET* và *.NET desktop*).
2. Chuột phải Solution → **Configure Startup Projects** → **Multiple startup projects** → đặt cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start** (API đặt lên trước).
3. Nhấn **F5**. Swagger mở tại `https://localhost:7123/swagger`.
4. Trong WinForms, chọn *Quản lý Nhóm hàng* hoặc *Quản lý Khách hàng*.

> Nếu API chạy port khác 7123, sửa `BaseAddress` trong `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

## Ảnh chụp kết quả

*(Chèn ảnh Swagger và giao diện WinForms vào thư mục `docs/` rồi nhúng vào đây.)*
