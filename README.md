# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Buổi 1:** Xây dựng RESTful Web API (In-Memory) và kết nối WinForms Client (CRUD)  
> **Buổi 2:** Xác thực JWT, phân quyền Admin/Cashier và đăng nhập trên WinForms

---

## 🏗️ 1. Mô hình kiến trúc hệ thống

Dự án gồm hai project trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8), quản lý dữ liệu nhóm hàng và khách hàng, cung cấp API CRUD, tìm kiếm, đăng nhập và phân quyền.
- **`MiniSupermarket.WinForms` (Client):** Ứng dụng Windows Forms (.NET 8), sử dụng `HttpClient` và `System.Net.Http.Json` để gọi API, hiển thị dữ liệu trên `DataGridView` và gửi token sau khi đăng nhập.

## 🛠️ 2. Công nghệ và công cụ

- **Ngôn ngữ:** C# (.NET 8)
- **Backend:** ASP.NET Core Web API, Controllers, LINQ, dữ liệu In-Memory
- **Frontend:** Windows Forms, `HttpClient`, `System.Net.Http.Json`
- **Xác thực và phân quyền:** JWT Bearer, `[Authorize]`, vai trò `Admin` và `Cashier`
- **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
- **Môi trường phát triển:** Visual Studio 2022 / 2026

## 📂 3. Cấu trúc Solution

```text
LapTrinhUngDung/
├── Mini-SuperMarket-KieuChauKiet/
│   ├── MiniSupermarket.sln
│   ├── MiniSupermarket.API/
│   │   ├── Models/
│   │   │   ├── Category.cs
│   │   │   └── Customer.cs
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── CategoriesController.cs
│   │   │   └── CustomersController.cs
│   │   └── Program.cs
│   └── MiniSupermarket.WinForms/
│       ├── FormLogin.cs
│       ├── FormCategoryManagement.cs
│       ├── FormCustomerManagement.cs
│       ├── ApiClientService.cs
│       └── SessionManager.cs
└── README.md
```

### Buổi 1 — Quản lý nhóm hàng và khách hàng

- **Nhóm hàng:** Xem, thêm, sửa, xóa và tìm kiếm nhóm hàng.
- **Khách hàng thân thiết:** Xem, thêm, sửa, xóa, tìm kiếm và kiểm tra trùng số điện thoại.
- Dữ liệu được lưu trong RAM và trở về dữ liệu mẫu khi khởi động lại API.

### Buổi 2 — Đăng nhập và phân quyền

- `POST /api/auth/login` kiểm tra tài khoản và cấp JWT có hiệu lực **2 giờ**.
- `FormLogin` hiển thị khi mở WinForms. Sau khi đăng nhập, `SessionManager` lưu token và vai trò trong bộ nhớ. `ApiClientService` tự đính kèm token khi gọi các API cần xác thực.
- **Admin** truy cập được API quản trị và được xóa khách hàng.
- **Cashier** truy cập được API dành cho thu ngân. Nút **Xóa** khách hàng bị khóa trên WinForms và API xóa trả về `403` nếu gọi bằng tài khoản này.
- Nút **Đăng xuất** xóa phiên đăng nhập và mở lại `FormLogin`.

Hai tài khoản mẫu dùng trong môi trường **Development**:

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | Quản trị viên |
| `cashier` | `123456` | Thu ngân |

## 🚀 4. Chạy và kiểm thử dự án

### 4.1. Chạy đồng thời API và WinForms

1. Mở `MiniSupermarket.sln` trong Visual Studio.
2. Chọn cấu hình chạy **API và WinForms** nếu đã có. Nếu chưa có, nhấp phải vào Solution → **Configure Startup Projects** → **Multiple startup projects**.
3. Đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, với API ở trên WinForms.
4. Nhấn **F5**. Mở Swagger tại [https://localhost:7123/swagger](https://localhost:7123/swagger) và dùng tài khoản mẫu để đăng nhập WinForms.

Nếu đổi cổng HTTPS của API trong `launchSettings.json`, cập nhật `BaseAddress` trong `ApiClientService.cs` cho trùng cổng.

### 4.2. Kiểm chứng JWT và phân quyền trên Swagger UI

1. Khi chưa dán token vào **Authorize**, gọi `GET /api/categories` bằng **Try it out → Execute**. Kiểm tra mã `401` tại **Server response**.
2. Gọi `POST /api/auth/login` với tài khoản thu ngân:

   ```json
   {
     "username": "cashier",
     "password": "123456"
   }
   ```

3. Sao chép giá trị `token` trong **Response body**. Bấm **Authorize**, dán chuỗi token vào ô **Value**, rồi bấm **Authorize → Close**. Swagger tự thêm tiền tố `Bearer`.
4. Gọi `GET /api/categories/staff-pos` và `GET /api/categories/admin-dashboard`. Đối chiếu mã HTTP theo bảng dưới.
5. Đăng nhập lại bằng `admin`. Trong hộp **Authorize**, bấm **Logout**, dán token mới và gọi lại `GET /api/categories/admin-dashboard`.

| Trạng thái đăng nhập | API | Kết quả mong đợi |
| --- | --- | --- |
| Chưa đăng nhập | `GET /api/categories` | `401 Unauthorized` |
| Cashier | `GET /api/categories/staff-pos` | `200 OK` |
| Cashier | `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Admin | `GET /api/categories/admin-dashboard` | `200 OK` |

## 👨‍💻 5. Tác giả

- **Họ tên sinh viên:** Kiều Châu Kiệt
- **Mã sinh viên:** 2124110300
- **Lớp học phần:** CCQ2411E
