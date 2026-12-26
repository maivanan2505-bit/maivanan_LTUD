using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    public partial class RoleAccounts : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(name: "IsActive", table: "Users", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<string>(name: "PasswordHash", table: "Users", type: "nvarchar(500)", maxLength: 500, nullable: true);
            migrationBuilder.AddColumn<string>(name: "Role", table: "Users", type: "nvarchar(20)", maxLength: 20, nullable: true);
            migrationBuilder.AddColumn<string>(name: "Username", table: "Users", type: "nvarchar(50)", maxLength: 50, nullable: true);
            migrationBuilder.CreateIndex(name: "IX_Users_Username", table: "Users", column: "Username",
                unique: true, filter: "[Username] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Users_Username", table: "Users");
            migrationBuilder.DropColumn(name: "IsActive", table: "Users");
            migrationBuilder.DropColumn(name: "PasswordHash", table: "Users");
            migrationBuilder.DropColumn(name: "Role", table: "Users");
            migrationBuilder.DropColumn(name: "Username", table: "Users");
        }
    }
}
