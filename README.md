# Nghiên cứu Kiến trúc RESTful Web API trong Xây dựng Phần mềm Quản lý Bán hàng

## Siêu thị Mini Thực phẩm Chay An Lạc

Đồ án tổ chức theo mô hình client–server. ASP.NET Core Web API cung cấp các tài nguyên REST qua HTTP/JSON kết nối SQL Server qua Entity Framework Core; ứng dụng Windows Forms gọi API bằng `HttpClient` và đính kèm JWT Bearer token sau khi đăng nhập.

## Kiến trúc giao diện Buổi 4 (`FormMainShell`)

Ứng dụng áp dụng kiến trúc đơn khung (**Single-Form Shell Architecture**) thay vì mở nhiều cửa sổ rời rạc. Các Form con được nhúng động vào vùng `panelMainContent` với `TopLevel = false`, `FormBorderStyle = FormBorderStyle.None`, `Dock = DockStyle.Fill`.

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                                FormMainShell                                │
├────────────────────┬────────────────────────────────────────────────────────┤
│  panelSidebar      │  panelTopHeader (lblTitle & lblUserInfo)               │
│  (Width = 230)     ├────────────────────────────────────────────────────────┤
│  - MiniMart POS    │                                                        │
│  - btnPOS          │  panelMainContent                                      │
│  - btnCategory     │  (Dock = Fill)                                         │
│  - btnProduct      │                                                        │
│  - btnCustomer     │  [Vùng nhúng động các Form con nghiệp vụ]              │
│  - btnReports      │  (FormPOS / FormCategory / FormProduct /               │
│  - btnUserManage   │   FormCustomer / FormQuickReport / FormUserManagement) │
│  ────────────────  │                                                        │
│  - panelUserFooter │                                                        │
│    (btnLogout)     │                                                        │
└────────────────────┴────────────────────────────────────────────────────────┘
```

- Khi chuyển màn hình, Form con trước đó được đóng và giải phóng (`Close()` / `Dispose()`), nút menu tương ứng được làm nổi bật (`HighlightActiveButton`), và tiêu đề `lblTitle` được cập nhật đồng bộ.
- Khi bấm **Đăng xuất**, `SessionManager.Clear()` xóa sạch JWT token, username và role trước khi quay về `FormLogin`.

### Danh sách các Form con động

| Form con | Mục đích & chức năng chính | Quyền truy cập |
|---|---|---|
| `FormPOS` | Quét mã vạch (Enter), giỏ hàng (65%) & thanh toán (35%), tra cứu SĐT khách hàng tích điểm, tính tiền thừa, phím tắt `F9` và gọi `POST /api/orders/checkout` | Admin, Cashier |
| `FormCategoryManagement` | Quản lý danh mục nhóm thực phẩm chay (CRUD & tìm kiếm); nút Xóa chỉ dành cho Admin | Admin, Warehouse |
| `FormProductManagement` | Lọc theo mã vạch/tên và nhóm hàng, hiển thị tồn kho (cảnh báo sắp hết hàng `<= 20`), CRUD sản phẩm đầy đủ | Admin, Warehouse |
| `FormCustomerManagement` | Quản lý khách hàng thành viên, điểm thưởng và hạng thẻ; nút Xóa chỉ dành cho Admin | Admin, Cashier |
| `FormQuickReport` | Chọn ngày xem báo cáo nhanh với 3 thẻ KPI màu nổi bật (Tổng số hóa đơn, Tổng doanh thu, Mặt hàng bán chạy nhất) | Admin |
| `FormUserManagement` | Quản trị danh sách tài khoản, tạo tài khoản mới, đặt lại mật khẩu, khóa/mở khóa tài khoản | Admin |

## Bảng phân quyền 3 vai trò (RBAC)

| Vai trò (Role) | Màn hình khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị chặn |
|---|---|---|---|
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Danh mục, Sản phẩm & Kho, Báo cáo doanh thu, Quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Khách hàng, Báo cáo doanh thu, Quản trị tài khoản |

### Bảo vệ phân quyền đa lớp (Defense-in-Depth)

1. **Lớp giao diện (Sidebar)**: `ApplyRolePermissions` ẩn các nút chức năng không thuộc vai trò.
2. **Lớp hành động (Action-level)**: Mỗi sự kiện click trong `FormMainShell` (đặc biệt `btnReports_Click`) kiểm tra lại `SessionManager.CurrentRole` trước khi mở Form con.
3. **Lớp máy chủ (Backend API)**: Các endpoint nhạy cảm yêu cầu JWT hợp lệ kèm `[Authorize(Roles = ...)]`:
   - `ProductsController`: `GET` yêu cầu đăng nhập; `POST`/`PUT`/`DELETE` chỉ `Admin,Warehouse`.
   - `OrdersController`: `POST /api/orders/checkout` chỉ `Admin,Cashier`.
   - `ReportsController`: `GET /api/reports/quick` chỉ `Admin`.
   - `UsersController`: toàn bộ chỉ `Admin`.

## API và tài khoản kiểm thử (15 tài khoản An Lạc)

| Nhóm | Tài khoản | Mật khẩu | Trạng thái |
|---|---|---|---|
| Admin | `admin`, `manager01` | `anlac@123` | Hoạt động |
| Cashier | `cashier01` đến `cashier09` | `cashier@123` | Hoạt động |
| Warehouse | `warehouse01` đến `warehouse03` | `wh@123` | Hoạt động |
| Khóa | `staff_lock` | `lock@123` | Đã khóa (`IsActive = false`) |

Các endpoint chính:

- **Auth**: `POST /api/auth/login`
- **Categories**: `GET`, `GET /{id}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}`
- **Products**: `GET` (lọc `keyword`, `categoryId`), `GET /with-category`, `GET /{id}`, `GET /barcode/{barcode}`, `POST`, `PUT /{id}`, `DELETE /{id}`
- **Customers**: `GET`, `GET /{id}`, `GET /phone/{phone}`, `GET /search?keyword=...`, `POST`, `PUT /{id}`, `DELETE /{id}`
- **Orders**: `POST /api/orders/checkout` (chạy trong EF Core transaction: trừ tồn kho, tạo hóa đơn & chi tiết, cộng điểm và cập nhật hạng thành viên)
- **Reports**: `GET /api/reports/quick?date=YYYY-MM-DD` (chỉ Admin; dữ liệu hóa đơn mẫu nằm trong khoảng `01/10/2026 – 07/10/2026`)
- **Users**: `GET`, `POST`, `PUT /{id}/password`, `PATCH /{id}/status` (mật khẩu lưu bằng PBKDF2, không thể tự khóa chính mình)

## Chạy ứng dụng

Mở Solution `Mini-SuperMarket-ToThiThanhTruc.sln` trong Visual Studio, đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` làm **Multiple startup projects** rồi nhấn Run. Nếu cổng HTTPS API khác `7153`, cập nhật `ApiClientService.Client.BaseAddress` trong `SessionManage.cs` cho khớp `launchSettings.json`.

## Tác giả

- Họ tên: Tô Thị Thanh Trúc
- Mã sinh viên: 2124110273
- Lớp học phần: CCQ2411F
