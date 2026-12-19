# Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng

## Siêu thị Mini Thực phẩm Chay An Lạc

Đồ án tổ chức theo mô hình client–server. ASP.NET Core Web API cung cấp các tài nguyên REST qua HTTP/JSON; ứng dụng Windows Forms gọi API bằng `HttpClient` và gửi JWT Bearer token sau khi đăng nhập.

## Kiến trúc giao diện Buổi 4

`FormMainShell` cung cấp một Sidebar, thanh tiêu đề và một vùng nội dung chính. Các màn hình nghiệp vụ được nhúng lần lượt trong vùng nội dung, thay vì mở thành các cửa sổ độc lập. Khi đổi màn hình, Form con trước đó được đóng; tiêu đề và nút Sidebar được cập nhật. Đăng xuất xóa token và thông tin phiên rồi đưa người dùng về đăng nhập.

Các Form con được nối từ Sidebar:

| Màn hình | Mục đích |
|---|---|
| `FormPOS` | Tra cứu sản phẩm theo mã vạch, lập giỏ hàng và tính tổng tiền |
| `FormCategoryManagement` | Quản lý nhóm thực phẩm chay |
| `FormProductManagement` | Xem, tìm sản phẩm và thông tin tồn kho |
| `FormCustomerManagement` | Quản lý khách hàng thành viên |
| `FormQuickReport` | Báo cáo nhanh theo ngày: số hóa đơn, doanh thu, mặt hàng bán chạy |
| `FormUserManagement` | Nạp tài khoản từ API; tạo tài khoản, đặt lại mật khẩu, khóa/mở khóa |

## Vai trò và quyền giao diện

| Vai trò | Màn hình mặc định | Được phép mở |
|---|---|---|
| Admin | Quản lý danh mục | POS, Danh mục, Sản phẩm, Khách hàng, Báo cáo, Tài khoản |
| Cashier | POS | POS, Khách hàng |
| Warehouse | Sản phẩm | Sản phẩm, Danh mục |

Báo cáo kiểm tra lại vai trò ngay trong sự kiện mở màn hình; API báo cáo cũng yêu cầu JWT có role Admin.

## API và tài khoản kiểm thử

| Nhóm | Tài khoản | Mật khẩu |
|---|---|---|
| Admin | `admin`, `manager01` | `anlac@123` |
| Cashier | `cashier01` đến `cashier09` | `cashier@123` |
| Warehouse | `warehouse01` đến `warehouse03` | `wh@123` |

Tài khoản được xác thực từ bảng `Users`; tài khoản `staff_lock` đang bị khóa nên không thể đăng nhập.

API quản trị người dùng (chỉ Admin, cần Bearer token): `GET /api/users`, `POST /api/users`, `PUT /api/users/{id}/password`, `PATCH /api/users/{id}/status`. Mật khẩu tạo mới và đặt lại được lưu dưới dạng PBKDF2. Người dùng đang đăng nhập không thể tự khóa tài khoản.

API báo cáo: `GET /api/reports/quick?date=YYYY-MM-DD` (Admin). Danh sách sản phẩm hiện được tải từ `GET /api/products/with-category`. Danh mục và khách hàng sử dụng các API hiện có.

## Chạy ứng dụng

Mở Solution trong Visual Studio, đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` làm Multiple startup projects rồi chạy. Nếu địa chỉ API hoặc cổng HTTPS khác cấu hình, cập nhật `ApiClientService` trong `SessionManage.cs` cho khớp `launchSettings.json`.

## Phạm vi hiện tại

Buổi 4 tập trung vào Shell, điều hướng và phân quyền giao diện. POS hiện tra cứu sản phẩm và tính giỏ hàng; thao tác ghi hóa đơn/thu tiền chưa được nối API. Form sản phẩm hiện tải và lọc danh sách; CRUD sản phẩm chưa nằm trong phần nối API hiện tại.

## Tác giả

- Họ tên: Tô Thị Thanh Trúc
- Mã sinh viên: 2124110273
- Lớp học phần: CCQ2411F
