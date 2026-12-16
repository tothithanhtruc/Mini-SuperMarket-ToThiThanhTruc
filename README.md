# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI THỰC PHẨM CHAY AN LẠC

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 3 – Tích hợp Entity Framework Core, SQL Server và đồng bộ dữ liệu Backend – Frontend

---

## 🏗️ 1. Mô hình kiến trúc hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API, kết nối SQL Server Express (`.\SQLEXPRESS`) thông qua Entity Framework Core (`SupermarketDbContext`), quản lý dữ liệu theo chuẩn 3NF, xử lý nghiệp vụ, xác thực JWT (`Bearer`) và phân quyền theo vai trò.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms giao tiếp với Web API qua `HttpClient`, đính kèm JWT Token (`Bearer`), hỗ trợ phân quyền trên giao diện và đồng bộ dữ liệu trực tiếp với SQL Server.

Hệ thống hỗ trợ hai vai trò người dùng:
* **Admin (Quản trị viên):** Toàn quyền quản lý danh mục, khách hàng, sản phẩm, đơn hàng và xóa dữ liệu theo quyền quản trị.
* **Cashier (Nhân viên thu ngân):** Thực hiện các nghiệp vụ bán hàng, xem/tìm kiếm/thêm/sửa nhóm hàng và khách hàng, bị giới hạn các thao tác dành riêng cho Admin.

---

## 🛠️ 2. Công nghệ và công cụ sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0 / .NET 9 EF Core tools).
* **Cơ sở dữ liệu & ORM:** Microsoft SQL Server Express (`.\SQLEXPRESS`), Entity Framework Core (`AddDbContext`, `UseSqlServer`, Migrations, Data Seeding).
* **Backend:** ASP.NET Core Web API, Controllers, JWT Authentication, Authorization, Data Annotations.
* **Frontend:** Windows Forms App, `HttpClient`, `System.Net.Http.Json`, `DataGridView`.
* **Bảo mật:** JSON Web Token (JWT), Bearer Authentication, Role-based Authorization.
* **Kiểm tra dữ liệu:** Data Annotations (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`), Unique Index & khóa ngoại.
* **Kiểm thử & Quản trị CSDL:** Swagger UI (`https://localhost:7153/swagger`), SQL Server Management Studio (SSMS).
* **Môi trường phát triển:** Visual Studio.

---

## 📂 3. Cấu trúc Solution và các thực thể / chức năng đã thực hiện

```text
Mini-SuperMarket-ToThiThanhTruc/
│
├── MiniSupermarket.API/                  # Backend Web API (EF Core + SQL Server)
│   │
│   ├── Models/
│   │   ├── User.cs                       # Thực thể Người dùng (Admin / Cashier)
│   │   ├── Category.cs                   # Thực thể Nhóm hàng thực phẩm chay
│   │   ├── Product.cs                    # Thực thể Sản phẩm chay (Barcode, Giá, Tồn kho)
│   │   ├── Customer.cs                   # Thực thể Khách hàng thân thiết
│   │   ├── Order.cs                      # Thực thể Đơn hàng
│   │   └── OrderDetail.cs                # Thực thể Chi tiết đơn hàng
│   │
│   ├── Data/
│   │   └── SupermarketDbContext.cs       # Cấu hình DbSet, quan hệ 3NF, Index & Seed Data
│   │
│   ├── Migrations/
│   │   └── ..._InitAnLacVeganDatabase.cs # Migration khởi tạo CSDL và dữ liệu mồi
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập và cấp phát JWT Token
│   │   ├── CategoriesController.cs       # API CRUD và phân quyền Nhóm hàng
│   │   ├── CustomersController.cs        # API CRUD, tìm kiếm và phân quyền Khách hàng
│   │   └── ProductsController.cs         # API Sản phẩm & nhóm hàng liên kết
│   │
│   ├── appsettings.json                  # Chuỗi kết nối DefaultConnection tới .\SQLEXPRESS
│   └── Program.cs                        # Đăng ký DbContext (trước builder.Build()), JWT & Swagger
│
├── MiniSupermarket.WinForms/             # Frontend Windows Forms
│   │
│   ├── SessionManager.cs                 # Lưu JWT Token và vai trò hiện tại
│   ├── FormLogin.cs                      # Giao diện đăng nhập
│   ├── FormCategoryManagement.cs         # Quản lý Nhóm hàng có xác thực JWT
│   └── FormCustomerManagement.cs        # Quản lý Khách hàng CRUD, tìm kiếm & phân quyền
│
└── README.md                             # Tài liệu mô tả dự án
## 🗄️ 4. Cơ sở dữ liệu EF Core & các chức năng đã thực hiện

### 4.1. Khởi tạo CSDL SQL Server bằng EF Core Migrations

* Cấu hình chuỗi kết nối tới máy chủ `.\SQLEXPRESS` với tên cơ sở dữ liệu **`ToThiThanhTruc-MiniSupermarketDb`**.
* Đăng ký `builder.Services.AddDbContext<SupermarketDbContext>(options => options.UseSqlServer(connectionString))` **trước** `var app = builder.Build()` trong `Program.cs` để đảm bảo DI container và EF Core design-time tools hoạt động chính xác.
* Thực hiện `Add-Migration InitAnLacVeganDatabase` và `Update-Database` để sinh đầy đủ các bảng cốt lõi (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`), bảng lịch sử `__EFMigrationsHistory`, các ràng buộc khóa ngoại, chỉ mục duy nhất (như `PhoneNumber`, `Barcode`, `OrderCode`, `Username`, `CategoryName`) và dữ liệu mồi đặc thù cho **Siêu thị Mini Thực phẩm Chay An Lạc** (ví dụ: *Chả Lụa Chay Âu Lạc*, *Sườn Non Chay Khô*, *Sữa Hạt Óc Chó Hạnh Nhân*, *Nấm Đùi Gà Tươi Hữu Cơ*, *Trà Gạo Lứt Đậu Đen Rang Mộc*...).

