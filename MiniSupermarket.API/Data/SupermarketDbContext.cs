using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
        modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.EmployeeCode).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique().HasFilter("[Username] IS NOT NULL");
        modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Order>().HasOne(o => o.Customer).WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Product).WithMany(p => p.OrderDetails)
            .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Order).WithMany(o => o.OrderDetails)
            .HasForeignKey(d => d.OrderId).OnDelete(DeleteBehavior.Cascade);

        string[] categories = ["Bánh kẹo & Đồ ăn vặt", "Nước giải khát & Trà", "Sữa & Sản phẩm từ sữa",
            "Mì gói & Thực phẩm ăn liền", "Gia vị & Dầu ăn", "Gạo & Ngũ cốc", "Snack đóng gói", "Trái cây sấy",
            "Thực phẩm đóng hộp", "Cà phê & Ca cao", "Thực phẩm chế biến sẵn", "Chăm sóc cá nhân", "Vệ sinh nhà cửa",
            "Đồ dùng gia đình", "Văn phòng phẩm"];
        modelBuilder.Entity<Category>().HasData(categories.Select((name, i) => new Category
        {
            CategoryId = i + 1, CategoryName = name, Description = "Nhóm hàng Happy Mart"
        }));

        string[] products = ["Bánh quy bơ hộp 150g", "Trà xanh chai 455ml", "Sữa tươi tiệt trùng 1L", "Mì ăn liền vị bò gói 75g", "Dầu ăn chai 1L",
            "Gạo thơm túi 1kg", "Khoai tây chiên gói 52g", "Táo sấy túi 100g", "Thịt hộp 200g", "Cà phê hòa tan hộp 20 gói",
            "Xúc xích tiệt trùng gói 200g", "Dầu gội chai 650ml", "Nước rửa chén chai 750ml", "Hộp đựng thực phẩm 1L", "Bút bi xanh cây"];
        modelBuilder.Entity<Product>().HasData(products.Select((name, i) => new Product
        {
            ProductId = i + 1, Barcode = $"HM{ i + 1:D5}", ProductName = name,
            CategoryId = i + 1, Price = new decimal[] { 22000, 12000, 35000, 4500, 48000, 28000, 15000, 32000, 38000, 55000, 28000, 79000, 32000, 25000, 4000 }[i], StockQuantity = 50 + i * 5
        }));

        string[] customers = ["Nguyễn Văn A", "Trần Thị B", "Lê Văn C", "Phạm Hồng Nhung", "Võ Thành Nam",
            "Đặng Thu Hà", "Bùi Minh Khang", "Phan Ngọc Lan", "Hoàng Đức Minh", "Ngô Hải Yến",
            "Đỗ Quang Huy", "Vũ Thảo Nguyên", "Dương Gia Bảo", "Lý Thanh Trúc", "Trịnh Anh Tuấn"];
        string[] phones = ["0901122334", "0918877665", "0983344556", "0988456789", "0909567890"];
        modelBuilder.Entity<Customer>().HasData(customers.Select((name, i) => new Customer
        {
            CustomerId = i + 1, CustomerName = name,
            PhoneNumber = i < phones.Length ? phones[i] : $"090{1000000 + i:D7}",
            Address = SampleCustomerAddresses.Values[i], RewardPoints = i switch { 0 => 150, 1 => 50, 2 => 10, _ => i * 20 },
            MembershipRank = i switch { 0 => "Vàng", 1 => "Bạc", 2 => "Chuẩn", _ => i % 3 == 0 ? "Vàng" : "Bạc" }
        }));

        string[] employees = ["Mai Văn An", "Nguyễn Minh Anh", "Trần Quốc Bảo", "Lê Thu Trang", "Phạm Đức Long",
            "Võ Ngọc Hà", "Đặng Minh Tâm", "Bùi Thanh Mai", "Phan Gia Huy", "Hoàng Thùy Linh",
            "Ngô Tuấn Kiệt", "Đỗ Hồng Phúc", "Vũ Ngọc Hân", "Dương Quốc Việt", "Lý Bảo Châu"];
        modelBuilder.Entity<User>().HasData(employees.Select((name, i) => new User
        {
            UserId = i + 1, EmployeeCode = $"NV{i + 1:D3}", FullName = name,
            Position = i == 0 ? "Quản lý" : i % 3 == 0 ? "Thủ kho" : "Thu ngân"
        }));

        var orders = Enumerable.Range(0, 15).Select(i => new Order
        {
            OrderId = i + 1, UserId = i + 1, CustomerId = i < 10 ? i + 1 : null,
            OrderDate = new DateTime(2026, 1, 1).AddDays(i),
            TotalAmount = (12000 + i * 3500) * (i % 3 + 1)
        }).ToArray();
        modelBuilder.Entity<Order>().HasData(orders);
        modelBuilder.Entity<OrderDetail>().HasData(Enumerable.Range(0, 15).Select(i => new OrderDetail
        {
            OrderDetailId = i + 1, OrderId = i + 1, ProductId = i + 1,
            Quantity = i % 3 + 1, UnitPrice = 12000 + i * 3500
        }));
    }
}
