# Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng

## Siêu thị Mini Thực phẩm Chay An Lạc

Đồ án được xây dựng theo mô hình Client–Server. **ASP.NET Core Web API** cung cấp các dịch vụ thông qua giao thức HTTP và dữ liệu JSON, kết nối với **SQL Server** (`ToThiThanhTruc-MiniSupermarketDb`) bằng **Entity Framework Core** kết hợp **ADO.NET** (`Microsoft.Data.SqlClient`). Ứng dụng **Windows Forms** đóng vai trò Client, sử dụng `HttpClient` để gửi yêu cầu đến API và **JWT Bearer Token** để xác thực người dùng sau khi đăng nhập.

---

## 1. Nội dung thực hiện theo từng buổi

### Buổi 4: Kiến trúc giao diện (`FormMainShell`) & Phân quyền RBAC
Ứng dụng sử dụng kiến trúc **Single-Form Shell**, trong đó `FormMainShell` đóng vai trò cửa sổ chính. Các Form chức năng được nhúng bên trong vùng nội dung `panelMainContent`:

```csharp
childForm.TopLevel = false;
childForm.FormBorderStyle = FormBorderStyle.None;
childForm.Dock = DockStyle.Fill;
```

- `panelSidebar`: Chứa danh sách chức năng điều hướng.
- `panelTopHeader`: Hiển thị tiêu đề và thông tin người dùng.
- `panelMainContent`: Khu vực hiển thị các Form con.
- `panelUserFooter`: Khu vực thông tin tài khoản và đăng xuất.

### Buổi 5: ADO.NET nâng cao, Stored Procedure & Giao dịch POS Checkout
- **Tiết 1 (ADO.NET căn bản):** Thực hành kết nối SQL Server qua `SqlConnection`, chống SQL Injection bằng `SqlParameter`, sử dụng `ExecuteScalar()`, `ExecuteNonQuery()` và `ExecuteReader()`.
- **Tiết 2 (Tra cứu & DataTable):** Xây dựng `AdoProductController` với API tra cứu mã vạch (Connected Mode) và tải bộ đệm `DataTable` (Disconnected Mode), lọc tồn kho và thống kê theo danh mục.
- **Tiết 3 (Stored Procedure & Báo cáo):** Xây dựng và gọi các Stored Procedure trên SSMS (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`) thông qua `CommandType.StoredProcedure` và xử lý an toàn `DBNull.Value`.
- **Tiết 4 (Chuẩn ACID & `SqlTransaction`):** Minh họa 4 tính chất ACID (Atomicity, Consistency, Isolation, Durability) và kiểm chứng cơ chế `BeginTransaction()`, `Commit()`, `Rollback()` trên ứng dụng Console.
- **Tiết 5 (API Thanh toán POS & Hủy đơn hàng):** Xây dựng `CheckoutController` xử lý đa bảng (`Orders`, `OrderDetails`, `Products`, `Customers`) được bảo vệ trọn vẹn trong `SqlTransaction`:
  - `POST /api/checkout`: Tạo hóa đơn, lưu chi tiết, trừ tồn kho và cộng điểm thưởng (tự động `Rollback()` nếu không đủ tồn kho).
  - `DELETE /api/checkout/cancel/{orderId}`: Hủy hóa đơn, hoàn trả tồn kho, trừ lại điểm thưởng, xóa chi tiết rồi xóa hóa đơn.

---

## 2. Danh sách các Form chức năng (WinForms)

| Form | Chức năng |
|---|---|
| `FormLogin` | Đăng nhập và xác thực tài khoản |
| `FormMainShell` | Giao diện chính và điều hướng chức năng |
| `FormCategoryManagement` | Quản lý danh mục thực phẩm chay |
| `FormCustomerManagement` | Quản lý thông tin khách hàng |

---

## 3. Phân quyền người dùng (RBAC)

| Vai trò | Quyền hạn |
|---|---|
| **Admin** | Quản lý danh mục, khách hàng, sản phẩm, báo cáo và các chức năng quản trị |
| **Cashier** | Sử dụng các chức năng phục vụ bán hàng và quản lý khách hàng theo quyền được cấp |

Cơ chế kiểm soát quyền được thực hiện ở 3 lớp: **Giao diện** (ẩn/hiện chức năng), **Xử lý sự kiện** (kiểm tra quyền trước khi thao tác), và **API** (JWT Bearer Token + `[Authorize]`).

---

## 4. Công nghệ sử dụng

| Công nghệ | Vai trò |
|---|---|
| C# / .NET 9 | Ngôn ngữ và nền tảng phát triển |
| ASP.NET Core Web API | Xây dựng dịch vụ RESTful API |
| Windows Forms | Xây dựng giao diện người dùng Client |
| Entity Framework Core | ORM truy xuất và migration cơ sở dữ liệu |
| ADO.NET (`Microsoft.Data.SqlClient` 5.2.2) | Thực thi truy vấn tốc độ cao, Stored Procedure và `SqlTransaction` |
| SQL Server Express (`.\SQLEXPRESS`) | Hệ quản trị cơ sở dữ liệu (`ToThiThanhTruc-MiniSupermarketDb`) |
| HttpClient | Gửi yêu cầu HTTP/JSON từ WinForms đến API |
| JWT Bearer | Xác thực và phân quyền người dùng |
| Swagger UI | Kiểm thử các endpoint API |
| Visual Studio | Môi trường phát triển |

---

## 5. Các API chính

- **Auth:** Đăng nhập và cấp JWT Token.
- **Categories / Customers / Products:** Các thao tác CRUD và tìm kiếm.
- **AdoProducts (`api/ado-products`):** Tra cứu mã vạch, lọc tồn kho, thống kê theo danh mục bằng ADO.NET.
- **Reports (`api/reports`):**
  - `GET /api/reports/quick` — Báo cáo nhanh theo ngày (yêu cầu quyền Admin).
  - `GET /api/reports/revenue-by-cashier` — Doanh thu theo thu ngân (`sp_GetRevenueByCashier`).
  - `GET /api/reports/revenue-by-date-range` — Doanh thu theo khoảng ngày (`sp_GetRevenueByDateRange`).
  - `GET /api/reports/top-5-selling-products` — Top 5 sản phẩm bán chạy (`sp_GetTop5SellingProducts`).
- **Checkout (`api/checkout`):**
  - `POST /api/checkout` — Thanh toán hóa đơn POS đa bảng bọc trong `SqlTransaction`.
  - `DELETE /api/checkout/cancel/{orderId}` — Hủy hóa đơn và hoàn trả tồn kho tự động.

---

## 6. Hướng dẫn chạy ứng dụng

1. Khởi động **SQL Server Express** (`.\SQLEXPRESS`).
2. Mở solution **`Mini-SuperMarket-ToThiThanhTruc.sln`** bằng Visual Studio.
3. Đảm bảo database **`ToThiThanhTruc-MiniSupermarketDb`** đã được cập nhật migration và đã tạo 3 Stored Procedure (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`):

