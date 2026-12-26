using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    public partial class CustomerWardAddresses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'45-47 Lê Duẩn, Phường Sài Gòn, Thành phố Hồ Chí Minh' WHERE CustomerId = 1 AND Address IN (N'12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh', N'Quận 1, TP. HCM', N'Quận 1, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'30 Phùng Khắc Khoan, Phường Tân Định, Thành phố Hồ Chí Minh' WHERE CustomerId = 2 AND Address IN (N'45 Trần Não, Quận 2, TP. Hồ Chí Minh', N'Quận 2, TP. HCM', N'Quận 2, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'92 Nguyễn Trãi, Phường Bến Thành, Thành phố Hồ Chí Minh' WHERE CustomerId = 3 AND Address IN (N'78 Võ Văn Tần, Quận 3, TP. Hồ Chí Minh', N'Quận 3, TP. HCM', N'Quận 3, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'275 Nguyễn Trãi, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 4 AND Address IN (N'26 Hoàng Diệu, Quận 4, TP. Hồ Chí Minh', N'Quận 4, TP. HCM', N'Quận 4, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'611/20 Điện Biên Phủ, Phường Bàn Cờ, Thành phố Hồ Chí Minh' WHERE CustomerId = 5 AND Address IN (N'113 Nguyễn Trãi, Quận 5, TP. Hồ Chí Minh', N'Quận 5, TP. HCM', N'Quận 5, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'99-99A Trần Quốc Thảo, Phường Xuân Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 6 AND Address IN (N'64 Hậu Giang, Quận 6, TP. Hồ Chí Minh', N'Quận 6, TP. HCM', N'Quận 6, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'82 Bà Huyện Thanh Quan, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh' WHERE CustomerId = 7 AND Address IN (N'25 Nguyễn Thị Thập, Quận 7, TP. Hồ Chí Minh', N'Quận 7, TP. HCM', N'Quận 7, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'18 Đoàn Như Hài, Phường Xóm Chiếu, Thành phố Hồ Chí Minh' WHERE CustomerId = 8 AND Address IN (N'91 Phạm Thế Hiển, Quận 8, TP. Hồ Chí Minh', N'Quận 8, TP. HCM', N'Quận 8, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'85-87 Tân Vĩnh, Phường Khánh Hội, Thành phố Hồ Chí Minh' WHERE CustomerId = 9 AND Address IN (N'38 Lê Văn Việt, Quận 9, TP. Hồ Chí Minh', N'Quận 9, TP. HCM', N'Quận 9, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'405 Hoàng Diệu, Phường Vĩnh Hội, Thành phố Hồ Chí Minh' WHERE CustomerId = 10 AND Address IN (N'72 Thành Thái, Quận 10, TP. Hồ Chí Minh', N'Quận 10, TP. HCM', N'Quận 10, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'462-464-466 An Dương Vương, Phường Chợ Quán, Thành phố Hồ Chí Minh' WHERE CustomerId = 11 AND Address IN (N'19 Lạc Long Quân, Quận 11, TP. Hồ Chí Minh', N'Quận 11, TP. HCM', N'Quận 11, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'780 Trần Hưng Đạo, Phường An Đông, Thành phố Hồ Chí Minh' WHERE CustomerId = 12 AND Address IN (N'56 Nguyễn Ảnh Thủ, Quận 12, TP. Hồ Chí Minh', N'Quận 12, TP. HCM', N'Quận 12, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'279 Hải Thượng Lãn Ông, Phường Chợ Lớn, Thành phố Hồ Chí Minh' WHERE CustomerId = 13 AND Address IN (N'84 Xô Viết Nghệ Tĩnh, Bình Thạnh, TP. Hồ Chí Minh', N'Quận 13, TP. HCM', N'Quận 13, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'154 Tháp Mười, Phường Bình Tây, Thành phố Hồ Chí Minh' WHERE CustomerId = 14 AND Address IN (N'33 Quang Trung, Gò Vấp, TP. Hồ Chí Minh', N'Quận 14, TP. HCM', N'Quận 14, TP. Hồ Chí Minh');
UPDATE dbo.Customers SET Address = N'107 Cao Văn Lầu, Phường Bình Tiên, Thành phố Hồ Chí Minh' WHERE CustomerId = 15 AND Address IN (N'107 Hoàng Văn Thụ, Tân Bình, TP. Hồ Chí Minh', N'Quận 15, TP. HCM', N'Quận 15, TP. Hồ Chí Minh');
""");
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh' WHERE CustomerId = 1 AND Address = N'45-47 Lê Duẩn, Phường Sài Gòn, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'45 Trần Não, Quận 2, TP. Hồ Chí Minh' WHERE CustomerId = 2 AND Address = N'30 Phùng Khắc Khoan, Phường Tân Định, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'78 Võ Văn Tần, Quận 3, TP. Hồ Chí Minh' WHERE CustomerId = 3 AND Address = N'92 Nguyễn Trãi, Phường Bến Thành, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'26 Hoàng Diệu, Quận 4, TP. Hồ Chí Minh' WHERE CustomerId = 4 AND Address = N'275 Nguyễn Trãi, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'113 Nguyễn Trãi, Quận 5, TP. Hồ Chí Minh' WHERE CustomerId = 5 AND Address = N'611/20 Điện Biên Phủ, Phường Bàn Cờ, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'64 Hậu Giang, Quận 6, TP. Hồ Chí Minh' WHERE CustomerId = 6 AND Address = N'99-99A Trần Quốc Thảo, Phường Xuân Hòa, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'25 Nguyễn Thị Thập, Quận 7, TP. Hồ Chí Minh' WHERE CustomerId = 7 AND Address = N'82 Bà Huyện Thanh Quan, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'91 Phạm Thế Hiển, Quận 8, TP. Hồ Chí Minh' WHERE CustomerId = 8 AND Address = N'18 Đoàn Như Hài, Phường Xóm Chiếu, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'38 Lê Văn Việt, Quận 9, TP. Hồ Chí Minh' WHERE CustomerId = 9 AND Address = N'85-87 Tân Vĩnh, Phường Khánh Hội, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'72 Thành Thái, Quận 10, TP. Hồ Chí Minh' WHERE CustomerId = 10 AND Address = N'405 Hoàng Diệu, Phường Vĩnh Hội, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'19 Lạc Long Quân, Quận 11, TP. Hồ Chí Minh' WHERE CustomerId = 11 AND Address = N'462-464-466 An Dương Vương, Phường Chợ Quán, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'56 Nguyễn Ảnh Thủ, Quận 12, TP. Hồ Chí Minh' WHERE CustomerId = 12 AND Address = N'780 Trần Hưng Đạo, Phường An Đông, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'84 Xô Viết Nghệ Tĩnh, Bình Thạnh, TP. Hồ Chí Minh' WHERE CustomerId = 13 AND Address = N'279 Hải Thượng Lãn Ông, Phường Chợ Lớn, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'33 Quang Trung, Gò Vấp, TP. Hồ Chí Minh' WHERE CustomerId = 14 AND Address = N'154 Tháp Mười, Phường Bình Tây, Thành phố Hồ Chí Minh';
UPDATE dbo.Customers SET Address = N'107 Hoàng Văn Thụ, Tân Bình, TP. Hồ Chí Minh' WHERE CustomerId = 15 AND Address = N'107 Cao Văn Lầu, Phường Bình Tiên, Thành phố Hồ Chí Minh';
""");
        }
    }
}