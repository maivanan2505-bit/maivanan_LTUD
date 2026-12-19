using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bánh kẹo & Đồ ăn vặt", "Nhóm hàng Happy Mart" },
                    { 2, "Nước giải khát & Trà", "Nhóm hàng Happy Mart" },
                    { 3, "Sữa & Sản phẩm từ sữa", "Nhóm hàng Happy Mart" },
                    { 4, "Mì gói & Thực phẩm ăn liền", "Nhóm hàng Happy Mart" },
                    { 5, "Gia vị & Dầu ăn", "Nhóm hàng Happy Mart" },
                    { 6, "Gạo & Ngũ cốc", "Nhóm hàng Happy Mart" },
                    { 7, "Rau củ", "Nhóm hàng Happy Mart" },
                    { 8, "Trái cây", "Nhóm hàng Happy Mart" },
                    { 9, "Thịt tươi", "Nhóm hàng Happy Mart" },
                    { 10, "Hải sản", "Nhóm hàng Happy Mart" },
                    { 11, "Đồ đông lạnh", "Nhóm hàng Happy Mart" },
                    { 12, "Chăm sóc cá nhân", "Nhóm hàng Happy Mart" },
                    { 13, "Vệ sinh nhà cửa", "Nhóm hàng Happy Mart" },
                    { 14, "Đồ dùng gia đình", "Nhóm hàng Happy Mart" },
                    { 15, "Văn phòng phẩm", "Nhóm hàng Happy Mart" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 2, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận 3, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "Quận 4, TP. HCM", "Phạm Hồng Nhung", "Vàng", "0988456789", 60 },
                    { 5, "Quận 5, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "Quận 6, TP. HCM", "Đặng Thu Hà", "Bạc", "0901000005", 100 },
                    { 7, "Quận 7, TP. HCM", "Bùi Minh Khang", "Vàng", "0901000006", 120 },
                    { 8, "Quận 8, TP. HCM", "Phan Ngọc Lan", "Bạc", "0901000007", 140 },
                    { 9, "Quận 9, TP. HCM", "Hoàng Đức Minh", "Bạc", "0901000008", 160 },
                    { 10, "Quận 10, TP. HCM", "Ngô Hải Yến", "Vàng", "0901000009", 180 },
                    { 11, "Quận 11, TP. HCM", "Đỗ Quang Huy", "Bạc", "0901000010", 200 },
                    { 12, "Quận 12, TP. HCM", "Vũ Thảo Nguyên", "Bạc", "0901000011", 220 },
                    { 13, "Quận 13, TP. HCM", "Dương Gia Bảo", "Vàng", "0901000012", 240 },
                    { 14, "Quận 14, TP. HCM", "Lý Thanh Trúc", "Bạc", "0901000013", 260 },
                    { 15, "Quận 15, TP. HCM", "Trịnh Anh Tuấn", "Bạc", "0901000014", 280 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "EmployeeCode", "FullName", "Position" },
                values: new object[,]
                {
                    { 1, "NV001", "Mai Văn An", "Quản lý" },
                    { 2, "NV002", "Nguyễn Minh Anh", "Thu ngân" },
                    { 3, "NV003", "Trần Quốc Bảo", "Thu ngân" },
                    { 4, "NV004", "Lê Thu Trang", "Thủ kho" },
                    { 5, "NV005", "Phạm Đức Long", "Thu ngân" },
                    { 6, "NV006", "Võ Ngọc Hà", "Thu ngân" },
                    { 7, "NV007", "Đặng Minh Tâm", "Thủ kho" },
                    { 8, "NV008", "Bùi Thanh Mai", "Thu ngân" },
                    { 9, "NV009", "Phan Gia Huy", "Thu ngân" },
                    { 10, "NV010", "Hoàng Thùy Linh", "Thủ kho" },
                    { 11, "NV011", "Ngô Tuấn Kiệt", "Thu ngân" },
                    { 12, "NV012", "Đỗ Hồng Phúc", "Thu ngân" },
                    { 13, "NV013", "Vũ Ngọc Hân", "Thủ kho" },
                    { 14, "NV014", "Dương Quốc Việt", "Thu ngân" },
                    { 15, "NV015", "Lý Bảo Châu", "Thu ngân" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 12000m, 1 },
                    { 2, 2, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 31000m, 2 },
                    { 3, 3, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 57000m, 3 },
                    { 4, 4, new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 22500m, 4 },
                    { 5, 5, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 52000m, 5 },
                    { 6, 6, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 88500m, 6 },
                    { 7, 7, new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 33000m, 7 },
                    { 8, 8, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 73000m, 8 },
                    { 9, 9, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 120000m, 9 },
                    { 10, 10, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 43500m, 10 },
                    { 11, null, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 94000m, 11 },
                    { 12, null, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 151500m, 12 },
                    { 13, null, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 54000m, 13 },
                    { 14, null, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 115000m, 14 },
                    { 15, null, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 183000m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "HM00001", 1, 12000m, "Bánh quy bơ", 50 },
                    { 2, "HM00002", 2, 15500m, "Trà xanh chai", 55 },
                    { 3, "HM00003", 3, 19000m, "Sữa tươi 1L", 60 },
                    { 4, "HM00004", 4, 22500m, "Mì vị bò", 65 },
                    { 5, "HM00005", 5, 26000m, "Dầu ăn 1L", 70 },
                    { 6, "HM00006", 6, 29500m, "Gạo thơm 5kg", 75 },
                    { 7, "HM00007", 7, 33000m, "Cà rốt 1kg", 80 },
                    { 8, "HM00008", 8, 36500m, "Táo đỏ 1kg", 85 },
                    { 9, "HM00009", 9, 40000m, "Thịt heo 1kg", 90 },
                    { 10, "HM00010", 10, 43500m, "Tôm sú 500g", 95 },
                    { 11, "HM00011", 11, 47000m, "Há cảo 500g", 100 },
                    { 12, "HM00012", 12, 50500m, "Dầu gội 650ml", 105 },
                    { 13, "HM00013", 13, 54000m, "Nước rửa chén 750ml", 110 },
                    { 14, "HM00014", 14, 57500m, "Hộp đựng thực phẩm", 115 },
                    { 15, "HM00015", 15, 61000m, "Bút bi xanh", 120 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 12000m },
                    { 2, 2, 2, 2, 15500m },
                    { 3, 3, 3, 3, 19000m },
                    { 4, 4, 4, 1, 22500m },
                    { 5, 5, 5, 2, 26000m },
                    { 6, 6, 6, 3, 29500m },
                    { 7, 7, 7, 1, 33000m },
                    { 8, 8, 8, 2, 36500m },
                    { 9, 9, 9, 3, 40000m },
                    { 10, 10, 10, 1, 43500m },
                    { 11, 11, 11, 2, 47000m },
                    { 12, 12, 12, 3, 50500m },
                    { 13, 13, 13, 1, 54000m },
                    { 14, 14, 14, 2, 57500m },
                    { 15, 15, 15, 3, 61000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmployeeCode",
                table: "Users",
                column: "EmployeeCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
