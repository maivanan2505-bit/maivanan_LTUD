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
│   ├── wwwroot/swagger-session.js
│   ├── MiniSupermarket.API.csproj
│   └── Program.cs
├── MiniSupermarket.WinForms/
│   ├── FormHome.cs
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
3. Trong Swagger, chọn mẫu **Admin login** hoặc **Cashier login** tại POST `/api/Auth/login`, bấm **Try it out** rồi **Execute**. Các mẫu chỉ điền sẵn thông tin; chưa đăng nhập cho đến khi JWT được Authorize. Nhãn trạng thái cố định hiển thị **CHƯA ĐĂNG NHẬP**, **ĐÃ ĐĂNG NHẬP ADMIN** hoặc **ĐÃ ĐĂNG NHẬP CASHIER** dựa trên JWT hiện tại.
4. Khi chưa đăng nhập, GET `/api/Customers` hoặc GET `/api/Categories` phải trả 401. Chỉ các endpoint có `[Authorize]` yêu cầu token; login không yêu cầu token.
5. Sao chép JWT từ phản hồi đăng nhập, bấm **Authorize** và dán token thuần. Với Cashier: staff-pos trả 200, admin-dashboard trả 403, POST customer sai dữ liệu trả 400, DELETE customer trả 403. Với Admin: admin-dashboard trả 200 và DELETE customer tồn tại trả 204.
6. Đổi vai trò bằng cách đăng nhập tài khoản khác trong Swagger rồi thay token trong **Authorize**. Swagger giữ một vai trò được ủy quyền tại một thời điểm; **Logout** xóa trạng thái xác thực và nhãn trở về **CHƯA ĐĂNG NHẬP**.
7. WinForms mở cửa sổ Đăng nhập riêng; sau đăng nhập mở cửa sổ Trang chủ riêng. Nhóm hàng và Khách hàng cũng mở thành các cửa sổ riêng. Mỗi cửa sổ gọi cùng Web API, và nút **Tải lại** hoặc kích hoạt lại cửa sổ sẽ đọc dữ liệu mới từ API.
8. Có thể đặt cả hai project thành **Multiple startup projects** trong Solution Properties để chạy đồng thời. Giữ cổng HTTPS của API là `7123`, trùng với `BaseAddress` trong Swagger và WinForms.

Dữ liệu do Web API quản lý ở phía server và được chia sẻ giữa Swagger cùng mọi cửa sổ WinForms trong khi API đang chạy. Theo phạm vi bài Buổi 1-2, dữ liệu được lưu In-Memory nên trở về dữ liệu mẫu khi khởi động lại Web API.

## 5. Bảo mật Buổi 2

`POST /api/auth/login` cấp JWT cho tài khoản mẫu `admin / 123456` (vai trò Admin) hoặc `cashier / 123456` (vai trò Cashier). API danh mục yêu cầu JWT hợp lệ; `/api/categories/admin-dashboard` chỉ cho Admin và `/api/categories/staff-pos` cho Admin hoặc Cashier. API khách hàng yêu cầu Admin hoặc Cashier cho các thao tác xem, tìm, thêm, sửa; chỉ Admin được xóa. Model Customer dùng Data Annotations để kiểm tra tên, số điện thoại, địa chỉ và điểm tích lũy; dữ liệu không hợp lệ trả HTTP 400.

WinForms mở FormLogin trước, lưu token và vai trò trong SessionManager, gửi Bearer Token ở các lời gọi API. Form khách hàng khóa nút Xóa khi người đăng nhập là Cashier. Hai form quản lý gọi cùng API với Swagger; thay đổi được chia sẻ và hiển thị sau khi tải lại hoặc kích hoạt cửa sổ.

## 5. Chạy bằng CMD

Mở cửa sổ CMD thứ nhất tại thư mục solution để chạy API và bật Swagger:

```cmd
cd /d D:\Mini-SuperMarket-MaiVanAn
set ASPNETCORE_ENVIRONMENT=Development
set DOTNET_ROLL_FORWARD=Major
dotnet MiniSupermarket.API\bin\Debug\net8.0\MiniSupermarket.API.dll --urls https://localhost:7123
```

Mở cửa sổ CMD thứ hai để chạy ứng dụng WinForms:

```cmd
cd /d D:\Mini-SuperMarket-MaiVanAn
set DOTNET_ROLL_FORWARD=Major
dotnet MiniSupermarket.WinForms\bin\Debug\net8.0-windows\MiniSupermarket.WinForms.dll
```

Giữ cửa sổ API chạy trong khi sử dụng Swagger và WinForms. Cả hai client cùng gọi `https://localhost:7123/api/`. Bấm **Tải lại** hoặc kích hoạt lại cửa sổ quản lý để lấy thay đổi mới nhất.

## 6. Tác giả

* **Họ tên sinh viên:** Mai Văn An
* **Mã sinh viên:** 2124110336
* **Lớp học phần:** CCQ2111E
