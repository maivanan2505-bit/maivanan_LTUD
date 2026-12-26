using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261227100000_RefreshAllSampleWards")]
public class RefreshAllSampleWards : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'81 Hoàng Cầm, Phường Linh Xuân, Thành phố Hồ Chí Minh' WHERE CustomerId = 6 AND Address = N'99-99A Trần Quốc Thảo, Phường Xuân Hòa, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'325 Nguyễn Văn Tăng, Phường Long Bình, Thành phố Hồ Chí Minh' WHERE CustomerId = 7 AND Address = N'82 Bà Huyện Thanh Quan, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'29 Lê Văn Việt, Phường Tăng Nhơn Phú, Thành phố Hồ Chí Minh' WHERE CustomerId = 8 AND Address = N'18 Đoàn Như Hài, Phường Xóm Chiếu, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'183 Đỗ Xuân Hợp, Phường Phước Long, Thành phố Hồ Chí Minh' WHERE CustomerId = 9 AND Address = N'85-87 Tân Vĩnh, Phường Khánh Hội, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'1341 Nguyễn Duy Trinh, Phường Long Trường, Thành phố Hồ Chí Minh' WHERE CustomerId = 10 AND Address = N'405 Hoàng Diệu, Phường Vĩnh Hội, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'8 Hồ Thị Nhung, Phường Bình Trưng, Thành phố Hồ Chí Minh' WHERE CustomerId = 11 AND Address = N'462-464-466 An Dương Vương, Phường Chợ Quán, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'602/39 Điện Biên Phủ, Phường Thạnh Mỹ Tây, Thành phố Hồ Chí Minh' WHERE CustomerId = 12 AND Address = N'780 Trần Hưng Đạo, Phường An Đông, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'134 Lê Văn Duyệt, Phường Gia Định, Thành phố Hồ Chí Minh' WHERE CustomerId = 13 AND Address = N'279 Hải Thượng Lãn Ông, Phường Chợ Lớn, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'332 Quang Trung, Phường Gò Vấp, Thành phố Hồ Chí Minh' WHERE CustomerId = 14 AND Address = N'154 Tháp Mười, Phường Bình Tây, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'159 Nguyễn Văn Trỗi, Phường Phú Nhuận, Thành phố Hồ Chí Minh' WHERE CustomerId = 15 AND Address = N'107 Cao Văn Lầu, Phường Bình Tiên, Thành phố Hồ Chí Minh';
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve customer address changes on rollback.
    }
}
