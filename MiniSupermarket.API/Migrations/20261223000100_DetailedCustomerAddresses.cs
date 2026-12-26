using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261223000100_DetailedCustomerAddresses")]
public sealed class DetailedCustomerAddresses : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh' WHERE CustomerId = 1 AND Address = N'Quận 1, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'45 Trần Não, Quận 2, TP. Hồ Chí Minh' WHERE CustomerId = 2 AND Address = N'Quận 2, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'78 Võ Văn Tần, Quận 3, TP. Hồ Chí Minh' WHERE CustomerId = 3 AND Address = N'Quận 3, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'26 Hoàng Diệu, Quận 4, TP. Hồ Chí Minh' WHERE CustomerId = 4 AND Address = N'Quận 4, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'113 Nguyễn Trãi, Quận 5, TP. Hồ Chí Minh' WHERE CustomerId = 5 AND Address = N'Quận 5, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'64 Hậu Giang, Quận 6, TP. Hồ Chí Minh' WHERE CustomerId = 6 AND Address = N'Quận 6, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'25 Nguyễn Thị Thập, Quận 7, TP. Hồ Chí Minh' WHERE CustomerId = 7 AND Address = N'Quận 7, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'91 Phạm Thế Hiển, Quận 8, TP. Hồ Chí Minh' WHERE CustomerId = 8 AND Address = N'Quận 8, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'38 Lê Văn Việt, Quận 9, TP. Hồ Chí Minh' WHERE CustomerId = 9 AND Address = N'Quận 9, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'72 Thành Thái, Quận 10, TP. Hồ Chí Minh' WHERE CustomerId = 10 AND Address = N'Quận 10, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'19 Lạc Long Quân, Quận 11, TP. Hồ Chí Minh' WHERE CustomerId = 11 AND Address = N'Quận 11, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'56 Nguyễn Ảnh Thủ, Quận 12, TP. Hồ Chí Minh' WHERE CustomerId = 12 AND Address = N'Quận 12, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'84 Xô Viết Nghệ Tĩnh, Bình Thạnh, TP. Hồ Chí Minh' WHERE CustomerId = 13 AND Address = N'Quận 13, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'33 Quang Trung, Gò Vấp, TP. Hồ Chí Minh' WHERE CustomerId = 14 AND Address = N'Quận 14, TP. HCM';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'107 Hoàng Văn Thụ, Tân Bình, TP. Hồ Chí Minh' WHERE CustomerId = 15 AND Address = N'Quận 15, TP. HCM';");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 1, TP. HCM' WHERE CustomerId = 1 AND Address = N'12 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 2, TP. HCM' WHERE CustomerId = 2 AND Address = N'45 Trần Não, Quận 2, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 3, TP. HCM' WHERE CustomerId = 3 AND Address = N'78 Võ Văn Tần, Quận 3, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 4, TP. HCM' WHERE CustomerId = 4 AND Address = N'26 Hoàng Diệu, Quận 4, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 5, TP. HCM' WHERE CustomerId = 5 AND Address = N'113 Nguyễn Trãi, Quận 5, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 6, TP. HCM' WHERE CustomerId = 6 AND Address = N'64 Hậu Giang, Quận 6, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 7, TP. HCM' WHERE CustomerId = 7 AND Address = N'25 Nguyễn Thị Thập, Quận 7, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 8, TP. HCM' WHERE CustomerId = 8 AND Address = N'91 Phạm Thế Hiển, Quận 8, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 9, TP. HCM' WHERE CustomerId = 9 AND Address = N'38 Lê Văn Việt, Quận 9, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 10, TP. HCM' WHERE CustomerId = 10 AND Address = N'72 Thành Thái, Quận 10, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 11, TP. HCM' WHERE CustomerId = 11 AND Address = N'19 Lạc Long Quân, Quận 11, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 12, TP. HCM' WHERE CustomerId = 12 AND Address = N'56 Nguyễn Ảnh Thủ, Quận 12, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 13, TP. HCM' WHERE CustomerId = 13 AND Address = N'84 Xô Viết Nghệ Tĩnh, Bình Thạnh, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 14, TP. HCM' WHERE CustomerId = 14 AND Address = N'33 Quang Trung, Gò Vấp, TP. Hồ Chí Minh';");
        migrationBuilder.Sql("UPDATE dbo.Customers SET Address = N'Quận 15, TP. HCM' WHERE CustomerId = 15 AND Address = N'107 Hoàng Văn Thụ, Tân Bình, TP. Hồ Chí Minh';");
    }
}
