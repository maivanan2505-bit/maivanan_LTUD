using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261227110000_ConvenienceStoreProducts")]
public class ConvenienceStoreProducts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
UPDATE dbo.Categories SET CategoryName = N'Snack đóng gói' WHERE CategoryId = 7 AND CategoryName = N'Rau củ';
UPDATE dbo.Categories SET CategoryName = N'Trái cây sấy' WHERE CategoryId = 8 AND CategoryName = N'Trái cây';
UPDATE dbo.Categories SET CategoryName = N'Thực phẩm đóng hộp' WHERE CategoryId = 9 AND CategoryName = N'Thịt tươi';
UPDATE dbo.Categories SET CategoryName = N'Cà phê & Ca cao' WHERE CategoryId = 10 AND CategoryName = N'Hải sản';
UPDATE dbo.Categories SET CategoryName = N'Thực phẩm chế biến sẵn' WHERE CategoryId = 11 AND CategoryName = N'Đồ đông lạnh';
UPDATE dbo.Products SET ProductName = N'Khoai tây chiên 52g' WHERE ProductId = 7 AND Barcode = N'HM00007' AND ProductName = N'Cà rốt 1kg';
UPDATE dbo.Products SET ProductName = N'Táo sấy 100g' WHERE ProductId = 8 AND Barcode = N'HM00008' AND ProductName = N'Táo đỏ 1kg';
UPDATE dbo.Products SET ProductName = N'Thịt hộp 200g' WHERE ProductId = 9 AND Barcode = N'HM00009' AND ProductName = N'Thịt heo 1kg';
UPDATE dbo.Products SET ProductName = N'Cà phê hòa tan 20 gói' WHERE ProductId = 10 AND Barcode = N'HM00010' AND ProductName = N'Tôm sú 500g';
UPDATE dbo.Products SET ProductName = N'Xúc xích tiệt trùng 200g' WHERE ProductId = 11 AND Barcode = N'HM00011' AND ProductName = N'Há cảo 500g';
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve subsequent product edits.
    }
}