### 4.2. Xác thực JWT & bảo vệ Web API

* Duy trì xác thực JWT (`Bearer`) qua `AddAuthentication` / `AddJwtBearer`, `UseAuthentication()` và `UseAuthorization()`.
* Áp dụng `[Authorize]`, `[Authorize(Roles = "Admin")]` và `[Authorize(Roles = "Admin,Cashier")]` cho các endpoint cần bảo vệ.
* Cấu hình Swagger UI hỗ trợ nhập Bearer Token để kiểm thử trực tiếp các API.

### 4.3. Phân quyền Admin và Cashier

* **Admin:** Xem, thêm, sửa, tìm kiếm và xóa dữ liệu; truy cập đầy đủ chức năng quản trị và thu ngân.
* **Cashier:** Xem, thêm, sửa và tìm kiếm dữ liệu theo quyền nghiệp vụ; không thực hiện các thao tác xóa/quản trị dành riêng cho Admin (`403 Forbidden`).
* **Chưa xác thực / Token không hợp lệ:** Từ chối truy cập với mã lỗi `401 Unauthorized`.

### 4.4. Kiểm tra dữ liệu đầu vào

* Sử dụng Data Annotations (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`) kết hợp ràng buộc CSDL/Index để kiểm soát dữ liệu hợp lệ và xử lý trùng lặp (`400 BadRequest` / `409 Conflict`).

### 4.5. Giao diện WinForms & đồng bộ dữ liệu thực tế

* Cập nhật `FormCustomerManagement` kết nối tới API tại `https://localhost:7153/api/`, gửi kèm header `Authorization: Bearer <token>`, hiển thị danh sách lên `DataGridView`, hỗ trợ Thêm, Sửa, Xóa, Tìm kiếm theo tên/SĐT và vô hiệu hóa nút Xóa khi vai trò không phải `Admin`.
* Tinh chỉnh bố cục điều khiển trên form (như căn chỉnh vị trí nút chuyển màn hình) và xử lý khóa tệp `.exe` khi build lại bằng cách đóng tiến trình WinForms đang chạy trước đó.

---

## 🧪 5. Hướng dẫn chạy và kiểm thử dự án

### 5.1. Khởi chạy API và WinForms

1. Mở Solution trong Visual Studio và đặt `MiniSupermarket.API` (hoặc cấu hình **Multiple startup projects** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`).
2. Nhấn **F5** để khởi chạy Web API tại `https://localhost:7153`.
3. Mở SSMS kết nối `.\SQLEXPRESS` -> `ToThiThanhTruc-MiniSupermarketDb` -> mở rộng **Tables** để kiểm tra các bảng và dữ liệu đã được lưu bền vững trong SQL Server.

### 5.2. Kiểm thử trên Swagger UI và WinForms

| Kịch bản kiểm thử | Kết quả mong đợi |
|---|---|
| Gọi API được bảo vệ khi chưa có Token | `401 Unauthorized` |
| Đăng nhập tài khoản hợp lệ | Trả về JWT Token |
| `GET /api/categories`, `GET /api/customers` với Token hợp lệ | `200 OK` và trả về dữ liệu từ SQL Server |
| Thao tác `POST` / `PUT` / `DELETE` từ Swagger hoặc WinForms | Cập nhật trực tiếp vào SQL Server, giữ nguyên sau khi khởi động lại |
| Cashier gọi thao tác bị hạn chế / xóa khách hàng | `403 Forbidden` (và nút Xóa bị khóa trên WinForms) |
| Gửi dữ liệu thiếu trường bắt buộc hoặc sai định dạng | `400 BadRequest` |

### 5.3. Tài khoản kiểm thử

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

---

## 👨‍💻 6. Tác giả

* **Họ tên sinh viên:** Tô Thị Thanh Trúc
* **Mã sinh viên:** 2124110273
* **Lớp học phần:** CCQ2411F

**Kết quả:** Hoàn thành bài thực hành Buổi 3 – Tích hợp Entity Framework Core với SQL Server (`ToThiThanhTruc-MiniSupermarketDb`), nạp dữ liệu mẫu Thực phẩm Chay An Lạc qua Migrations, kiểm thử API trên Swagger (`localhost:7153`) và hoàn thiện giao diện WinForms đồng bộ dữ liệu bền vững.
