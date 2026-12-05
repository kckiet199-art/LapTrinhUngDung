# Mini Supermarket - Thực hành Buổi 2

**Kiều Châu Kiệt** · MSSV **2124110300** · Lớp **CCQ2411E**

Solution gồm ASP.NET Core Web API và Windows Forms trên .NET 8. Dữ liệu nhóm hàng và khách hàng được lưu trong RAM và trở về dữ liệu mẫu khi khởi động lại API.

## Đăng nhập và phân quyền

- `AuthController` cấp JWT có hiệu lực 2 giờ qua `POST /api/auth/login`. API xác thực chữ ký, nơi phát hành, đối tượng nhận và thời hạn của JWT.
- `FormLogin` mở khi khởi chạy WinForms. Sau khi đăng nhập, `SessionManager` giữ token và vai trò trong bộ nhớ. `ApiClientService` gắn Bearer token vào các yêu cầu CRUD và tìm kiếm. Nút **Đăng xuất** xóa phiên và mở lại màn hình đăng nhập.
- Hai tài khoản dưới đây dùng trong môi trường **Development**. API tự tạo khóa ký ngẫu nhiên khi khởi động nếu chưa cấu hình `JwtSettings:Secret`.

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

| Chức năng | Admin | Cashier |
| --- | --- | --- |
| CRUD và tìm kiếm nhóm hàng | Có | Có |
| `GET /api/categories/admin-dashboard` | Có | 403 |
| `GET /api/categories/staff-pos` | Có | Có |
| Xem, tìm, thêm và sửa khách hàng | Có | Có |
| Xóa khách hàng | Có | 403, nút Xóa bị khóa trong WinForms |

## Chạy trong Visual Studio

1. Mở `MiniSupermarket.sln` với Visual Studio hỗ trợ .NET 8 và hai workload **ASP.NET and web development** và **.NET desktop development**. Để Visual Studio khôi phục các gói NuGet.
2. Chọn cấu hình khởi chạy cả API và WinForms. Nếu cấu hình chưa có, mở **Configure Startup Projects**, chọn **Multiple startup projects** rồi đặt **Start** cho cả hai, để API phía trên WinForms.
3. Nhấn **F5** và chờ [Swagger](https://localhost:7123/swagger) mở. Nếu máy chưa tin cậy chứng chỉ HTTPS phát triển, chạy `dotnet dev-certs https --trust` rồi mở lại solution.
4. Đăng nhập trên WinForms và lần lượt thử với hai tài khoản mẫu. Nếu đổi cổng API trong `launchSettings.json`, cập nhật `BaseAddress` trong `ApiClientService.cs`.

## Kiểm thử trên Swagger

Gọi `POST /api/auth/login` với JSON sau. Sao chép giá trị trường `token`, bấm **Authorize** và dán token. Swagger tự thêm tiền tố `Bearer`. Khi đổi tài khoản, dùng **Logout** trong hộp thoại Authorize rồi nhập token mới.

```json
{ "username": "cashier", "password": "123456" }
```

| Kịch bản | Thao tác | HTTP mong đợi |
| --- | --- | --- |
| Chưa đăng nhập | `GET /api/categories` hoặc `GET /api/customers` | 401 |
| Sai mật khẩu | `POST /api/auth/login` | 401 |
| Cashier vào POS | `GET /api/categories/staff-pos` | 200 |
| Cashier vào trang Admin | `GET /api/categories/admin-dashboard` | 403 |
| Admin vào trang Admin | `GET /api/categories/admin-dashboard` | 200 |
| Cashier thêm khách sai dữ liệu | `POST /api/customers` với `phoneNumber: "12345"` hoặc `rewardPoints: -10` | 400 |
| Cashier thêm khách hợp lệ | `POST /api/customers` với dữ liệu mẫu bên dưới | 201 |
| Cashier tìm khách | `GET /api/customers/search?keyword=0900000003` | 200 |
| Cashier sửa khách | `PUT /api/customers/{id}` với dữ liệu hợp lệ | 204 |
| Cashier xóa khách | `DELETE /api/customers/{id}` | 403 |
| Admin xóa khách | `DELETE /api/customers/{id}` | 204 |

Thay `{id}` bằng `customerId` của khách vừa thêm. Để chạy lại ca thêm khách, đổi sang số điện thoại chưa có hoặc khởi động lại API.

```json
{
  "fullName": "Lê Minh",
  "phoneNumber": "0900000003",
  "address": "Phan Rang",
  "rewardPoints": 0,
  "membershipRank": "Chuẩn"
}
```

`fullName` là tên trường của dự án Buổi 1, tương ứng với `CustomerName` trong đề. Họ tên dài 2–100 ký tự, địa chỉ tối đa 250 ký tự và điểm tích lũy từ 0 đến 1.000.000. Số điện thoại được chuẩn hóa về 10 chữ số bắt đầu bằng `0`. API trả `409` nếu số đã thuộc khách hàng khác.
