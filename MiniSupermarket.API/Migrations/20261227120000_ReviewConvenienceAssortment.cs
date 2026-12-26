using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261227120000_ReviewConvenienceAssortment")]
public class ReviewConvenienceAssortment : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
UPDATE dbo.Products SET ProductName = N'Bánh quy bơ hộp 150g', Price = CASE WHEN Price = 12000 THEN 22000 ELSE Price END WHERE ProductId = 1 AND Barcode = N'HM00001' AND ProductName = N'Bánh quy bơ';
UPDATE dbo.Products SET ProductName = N'Trà xanh chai 455ml', Price = CASE WHEN Price = 15500 THEN 12000 ELSE Price END WHERE ProductId = 2 AND Barcode = N'HM00002' AND ProductName = N'Trà xanh chai';
UPDATE dbo.Products SET ProductName = N'Sữa tươi tiệt trùng 1L', Price = CASE WHEN Price = 19000 THEN 35000 ELSE Price END WHERE ProductId = 3 AND Barcode = N'HM00003' AND ProductName = N'Sữa tươi 1L';
UPDATE dbo.Products SET ProductName = N'Mì ăn liền vị bò gói 75g', Price = CASE WHEN Price = 22500 THEN 4500 ELSE Price END WHERE ProductId = 4 AND Barcode = N'HM00004' AND ProductName = N'Mì vị bò';
UPDATE dbo.Products SET ProductName = N'Dầu ăn chai 1L', Price = CASE WHEN Price = 26000 THEN 48000 ELSE Price END WHERE ProductId = 5 AND Barcode = N'HM00005' AND ProductName = N'Dầu ăn 1L';
UPDATE dbo.Products SET ProductName = N'Gạo thơm túi 1kg', Price = CASE WHEN Price = 29500 THEN 28000 ELSE Price END WHERE ProductId = 6 AND Barcode = N'HM00006' AND ProductName = N'Gạo thơm 5kg';
UPDATE dbo.Products SET ProductName = N'Khoai tây chiên gói 52g', Price = CASE WHEN Price = 33000 THEN 15000 ELSE Price END WHERE ProductId = 7 AND Barcode = N'HM00007' AND ProductName = N'Khoai tây chiên 52g';
UPDATE dbo.Products SET ProductName = N'Táo sấy túi 100g', Price = CASE WHEN Price = 36500 THEN 32000 ELSE Price END WHERE ProductId = 8 AND Barcode = N'HM00008' AND ProductName = N'Táo sấy 100g';
UPDATE dbo.Products SET ProductName = N'Thịt hộp 200g', Price = CASE WHEN Price = 40000 THEN 38000 ELSE Price END WHERE ProductId = 9 AND Barcode = N'HM00009' AND ProductName = N'Thịt hộp 200g';
UPDATE dbo.Products SET ProductName = N'Cà phê hòa tan hộp 20 gói', Price = CASE WHEN Price = 43500 THEN 55000 ELSE Price END WHERE ProductId = 10 AND Barcode = N'HM00010' AND ProductName = N'Cà phê hòa tan 20 gói';
UPDATE dbo.Products SET ProductName = N'Xúc xích tiệt trùng gói 200g', Price = CASE WHEN Price = 47000 THEN 28000 ELSE Price END WHERE ProductId = 11 AND Barcode = N'HM00011' AND ProductName = N'Xúc xích tiệt trùng 200g';
UPDATE dbo.Products SET ProductName = N'Dầu gội chai 650ml', Price = CASE WHEN Price = 50500 THEN 79000 ELSE Price END WHERE ProductId = 12 AND Barcode = N'HM00012' AND ProductName = N'Dầu gội 650ml';
UPDATE dbo.Products SET ProductName = N'Nước rửa chén chai 750ml', Price = CASE WHEN Price = 54000 THEN 32000 ELSE Price END WHERE ProductId = 13 AND Barcode = N'HM00013' AND ProductName = N'Nước rửa chén 750ml';
UPDATE dbo.Products SET ProductName = N'Hộp đựng thực phẩm 1L', Price = CASE WHEN Price = 57500 THEN 25000 ELSE Price END WHERE ProductId = 14 AND Barcode = N'HM00014' AND ProductName = N'Hộp đựng thực phẩm';
UPDATE dbo.Products SET ProductName = N'Bút bi xanh cây', Price = CASE WHEN Price = 61000 THEN 4000 ELSE Price END WHERE ProductId = 15 AND Barcode = N'HM00015' AND ProductName = N'Bút bi xanh';
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve subsequent product edits.
    }
}
