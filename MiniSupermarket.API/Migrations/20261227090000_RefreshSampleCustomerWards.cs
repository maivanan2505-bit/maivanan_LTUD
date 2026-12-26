using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261227090000_RefreshSampleCustomerWards")]
public class RefreshSampleCustomerWards : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'17 Chân Lý, Phường Thủ Đức, Thành phố Hồ Chí Minh' WHERE CustomerId = 1 AND Address = N'45-47 Lê Duẩn, Phường Sài Gòn, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'6-6A Phan Đăng Lưu, Phường Bình Thạnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 2 AND Address = N'30 Phùng Khắc Khoan, Phường Tân Định, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'2 đường số 5, Phường Hiệp Bình, Thành phố Hồ Chí Minh' WHERE CustomerId = 3 AND Address = N'92 Nguyễn Trãi, Phường Bến Thành, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'472 Tô Ngọc Vân, Phường Tam Bình, Thành phố Hồ Chí Minh' WHERE CustomerId = 4 AND Address = N'275 Nguyễn Trãi, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'355-355/5 Nơ Trang Long, Phường Bình Lợi Trung, Thành phố Hồ Chí Minh' WHERE CustomerId = 5 AND Address = N'611/20 Điện Biên Phủ, Phường Bàn Cờ, Thành phố Hồ Chí Minh';
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve customer address changes on rollback.
    }
}

