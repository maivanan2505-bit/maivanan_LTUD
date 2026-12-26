# Happy Mart

## Thiết kế và Thi công Hệ thống POS Thu ngân tích hợp Quản lý Kho hàng

**Môn học** Lập trình Ứng dụng .NET Core

**Sinh viên** Mai Văn An

**MSSV** 2124110336

**Lớp** CCQ2111E
**Nhánh** buoi4

## Buổi 4 — Hệ thống POS và quản lý kho Happy Mart

`FormMainShell` là cửa sổ chính sau khi đăng nhập. Khung có thanh bên rộng 230 px, tiêu đề cao 60 px và vùng nội dung tự co giãn. Form con được nhúng bằng `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill`. Khi chuyển màn hình, form trước được đóng và giải phóng.

Các màn hình được nhúng trong khung

- `FormCategoryManagement` quản lý nhóm hàng.
- `FormCustomerManagement` quản lý khách hàng.
- `FormPOS` tra mã vạch, lập giỏ hàng, tính tiền và xác nhận hóa đơn.
- `FormProductManagement` quản lý sản phẩm và giá bán.
- `FormProductManagement` hiển thị tồn kho và cho phép nhập thêm hàng.
- `FormPracticeOrders` hiển thị đơn hàng và chi tiết.
- `FormQuickReport` tổng hợp doanh thu theo ngày.
- `FormUserManagement` quản trị tài khoản cho Admin.

Nút đang chọn được tô màu và tiêu đề cập nhật theo màn hình. Nút Đăng xuất đóng bàn làm việc để quay lại cửa sổ đăng nhập.

Trong POS, nhập mã vạch như `HM00001`, nhấn Enter, điều chỉnh giỏ hàng và nhập tiền khách đưa. Nhấn F9 để xem chi tiết và xác nhận. API lưu đơn, chi tiết và trừ tồn kho trong cùng giao dịch SQL. Không tích hợp dịch vụ thanh toán thật.

Màn hình Sản phẩm đọc tồn kho từ API. Admin và Warehouse có thể xác nhận nhập thêm số lượng. Thao tác nhập kho hiện cập nhật số lượng trực tiếp, chưa lưu lịch sử phiếu nhập riêng.

Các màn hình nghiệp vụ dùng API kết nối SQL Server. Tài khoản mẫu Admin, Cashier và Warehouse được dùng để đăng nhập và phân quyền.

## 1. Kiến trúc

Solution `Mini-SuperMarket-hotensinhvien.sln` gồm Web API ASP.NET Core .NET 8 và WinForms .NET 8. Swagger và WinForms cùng gọi API tại `https://localhost:7123`. API sử dụng Entity Framework Core Code First để lưu dữ liệu trong SQL Server.

## 2. Cơ sở dữ liệu

Database `MaiVanAnHappyMartDb` có sáu bảng. Migration `InitialCreateDatabase` tạo bảng, khóa chính, khóa ngoại và 15 dòng dữ liệu mẫu cho mỗi bảng.

| Bảng | Nội dung | Số dòng mẫu |
| --- | --- | ---: |
| Users | Nhân viên cửa hàng | 15 |
| Categories | Nhóm hàng | 15 |
| Products | Mã vạch, giá bán, số lượng tồn và nhóm hàng | 15 |
| Customers | Thông tin thành viên, điện thoại, điểm và hạng | 15 |
| Orders | Hóa đơn, nhân viên và khách hàng | 15 |
| OrderDetails | Sản phẩm, số lượng và đơn giá của hóa đơn | 15 |

Products liên kết Categories. Orders liên kết Users và Customers khi có khách hàng. OrderDetails liên kết Orders và Products. Các khóa chính dùng SQL Server IDENTITY.

## 3. Cấu hình và migration

Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`. Cấu hình hiện dùng SQL Express tại `localhost\\SQLEXPRESS` với tài khoản Windows hiện tại. Điều chỉnh tên máy chủ nếu dùng instance khác.

Mở Package Manager Console trong Visual Studio, chọn project mặc định `MiniSupermarket.API`, rồi chạy:

```powershell
Update-Database
```

Lệnh tạo migration mới khi thay đổi model

```powershell
Add-Migration TenMigration
Update-Database
```

Hoặc dùng CLI tại thư mục solution, sau khi cài công cụ `dotnet-ef` phiên bản 8

```cmd
dotnet ef database update --project MiniSupermarket.API --startup-project MiniSupermarket.API
```

Trong SQL Server Management Studio, chọn database `MaiVanAnHappyMartDb` và mở script `MiniSupermarket.API/Data/VerifyRows.sql` để đối chiếu số dòng.

## 4. Chạy ứng dụng

Mở solution bằng Visual Studio. Chạy `MiniSupermarket.API` với profile `MiniSupermarket.API` và mở Swagger tại `https://localhost:7123/swagger`. Chạy thêm `MiniSupermarket.WinForms` hoặc đặt hai project làm Multiple startup projects.

