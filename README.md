# Happy Mart

## Thiết kế và Thi công Hệ thống POS Thu ngân tích hợp Quản lý Kho hàng

**Môn học** Lập trình Ứng dụng .NET Core

**Sinh viên** Mai Văn An

**MSSV** 2124110336

**Lớp** CCQ2111E
**Nhánh** buoi4

## Buổi 4 — Khung giao diện Happy Mart

`FormMainShell` là cửa sổ chính sau khi đăng nhập. Khung có thanh bên rộng 230 px, tiêu đề cao 60 px và vùng nội dung tự co giãn. Form con được nhúng bằng `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill`. Khi chuyển màn hình, form trước được đóng và giải phóng.

Các màn hình hiện đã nhúng

- `FormCategoryManagement` quản lý nhóm hàng.
- `FormCustomerManagement` quản lý khách hàng.

Nút đang chọn được tô màu và tiêu đề cập nhật theo màn hình. Nút Đăng xuất đóng bàn làm việc để quay lại cửa sổ đăng nhập.

Các lớp giao diện nghiệp vụ bổ sung

- `FormPOS` có giỏ hàng, tra mã vạch, khách hàng, tính tiền thừa và phím F9.
- `FormProductManagement` có bộ lọc, danh sách và biểu mẫu sản phẩm.
- `FormQuickReport` có chọn ngày và ba thẻ tổng hợp.

Menu mở được POS, sản phẩm và báo cáo. POS gọi API thực hành `/api/pos-practice` để tra mã vạch và tính hóa đơn. Nhập `HM00001` đến `HM00005` rồi nhấn Enter. Số khách mẫu là `0000000000`. Nhập tiền khách đưa và nhấn F9 để xem kết quả tính tiền.

POS, Sản phẩm, Đơn hàng và Báo cáo gọi API thực hành. F9 tạo đơn thực hành trong bộ nhớ. Báo cáo tổng hợp theo ngày.

Danh mục và đơn thực hành nằm trong bộ nhớ API và được đặt lại khi khởi động lại. Không thu tiền hay trừ tồn kho thật. Mục Nhóm hàng và Khách hàng hiện có dùng API SQL Server riêng. Chức năng quản trị tài khoản và phân quyền theo vai trò chưa hoàn thành.

`SalesService` chứa nghiệp vụ lưu hóa đơn và trừ tồn kho trong cùng giao dịch SQL. POS có nút tăng, giảm và bỏ dòng giỏ hàng. Dịch vụ bán hàng chưa được nối vào API và WinForms, nên chưa thể thanh toán thật từ giao diện.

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

Các đường dẫn đọc dữ liệu gồm `/api/users`, `/api/categories`, `/api/products`, `/api/customers`, `/api/orders` và `/api/order-details`. API yêu cầu JWT. Users chỉ dành cho Admin. API sản phẩm chỉ cho Admin thêm, sửa, xóa.

Mở `Mini-SuperMarket-hotensinhvien.sln`. Trong Solution Explorer, nhấp phải `MiniSupermarket.TableViewer` và chọn **Set as Startup Project**, sau đó nhấn F5.

Cửa sổ hiển thị đồng thời sáu bảng Users, Categories, Products, Customers, Orders và OrderDetails. Cuộn trong từng bảng để xem các dòng, bấm **Tải lại dữ liệu** để đọc lại từ SQL Server. Cửa sổ chỉ đọc. Bảng Users không hiển thị mật khẩu.

Ứng dụng đọc kết nối hiện có trong `MiniSupermarket.API/appsettings.json`. SQL Server và cơ sở dữ liệu trong cấu hình phải đang hoạt động. Nếu không tải được, cửa sổ sẽ báo lỗi kết nối.

## 8. Tác giả

* **Họ tên sinh viên:** Mai Văn An
* **Mã sinh viên:** 2124110336
* **Lớp học phần:** CCQ2111E
