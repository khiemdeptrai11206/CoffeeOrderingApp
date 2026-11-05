using AppQuanLyQuanCaPhe.Models.Entities;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Data;

public class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any()) return;  

        var now = DateTime.Now;

        // ===== Users =====
        var users = new List<User>
        {
            new() { Name = "Quản lý", Email = "admin@coffee.com", Phone = "0900000001",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = Enum.UserRole.Manager, Status = Enum.UserStatus.Active, Points = 0, CreatedAt = now },
            new() { Name = "Nhân viên A", Email = "staff@coffee.com", Phone = "0900000002",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                    Role = Enum.UserRole.Staff, Status = Enum.UserStatus.Active, Points = 0, CreatedAt = now },
            new() { Name = "Khách hàng B", Email = "customer@coffee.com", Phone = "0900000003",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
                    Role = Enum.UserRole.Customer, Status = Enum.UserStatus.Active, Points = 50, CreatedAt = now },
        };
        db.Users.AddRange(users);

        // ===== Categories =====
        var coffee = new Category { Name = "Cà phê",   SortOrder = 1, IsActive = true, CreatedAt = now };
        var tea    = new Category { Name = "Trà",      SortOrder = 2, IsActive = true, CreatedAt = now };
        var smooth = new Category { Name = "Sinh tố",  SortOrder = 3, IsActive = true, CreatedAt = now };
        var cake   = new Category { Name = "Bánh",     SortOrder = 4, IsActive = true, CreatedAt = now };
        db.Categories.AddRange(coffee, tea, smooth, cake);

        // ===== Products =====
        var cfDen  = new Product { Category = coffee, Name = "Cà phê đen",     Price = 25000, Description = "Cà phê phin truyền thống", IsAvailable = true, Point = 2, CreatedAt = now };
        var cfSua  = new Product { Category = coffee, Name = "Cà phê sữa",     Price = 29000, Description = "Cà phê phin với sữa đặc",   IsAvailable = true, Point = 3, CreatedAt = now };
        var bacXiu = new Product { Category = coffee, Name = "Bạc xỉu",        Price = 32000, Description = "Nhiều sữa, ít cà phê",       IsAvailable = true, Point = 3, CreatedAt = now };
        var traDao = new Product { Category = tea,    Name = "Trà đào cam sả", Price = 45000, Description = "Trà đào, cam, sả tươi",      IsAvailable = true, Point = 4, CreatedAt = now };
        var traVai = new Product { Category = tea,    Name = "Trà vải",        Price = 42000, Description = "Trà vải thanh mát",          IsAvailable = true, Point = 4, CreatedAt = now };
        var stBo   = new Product { Category = smooth, Name = "Sinh tố bơ",     Price = 48000, Description = "Bơ sáp xay sữa",             IsAvailable = true, Point = 5, CreatedAt = now };
        var tiramisu = new Product { Category = cake, Name = "Bánh tiramisu",  Price = 55000, Description = "Bánh ngọt vị cà phê",        IsAvailable = true, Point = 5, CreatedAt = now };
        var products = new[] { cfDen, cfSua, bacXiu, traDao, traVai, stBo, tiramisu };
        db.Products.AddRange(products);

        // ===== Sizes (mỗi đồ uống có S/M/L, bánh thì không có size) =====
        foreach (var p in products.Where(p => p.Category != cake))
        {
            db.ProductSizes.AddRange(
                new ProductSize { Product = p, SizeName = "S", ExtraPrice = 0 },
                new ProductSize { Product = p, SizeName = "M", ExtraPrice = 5000 },
                new ProductSize { Product = p, SizeName = "L", ExtraPrice = 10000 });
        }

        // ===== Toppings =====
        var tranChau = new Topping { Name = "Trân châu đen", Price = 8000,  IsAvailable = true };
        var thachDua = new Topping { Name = "Thạch dừa",     Price = 7000,  IsAvailable = true };
        var kem      = new Topping { Name = "Kem cheese",    Price = 12000, IsAvailable = true };
        var pudding  = new Topping { Name = "Pudding",       Price = 10000, IsAvailable = true };
        db.Toppings.AddRange(tranChau, thachDua, kem, pudding);

        // ===== ProductTopping (topping nào đi với sản phẩm nào) =====
        foreach (var p in new[] { traDao, traVai })
            foreach (var t in new[] { tranChau, thachDua, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        foreach (var p in new[] { cfSua, bacXiu })
            foreach (var t in new[] { kem, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        // ===== Floors & Tables =====
        var f1 = new Floor { Name = "Tầng 1" };
        var f2 = new Floor { Name = "Tầng 2" };
        db.Floors.AddRange(f1, f2);

        for (int i = 1; i <= 6; i++)
        {
            db.Tables.Add(new DiningTable
            {
                Floor = f1, Name = $"T1-{i:00}", Status = Enum.TableStatus.Available,
                PositionX = 40 + ((i - 1) % 3) * 120, PositionY = 40 + ((i - 1) / 3) * 120,
                Capacity = i <= 4 ? 2 : 4,
                Type = i <= 4 ? "2 người" : "4 người"
            });
        }
        for (int i = 1; i <= 4; i++)
        {
            db.Tables.Add(new DiningTable
            {
                Floor = f2, Name = $"T2-{i:00}", Status = Enum.TableStatus.Available,
                PositionX = 40 + ((i - 1) % 2) * 120, PositionY = 40 + ((i - 1) / 2) * 120,
                Capacity = 4,
                Type = "4 người"
            });
        }

        // ===== Vouchers =====
        db.Vouchers.AddRange(
            new Voucher { Code = "WELCOME10", DiscountValue = 10000, MinOrderValue = 50000,  MaxDiscount = 10000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(3), IsActive = true, CreatedAt = now },
            new Voucher { Code = "SALE20K",   DiscountValue = 20000, MinOrderValue = 100000, MaxDiscount = 20000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(1), IsActive = true, CreatedAt = now });

        db.SaveChanges();
    }
}
