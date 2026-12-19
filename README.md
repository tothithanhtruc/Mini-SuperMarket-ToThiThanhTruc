# Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng

## Siêu thị Mini Thực phẩm Chay An Lạc

Đồ án được xây dựng theo mô hình Client–Server. ASP.NET Core Web API cung cấp các dịch vụ thông qua giao thức HTTP và dữ liệu JSON, kết nối với SQL Server bằng Entity Framework Core. Ứng dụng Windows Forms đóng vai trò Client, sử dụng `HttpClient` để gửi yêu cầu đến API và JWT Bearer Token để xác thực người dùng sau khi đăng nhập.

## 1. Kiến trúc giao diện Buổi 4 (`FormMainShell`)

Ứng dụng sử dụng kiến trúc Single-Form Shell, trong đó `FormMainShell` đóng vai trò cửa sổ chính. Các Form chức năng được hiển thị bên trong vùng nội dung `panelMainContent`, giúp việc chuyển đổi giữa các màn hình thuận tiện và thống nhất.

Các Form con được nhúng bằng cách thiết lập:

```csharp
childForm.TopLevel = false;
childForm.FormBorderStyle = FormBorderStyle.None;
childForm.Dock = DockStyle.Fill;
```

### Các khu vực giao diện chính

- `panelSidebar`: Chứa danh sách chức năng điều hướng.
- `panelTopHeader`: Hiển thị tiêu đề và thông tin người dùng.
- `panelMainContent`: Khu vực hiển thị các Form con.
- `panelUserFooter`: Khu vực thông tin tài khoản và đăng xuất.

Khi chuyển màn hình, Form con hiện tại được đóng và giải phóng, sau đó Form mới được hiển thị. Khi đăng xuất, thông tin phiên đăng nhập và JWT Token được xóa trước khi quay lại màn hình đăng nhập.

## 2. Danh sách các Form chức năng

| Form | Chức năng |
|---|---|
| `FormLogin` | Đăng nhập và xác thực tài khoản |
| `FormMainShell` | Giao diện chính và điều hướng chức năng |
| `FormCategoryManagement` | Quản lý danh mục thực phẩm chay |
| `FormCustomerManagement` | Quản lý thông tin khách hàng |

Các chức năng quản lý sản phẩm, bán hàng và báo cáo được triển khai theo tiến độ thực tế của dự án.

## 3. Phân quyền người dùng (RBAC)

Hệ thống sử dụng hai vai trò chính:

| Vai trò | Quyền hạn |
|---|---|
| Admin | Quản lý danh mục, khách hàng, sản phẩm và các chức năng quản trị được cấp quyền |
| Cashier | Sử dụng các chức năng phục vụ bán hàng và quản lý khách hàng theo quyền được cấp |

### Cơ chế kiểm soát quyền

1. **Giao diện:** Hiển thị hoặc ẩn chức năng dựa trên vai trò đăng nhập.
2. **Xử lý sự kiện:** Kiểm tra quyền trước khi thực hiện các thao tác quản lý.
3. **API:** Sử dụng JWT và `[Authorize]` để xác thực, phân quyền tại máy chủ.

Việc kiểm tra quyền ở API giúp hạn chế trường hợp người dùng bỏ qua giao diện để gọi trực tiếp các endpoint không được phép.

## 4. Công nghệ sử dụng

| Công nghệ | Vai trò |
|---|---|
| C# / .NET | Ngôn ngữ và nền tảng phát triển |
| ASP.NET Core Web API | Xây dựng API |
| Windows Forms | Xây dựng giao diện người dùng |
| Entity Framework Core | Truy xuất và quản lý dữ liệu |
| SQL Server Express | Hệ quản trị cơ sở dữ liệu |
| HttpClient | Gửi yêu cầu từ WinForms đến API |
| JWT Bearer | Xác thực và phân quyền |
| Visual Studio | Môi trường phát triển |

## 5. Các API chính

- **Auth:** Đăng nhập và xác thực người dùng.
- **Categories:** Thêm, sửa, xóa, tìm kiếm và xem danh mục.
- **Customers:** Thêm, sửa, xóa, tìm kiếm và xem thông tin khách hàng.
- **Products:** Quản lý và truy xuất thông tin sản phẩm.

Các API được thiết kế theo phương thức HTTP như GET, POST, PUT và DELETE tùy theo chức năng.

## 6. Hướng dẫn chạy ứng dụng

1. Khởi động SQL Server Express (`.\SQLEXPRESS`).
2. Mở solution `Mini-SuperMarket-ToThiThanhTruc.sln` bằng Visual Studio.
3. Cập nhật cơ sở dữ liệu bằng lệnh:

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
| admin | anlac@123 | Admin |
| cashier01 | cashier@123 | Cashier |
| warehouse01 | wh@123 | Cashier |
**Swagger:** `https://localhost:7153/swagger`

## 📂 7. Cấu trúc thư mục Solution

```text
Mini-SuperMarket-ToThiThanhTruc/
│
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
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
├── Mini-SuperMarket-ToThiThanhTruc.sln
└── README.md
```

**Lưu ý:** Đây là cây thư mục dựa trên những file đã được đề cập. Hãy bổ sung các Form và thư mục khác theo đúng cấu trúc thực tế trong Solution Explorer của bạn.

## Tác giả

- Họ tên: Tô Thị Thanh Trúc
- Mã sinh viên: 2124110273
- Lớp học phần: CCQ2411F