Có thể chạy bằng hai cửa sổ CMD từ thư mục solution

```cmd
cd /d D:\Mini-SuperMarket-MaiVanAn
set DOTNET_ROLL_FORWARD=Major
dotnet run --project MiniSupermarket.API
```

```cmd
cd /d D:\Mini-SuperMarket-MaiVanAn
set DOTNET_ROLL_FORWARD=Major
dotnet run --project MiniSupermarket.WinForms
```

## 5. Kiểm tra dữ liệu

Swagger có các thao tác xem, tìm kiếm, thêm, cập nhật và xóa nhóm hàng, khách hàng. Khi thêm nhóm hàng hoặc khách hàng, SQL Server tự sinh mã. Nhóm hàng đã có sản phẩm và khách hàng đã có hóa đơn được giữ lại để duy trì liên kết dữ liệu.

WinForms mở cửa sổ đăng nhập và bàn làm việc với các màn hình quản lý được nhúng. Thao tác gửi đến cùng API. Dùng nút Tải lại để xem dữ liệu mới.

API dùng truy vấn EF Core bất đồng bộ với `AsNoTracking`, `ToListAsync`, `FindAsync` và `SaveChangesAsync`.

## 6. Cấu trúc chính

- `MiniSupermarket.API/Models` chứa sáu thực thể.
- `MiniSupermarket.API/Data/SupermarketDbContext.cs` khai báo bảng, quan hệ và dữ liệu mẫu.
- `MiniSupermarket.API/Migrations` chứa migration và model snapshot.
- `MiniSupermarket.API/Controllers` chứa các API hiện có.
- `MiniSupermarket.WinForms` chứa các cửa sổ và mã gọi API.

## 7. Xem 6 bảng trong Visual Studio

WinForms dùng API đọc và ghi SQL Server cho nhóm hàng, khách hàng, sản phẩm và đơn hàng. Mục đơn hàng hiển thị chi tiết từ OrderDetails. Admin có thể xem danh sách nhân viên từ Users. POS lưu hóa đơn và trừ tồn kho trong cùng giao dịch SQL khi xác nhận tính hóa đơn. Không tích hợp thanh toán thật.

Các đường dẫn đọc dữ liệu gồm `/api/users`, `/api/categories`, `/api/products`, `/api/customers`, `/api/orders` và `/api/order-details`. API yêu cầu JWT. Users chỉ dành cho Admin. Admin và Warehouse được thêm, sửa, xóa sản phẩm.

Mở `Mini-SuperMarket-hotensinhvien.sln`. Trong Solution Explorer, nhấp phải `MiniSupermarket.TableViewer` và chọn **Set as Startup Project**, sau đó nhấn F5.

Cửa sổ hiển thị đồng thời sáu bảng Users, Categories, Products, Customers, Orders và OrderDetails. Cuộn trong từng bảng để xem các dòng, bấm **Tải lại dữ liệu** để đọc lại từ SQL Server. Cửa sổ chỉ đọc. Bảng Users không hiển thị mật khẩu.

Ứng dụng đọc kết nối hiện có trong `MiniSupermarket.API/appsettings.json`. SQL Server và cơ sở dữ liệu trong cấu hình phải đang hoạt động. Nếu không tải được, cửa sổ sẽ báo lỗi kết nối.

## 8. Hoàn thiện thực hành buổi 4

WinForms dùng một cửa sổ `FormMainShell` gồm thanh bên trái rộng 230 px, thanh tiêu đề 60 px và vùng nội dung. Khi chọn chức năng, ứng dụng đóng form cũ rồi nhúng form mới với `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`. Nút đang chọn đổi màu và tiêu đề cập nhật theo màn hình. Đăng xuất xóa JWT, tên và vai trò trong phiên rồi quay về đăng nhập.

