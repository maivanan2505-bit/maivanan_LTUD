# HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
> **Bài thực hành:** Buổi 1 và Buổi 2 – CRUD, JWT, phân quyền vai trò và validation dữ liệu

---

## 1. Mô hình kiến trúc hệ thống (Client - Server)

Solution gồm hai project độc lập, giao tiếp qua HTTP API:

* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API trên .NET 8.0, quản lý danh mục và khách hàng bằng dữ liệu In-Memory, cung cấp các endpoint CRUD và tìm kiếm.
* **`MiniSupermarket.WinForms` (Frontend Client):** Windows Forms trên .NET 8.0, dùng `HttpClient` và `System.Net.Http.Json` để gọi API, hiển thị dữ liệu trên `DataGridView`.

## 2. Công nghệ và công cụ

* **Ngôn ngữ:** C# / .NET 8.0
* **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ
* **Frontend:** Windows Forms, `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`)
* **Môi trường phát triển:** Visual Studio 2022 trở lên

## 3. Cấu trúc solution và phân hệ

```text
Mini-SuperMarket-hotensinhvien/
├── Mini-SuperMarket-hotensinhvien.sln
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   │   ├── AuthController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Properties/launchSettings.json
│   ├── MiniSupermarket.API.csproj
│   └── Program.cs
├── MiniSupermarket.WinForms/
│   ├── FormCategoryManagement.cs
│   ├── FormCustomerManagement.cs
│   ├── FormLogin.cs
│   ├── SessionManager.cs
│   ├── MiniSupermarket.WinForms.csproj
│   └── Program.cs
├── .gitignore
└── README.md
```

### Quản lý nhóm hàng

`/api/categories` hỗ trợ lấy toàn bộ dữ liệu, lấy theo ID, tìm kiếm theo tên, thêm, sửa và xóa. API khởi chạy với năm nhóm hàng mẫu.

### Quản lý khách hàng thân thiết

`/api/customers` hỗ trợ lấy toàn bộ dữ liệu, lấy theo ID, tìm theo tên hoặc số điện thoại, thêm, sửa và xóa. API khởi chạy với năm khách hàng mẫu, yêu cầu tên và số điện thoại, đồng thời trả về HTTP 409 khi số điện thoại bị trùng.

## 4. Hướng dẫn chạy và kiểm thử

1. Mở `Mini-SuperMarket-hotensinhvien.sln` bằng Visual Studio.
2. Chạy `MiniSupermarket.API` trước và mở Swagger UI tại `https://localhost:7123/swagger`.
3. Thử GET `/api/categories` khi chưa đăng nhập để xác nhận 401. Đăng nhập tại POST `/api/auth/login`, rồi bấm **Authorize** và nhập JWT.
4. Với token Cashier, xác nhận GET `/api/categories/staff-pos` trả 200, GET `/api/categories/admin-dashboard` trả 403; thử POST `/api/customers` với số điện thoại sai định dạng hoặc điểm âm để nhận 400.
5. Với token Admin, xác nhận GET `/api/categories/admin-dashboard` trả 200 và DELETE `/api/customers/{id}` được phép. WinForms mở FormLogin trước; dùng tài khoản `admin / 123456` hoặc `cashier / 123456`.
6. Có thể đặt cả hai project thành **Multiple startup projects** trong Solution Properties để chạy đồng thời. Giữ cổng HTTPS của API là `7123`, trùng với `BaseAddress` trong các form WinForms.

Dữ liệu đang được lưu trong RAM nên sẽ trở về dữ liệu mẫu khi khởi động lại Web API.

## 5. Bảo mật Buổi 2

`POST /api/auth/login` cấp JWT cho tài khoản mẫu `admin / 123456` (vai trò Admin) hoặc `cashier / 123456` (vai trò Cashier). API danh mục yêu cầu JWT hợp lệ; `/api/categories/admin-dashboard` chỉ cho Admin và `/api/categories/staff-pos` cho Admin hoặc Cashier. API khách hàng yêu cầu Admin hoặc Cashier cho các thao tác xem, tìm, thêm, sửa; chỉ Admin được xóa. Model Customer dùng Data Annotations để kiểm tra tên, số điện thoại, địa chỉ và điểm tích lũy; dữ liệu không hợp lệ trả HTTP 400.

WinForms mở FormLogin trước, lưu token và vai trò trong SessionManager, gửi Bearer Token ở các lời gọi API. Form khách hàng khóa nút Xóa khi người đăng nhập là Cashier.

## 5. Tác giả

* **Họ tên sinh viên:** Mai Văn An
* **Mã sinh viên:** 2124110336
* **Lớp học phần:** CCQ2111E