```powershell
dotnet ef database update --project MiniSupermarket.API\MiniSupermarket.API.csproj --startup-project MiniSupermarket.API\MiniSupermarket.API.csproj
```

4. Chọn **Multiple startup projects**, thiết lập `Start` cho:
   - `MiniSupermarket.API`
   - `MiniSupermarket.WinForms`
5. Nhấn **F5** để chạy chương trình.
6. Kiểm thử đăng nhập bằng tài khoản:

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `anlac@123` | Admin |
| `cashier01` | `cashier@123` | Cashier |
| `warehouse01` | `wh@123` | Cashier |

**Swagger UI:** `https://localhost:7153/swagger`

*(Đối với các bài Console Buổi 5 như `Lab05_Tiet1_AdoNet` và `ThucHanhTransaction_Tiet4`, click chuột phải vào từng project -> chọn **Set as Startup Project** -> nhấn **Ctrl + F5** để chạy riêng.)*

---

## 📂 7. Cấu trúc thư mục Solution

```text
Mini-SuperMarket-ToThiThanhTruc/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AdoProductController.cs
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CheckoutController.cs
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── ProductsController.cs
│   │   ├── ReportsController.cs
│   │   └── UsersController.cs
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   ├── Migrations/
│   ├── Models/
│   │   ├── CashierRevenueDto.cs
│   │   └── CheckoutDtos.cs
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs
│
├── MiniSupermarket.WinForms/
│   ├── Models/
│   │   └── Dtos.cs
│   ├── Services/
│   ├── SessionManager.cs
│   ├── Program.cs
│   ├── FormLogin.cs
│   ├── FormMainShell.cs
│   ├── FormMainShell.Designer.cs
│   ├── FormCategoryManagement.cs
│   └── FormCustomerManagement.cs
│
├── MiniSupermarket_Lab05/                 # Solution Folder chứa bài Console Buổi 5
│   ├── Lab05_Tiet1_AdoNet/                # Tiết 1: ExecuteScalar, NonQuery, Reader
│   │   ├── Bai1_DemSanPham_Scalar.cs
│   │   ├── Bai2_CapNhat_NonQuery.cs
│   │   ├── Bai3_DocDanhSach_DataReader.cs
│   │   └── Program.cs
│   └── ThucHanhTransaction_Tiet4/         # Tiết 4: Kiểm chứng SqlTransaction & Rollback
│       └── Program.cs
│
├── Mini-SuperMarket-ToThiThanhTruc.sln
└── README.md
```

---

## Tác giả

- **Họ tên:** Tô Thị Thanh Trúc
- **Mã sinh viên:** 2124110273
- **Lớp học phần:** CCQ2411F
