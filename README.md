# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 2 – Bảo mật và phân quyền JWT cho Web API (Backend & WinForms Client)

---

## 🏗️ 1. Mô hình kiến trúc hệ thống (Client - Server)

Dự án được tổ chức theo mô hình Client - Server gồm 2 project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0), chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ, xác thực người dùng bằng JWT (JSON Web Token) và phân quyền truy cập API theo vai trò.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0), cung cấp giao diện đăng nhập và quản lý dữ liệu. Client sử dụng `HttpClient` để gửi các yêu cầu HTTP đến Web API, đồng thời đính kèm `Bearer Token` khi thực hiện các thao tác cần xác thực.

Hệ thống hỗ trợ hai vai trò người dùng:
* **Admin (Quản trị viên):** Có quyền quản lý và thực hiện các chức năng được cấp cho quản trị viên.
* **Cashier (Nhân viên thu ngân):** Có quyền truy cập các chức năng nghiệp vụ dành cho nhân viên, nhưng không được thực hiện những thao tác chỉ dành cho Admin.

---

 🛠️ 2. Công nghệ và công cụ sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0).
* **Backend:** ASP.NET Core Web API, Controllers, JWT Authentication, Authorization, Data Annotations.
* **Frontend:** Windows Forms App (.NET 8.0), `HttpClient`, `System.Net.Http.Json`.
* **Bảo mật:** JSON Web Token (JWT), Bearer Authentication, Role-based Authorization.
* **Kiểm tra dữ liệu:** Data Annotations (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`).
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`).
* **Môi trường phát triển:** Visual Studio 2026.

---

📂 3. Cấu trúc Solution và các chức năng đã thực hiện

```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                  # Backend Web API
│   │
│   ├── Models/
│   │   ├── Category.cs                   # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                   # Thực thể Khách hàng thân thiết
│   │
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập và cấp phát JWT Token
│   │   ├── CategoriesController.cs       # API CRUD và phân quyền Nhóm hàng
│   │   └── CustomersController.cs        # API CRUD, tìm kiếm và phân quyền Khách hàng
│   │
│   └── Program.cs                        # Cấu hình JWT Authentication,
│                                         # Authorization và Swagger
│
├── MiniSupermarket.WinForms/             # Frontend Windows Forms
│   │
│   ├── SessionManager.cs                 # Quản lý JWT Token và vai trò
│   ├── FormLogin.cs                      # Giao diện đăng nhập
│   ├── FormCategoryManagement.cs         # Quản lý Nhóm hàng có xác thực JWT
│   └── FormCustomerManagement.cs        # Quản lý Khách hàng có phân quyền
│
└── README.md                             # Tài liệu mô tả dự án
```

---

## 🔐 4. Các chức năng bảo mật và phân quyền đã thực hiện

### 4.1. Xác thực người dùng bằng JWT

* Xây dựng `AuthController` để tiếp nhận thông tin đăng nhập và kiểm tra tài khoản.
* Sau khi đăng nhập thành công, hệ thống cấp phát JWT Token cho người dùng.
* Token chứa thông tin định danh và vai trò của người dùng.
* WinForms lưu trữ Token thông qua lớp `SessionManager`.
* Khi gọi API được bảo vệ, WinForms tự động đính kèm Token vào HTTP Header theo chuẩn `Bearer Authentication`.

### 4.2. Bảo vệ Web API bằng `[Authorize]`

* Sử dụng `[Authorize]` để yêu cầu người dùng phải đăng nhập và cung cấp Token hợp lệ trước khi truy cập API.
* Cấu hình `UseAuthentication()` và `UseAuthorization()` trong `Program.cs`.
* Bổ sung phân quyền theo vai trò bằng `[Authorize(Roles = "Admin")]` và `[Authorize(Roles = "Admin,Cashier")]`.
* Bảo vệ các API quản lý nhóm hàng và khách hàng khỏi những yêu cầu chưa được xác thực.

### 4.3. Phân quyền Admin và Cashier

**a. Quyền của Admin (Quản trị viên)**

Admin là người có quyền quản lý hệ thống, được phép:
- Đăng nhập vào hệ thống.
- Xem danh sách nhóm hàng hóa.
- Thêm và sửa thông tin nhóm hàng hóa.
- Truy cập chức năng quản trị Admin.
- Truy cập chức năng thu ngân.
- Xem, tìm kiếm và quản lý thông tin khách hàng.
- Thêm, sửa và xóa thông tin khách hàng.

**b. Quyền của Cashier (Nhân viên thu ngân)**