| Vai trò | Màn hình mặc định | Chức năng trên thanh bên |
| --- | --- | --- |
| Admin | Nhóm hàng | Bán hàng, Danh mục, Sản phẩm, Khách hàng, Đơn hàng, Báo cáo doanh thu, Quản trị tài khoản |
| Cashier | Bán hàng | Bán hàng, Khách hàng, Danh sách sản phẩm, Đơn hàng của mình |
| Warehouse | Sản phẩm | Danh mục, Sản phẩm và nhập kho trong màn hình sản phẩm |

Các form con gồm `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport` và `FormUserManagement`. Báo cáo chọn ngày, hiển thị ba chỉ số số hóa đơn, doanh thu và mặt hàng bán chạy. Quản trị tài khoản hỗ trợ tạo tài khoản, đặt lại mật khẩu và khóa/mở khóa. API kiểm tra JWT và vai trò cho từng chức năng, bao gồm báo cáo chỉ dành cho Admin. Khách hàng chỉ Admin được xóa.

Thu ngân có thể tra cứu danh sách sản phẩm ở chế độ chỉ đọc và xem các đơn hàng do mình lập. Admin xem được đơn hàng của mọi nhân viên.

Chọn đơn hàng để xem khách hàng, số điện thoại, địa chỉ, nhân viên và từng dòng sản phẩm gồm số lượng, đơn giá, thành tiền. Quản trị tài khoản hỗ trợ tạo, cập nhật họ tên và vai trò, đặt lại mật khẩu, khóa hoặc mở khóa.

Địa chỉ khách hàng mẫu dùng số nhà, đường, phường và thành phố. Các địa chỉ tham khảo trụ sở công khai trong [danh sách phường sau sắp xếp](https://thanhuytphcm.vn/tin-tuc/thanh-pho-ho-chi-minh-hom-nay-van-hanh-thu-nghiem-102-phuong-xa-moi-1491937154). Đây là dữ liệu minh họa. Migration chỉ thay các địa chỉ mẫu cũ khớp dữ liệu ban đầu.

### Tài khoản kiểm thử

Mật khẩu ban đầu của 15 tài khoản là `123456`. Mật khẩu được băm khi khởi tạo trong môi trường thực hành.

| STT | Tên đăng nhập | Họ tên | Vai trò |
| ---: | --- | --- | --- |
| 1 | admin01 | Nguyễn Quản Trị | Admin |
| 2 | admin02 | Trần Giám Đốc | Admin |
| 3 | cashier01 | Lê Thu Ngân | Cashier |
| 4 | cashier02 | Phạm Bán Hàng | Cashier |
| 5 | cashier03 | Hoàng Thu Ngân | Cashier |
| 6 | cashier04 | Vũ Thị Quầy | Cashier |
| 7 | cashier05 | Đỗ Bán Lẻ | Cashier |
| 8 | ware01 | Ngô Quản Kho | Warehouse |
| 9 | ware02 | Bùi Kiểm Kê | Warehouse |
| 10 | ware03 | Dương Thủ Kho | Warehouse |
| 11 | ware04 | Lý Nhập Hàng | Warehouse |
| 12 | admin_backup | Đặng Hỗ Trợ | Admin |
| 13 | cashier06 | Hồ Ca Chiều | Cashier |
| 14 | ware05 | Trương Vận Chuyển | Warehouse |
| 15 | supervisor | Mai Giám Sát | Admin |

### Kiểm thử

1. Chạy API và WinForms theo mục 4. Đăng nhập lần lượt `admin01`, `cashier01`, `ware01` và kiểm tra thanh bên, màn hình mặc định, tiêu đề và nút đang chọn.
2. Với Admin, mở báo cáo, chọn ngày có hóa đơn và bấm Xem báo cáo. Kiểm tra ba chỉ số và quản trị tài khoản.
3. Trong Swagger, gọi `POST /api/Auth/login`, lấy token rồi nhập vào Authorize. Gọi `GET /api/orders/reports/daily?date=2026-01-01`. Admin nhận 200, Cashier và Warehouse nhận 403. Không gửi JWT nhận 401.
4. Bấm Đăng xuất và kiểm tra màn hình đăng nhập. Đổi tài khoản để kiểm tra quyền mới.

## 9. Tác giả

* **Họ tên sinh viên:** Mai Văn An
* **Mã sinh viên:** 2124110336
* **Lớp học phần:** CCQ2111E
