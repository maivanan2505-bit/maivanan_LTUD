using Microsoft.AspNetCore.Identity;
using MiniSupermarket.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Data;

public static class PracticeAccounts
{
    public static string TokenStamp(string passwordHash) =>
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(passwordHash)));
    private static readonly (string Username, string Name, string Role)[] Accounts =
    [
        ("admin01", "Nguyễn Quản Trị", "Admin"), ("admin02", "Trần Giám Đốc", "Admin"),
        ("cashier01", "Lê Thu Ngân", "Cashier"), ("cashier02", "Phạm Bán Hàng", "Cashier"),
        ("cashier03", "Hoàng Thu Ngân", "Cashier"), ("cashier04", "Vũ Thị Quầy", "Cashier"),
        ("cashier05", "Đỗ Bán Lẻ", "Cashier"), ("ware01", "Ngô Quản Kho", "Warehouse"),
        ("ware02", "Bùi Kiểm Kê", "Warehouse"), ("ware03", "Dương Thủ Kho", "Warehouse"),
        ("ware04", "Lý Nhập Hàng", "Warehouse"), ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
        ("cashier06", "Hồ Ca Chiều", "Cashier"), ("ware05", "Trương Vận Chuyển", "Warehouse"),
        ("supervisor", "Mai Giám Sát", "Admin")
    ];

    public static async Task InitializeAsync(SupermarketDbContext db)
    {
        var hasher = new PasswordHasher<User>();
        for (var i = 0; i < Accounts.Length; i++)
        {
            var code = $"NV{i + 1:D3}";
            var user = await db.Users.SingleOrDefaultAsync(u => u.EmployeeCode == code);
            if (user is null || user.Username is not null) continue;
            var account = Accounts[i];
            if (await db.Users.AnyAsync(u => u.Username == account.Username)) continue;
            user.Username = account.Username;
            user.FullName = account.Name;
            user.Role = account.Role;
            user.Position = account.Role == "Admin" ? "Quản trị viên" : account.Role == "Cashier" ? "Thu ngân" : "Thủ kho";
            user.IsActive = true;
            user.PasswordHash = hasher.HashPassword(user, "123456");
        }
        await db.SaveChangesAsync();
    }
}