Cashier là người sử dụng các chức năng nghiệp vụ dành cho nhân viên, được phép:
- Đăng nhập vào hệ thống.
- Xem danh sách nhóm hàng hóa.
- Thêm và sửa thông tin nhóm hàng hóa.
- Truy cập chức năng thu ngân.
- Xem và tìm kiếm thông tin khách hàng.
- Thêm và sửa thông tin khách hàng.

**c. Giới hạn quyền truy cập**

- Cashier không được phép truy cập chức năng quản trị Admin.
- Cashier không được phép xóa thông tin khách hàng.
- Khi Cashier thực hiện yêu cầu đến API không thuộc quyền hạn, hệ thống từ chối truy cập và trả về mã lỗi `403 Forbidden`.
- Các API yêu cầu đăng nhập sẽ từ chối người dùng chưa có Token hợp lệ bằng mã lỗi `401 Unauthorized`.

### 4.4. Kiểm tra dữ liệu đầu vào bằng Data Annotations

Bổ sung các thuộc tính kiểm tra dữ liệu trong `Customer.cs`, bao gồm:

* `[Required]`: Bắt buộc nhập dữ liệu.
* `[StringLength]`: Giới hạn độ dài chuỗi.
* `[RegularExpression]`: Kiểm tra dữ liệu theo biểu thức chính quy, ví dụ định dạng số điện thoại.
* `[Range]`: Giới hạn khoảng giá trị hợp lệ.

Khi dữ liệu gửi lên không hợp lệ, Web API trả về `400 BadRequest` cùng thông tin lỗi kiểm tra dữ liệu.

### 4.5. Phân quyền trên giao diện WinForms

* Xây dựng `FormLogin` làm màn hình khởi chạy đầu tiên của ứng dụng.
* Sử dụng `SessionManager` để lưu JWT Token và vai trò hiện tại.
* Cập nhật các hàm gọi API trong `FormCategoryManagement` và `FormCustomerManagement` để gửi kèm Bearer Token.
* Nếu người dùng đăng nhập với vai trò `Cashier`, nút Xóa khách hàng sẽ bị vô hiệu hóa trên giao diện.
* Nếu người dùng đăng nhập với vai trò `Admin`, có thể thực hiện đầy đủ các thao tác theo quyền được cấp.

---

## 🧪 5. Hướng dẫn chạy và kiểm thử dự án

Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

### 5.2. Kiểm thử xác thực và phân quyền trên Swagger UI

Thực hiện các kịch bản kiểm thử sau:

| Tình huống kiểm thử | Kết quả mong đợi |
|---|---|
| Gọi API khi chưa đăng nhập, không có Token | `401 Unauthorized` |
| Đăng nhập bằng tài khoản hợp lệ            | Trả về JWT Token |
| Cashier truy cập API dành cho nhân viên    | `200 OK` |
| Cashier truy cập API chỉ dành cho Admin    | `403 Forbidden` |
| Admin truy cập API dành riêng cho Admin    | `200 OK` |
| Gửi dữ liệu khách hàng không hợp lệ        | `400 BadRequest` |
| Cashier thực hiện xóa khách hàng           | `403 Forbidden` |
| Admin thực hiện xóa khách hàng hợp lệ      | `204 NoContent` |

### 5.3. Tài khoản kiểm thử

Tài khoản mẫu được sử dụng theo bài thực hành:

| Tên đăng nhập | Mật khẩu | Vai trò |
|   `admin`     | `123456` | Admin   |
|   `cashier`   | `123456` | Cashier |

### 5.4. Kiểm thử trên giao diện WinForms

* Đăng nhập bằng tài khoản `cashier` / `123456`: Kiểm tra khả năng xem, tìm kiếm, thêm và sửa dữ liệu khách hàng. Nút Xóa phải bị vô hiệu hóa.
* Đăng nhập bằng tài khoản `admin` / `123456`: Kiểm tra khả năng thực hiện đầy đủ các chức năng được cấp quyền, bao gồm xóa khách hàng.
* Kiểm tra việc gửi Token trong các yêu cầu API để bảo đảm người dùng đã đăng nhập mới có thể truy cập các chức năng được bảo vệ.

---

## 👨‍💻 6. Tác giả

Họ tên sinh viên:** Tô Thị Thanh Trúc
Mã sinh viên:** 2124110273
Lớp học phần:** CCQ2411F

---
**Kết quả:** Hoàn thành bài thực hành Buổi 2 – Tích hợp bảo mật JWT, xác thực người dùng, phân quyền Admin/Cashier và kết nối WinForms Client với Web API thông qua Bearer Token.
