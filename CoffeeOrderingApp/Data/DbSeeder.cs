using AppQuanLyQuanCaPhe.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        using var transaction = db.Database.BeginTransaction();
        int version = db.Database.SqlQueryRaw<int>("SELECT user_version AS Value FROM pragma_user_version").Single();
        if (version == 0)
            UpgradeLegacyDatabase(db);

        if (version < 3)
            SeedFloorLayout(db);

        var now = DateTime.Now;
        if (!db.Users.Any())
            SeedDemoAccounts(db, now);

        if (!db.Categories.Any() && !db.Products.Any() && !db.Toppings.Any())
            SeedMenu(db, now);

        db.SaveChanges();
        if (version < 4)
        {
            if (!db.Orders.Any())
            {
                SeedDemoOrders(db, now);
                db.SaveChanges();
            }

            db.Database.ExecuteSqlRaw("PRAGMA user_version = 4");
        }

        transaction.Commit();
    }

    private static void SeedDemoAccounts(AppDbContext db, DateTime now)
    {
        var users = new List<User>
        {
            new() { Name = "Quản lý", Phone = "0900000001",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = Enum.UserRole.Admin, Status = Enum.UserStatus.Active, Points = 0, CreatedAt = now },
            new() { Name = "Khách hàng", Phone = "0900000002",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
                    Role = Enum.UserRole.Customer, Status = Enum.UserStatus.Active, Points = 50, CreatedAt = now },
        };
        db.Users.AddRange(users);
    }

    private static void SeedMenu(AppDbContext db, DateTime now)
    {
        // Danh mục món sắp xếp theo thứ tự SortOrder chuẩn
        var coffee = new Category { Name = "Cà phê",   SortOrder = 1, IsActive = true, CreatedAt = now };
        var tea    = new Category { Name = "Trà",      SortOrder = 2, IsActive = true, CreatedAt = now };
        var smooth = new Category { Name = "Sinh tố",  SortOrder = 3, IsActive = true, CreatedAt = now };
        var cake   = new Category { Name = "Bánh",     SortOrder = 4, IsActive = true, CreatedAt = now };
        db.Categories.AddRange(coffee, tea, smooth, cake);

        // Sản phẩm theo từng danh mục
        var cfDen    = new Product { Category = coffee, Name = "Cà phê đen",     Price = 25000, Unit = "Ly",   PurchasePrice = 8000,  Image = "cafe-den.png",       Description = "Cà phê phin truyền thống", IsAvailable = true, Point = 2, CreatedAt = now };
        var cfSua    = new Product { Category = coffee, Name = "Cà phê sữa",     Price = 29000, Unit = "Ly",   PurchasePrice = 10000, Image = "cafe-sua.png",       Description = "Cà phê phin với sữa đặc",   IsAvailable = true, Point = 3, CreatedAt = now };
        var bacXiu   = new Product { Category = coffee, Name = "Bạc xỉu",        Price = 32000, Unit = "Ly",   PurchasePrice = 12000, Image = "bac-xiu.png",        Description = "Nhiều sữa, ít cà phê",       IsAvailable = true, Point = 3, CreatedAt = now };
        var traDao   = new Product { Category = tea,    Name = "Trà đào cam sả", Price = 45000, Unit = "Ly",   PurchasePrice = 16000, Image = "tra-dao-cam-sa.png", Description = "Trà đào, cam, sả tươi",      IsAvailable = true, Point = 4, CreatedAt = now };
        var traVai   = new Product { Category = tea,    Name = "Trà vải",        Price = 42000, Unit = "Ly",   PurchasePrice = 15000, Image = "tra-vai.png",        Description = "Trà vải thanh mát",          IsAvailable = true, Point = 4, CreatedAt = now };
        var stBo     = new Product { Category = smooth, Name = "Sinh tố bơ",     Price = 48000, Unit = "Ly",   PurchasePrice = 20000, Image = "sinh-to-bo.png",     Description = "Bơ sáp xay sữa",             IsAvailable = true, Point = 5, CreatedAt = now };
        var tiramisu = new Product { Category = cake,   Name = "Bánh tiramisu",  Price = 55000, Unit = "Phần", PurchasePrice = 25000, Image = "tiramisu.png",       Description = "Bánh ngọt vị cà phê",        IsAvailable = true, Point = 5, CreatedAt = now };
        var products = new[] { cfDen, cfSua, bacXiu, traDao, traVai, stBo, tiramisu };
        db.Products.AddRange(products);

        // Định cỡ (Size S / M / L) cho từng đồ uống
        foreach (var p in products.Where(p => p.Category != cake))
        {
            db.ProductSizes.AddRange(
                new ProductSize { Product = p, SizeName = "S", ExtraPrice = 0 },
                new ProductSize { Product = p, SizeName = "M", ExtraPrice = 5000 },
                new ProductSize { Product = p, SizeName = "L", ExtraPrice = 10000 });
        }

        // Toppings đi kèm
        var tranChau = new Topping { Name = "Trân châu đen", Price = 8000,  Unit = "Phần", PurchasePrice = 3000, IsAvailable = true };
        var thachDua = new Topping { Name = "Thạch dừa",     Price = 7000,  Unit = "Phần", PurchasePrice = 2500, IsAvailable = true };
        var kem      = new Topping { Name = "Kem cheese",    Price = 12000, Unit = "Phần", PurchasePrice = 5000, IsAvailable = true };
        var pudding  = new Topping { Name = "Pudding",       Price = 10000, Unit = "Phần", PurchasePrice = 4000, IsAvailable = true };
        db.Toppings.AddRange(tranChau, thachDua, kem, pudding);

        // Liên kết Product - Topping
        foreach (var p in new[] { traDao, traVai })
            foreach (var t in new[] { tranChau, thachDua, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        foreach (var p in new[] { cfSua, bacXiu })
            foreach (var t in new[] { kem, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        var vouchers = new[]
        {
            new Voucher { Code = "WELCOME10", DiscountValue = 10000, MinOrderValue = 50000,  MaxDiscount = 10000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(3), IsActive = true, CreatedAt = now },
            new Voucher { Code = "SALE20K",   DiscountValue = 20000, MinOrderValue = 100000, MaxDiscount = 20000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(1), IsActive = true, CreatedAt = now }
        };
        var existingCodes = db.Vouchers.Select(v => v.Code).ToHashSet();
        db.Vouchers.AddRange(vouchers.Where(v => !existingCodes.Contains(v.Code)));
    }

    private static void SeedDemoOrders(AppDbContext db, DateTime now)
    {
        var staff = db.Users.SingleOrDefault(u => u.Phone == "0900000001" && u.Role == Enum.UserRole.Admin);
        var customer = db.Users.SingleOrDefault(u => u.Phone == "0900000002" && u.Role == Enum.UserRole.Customer);
        var products = db.Products.Where(p => p.IsAvailable && !p.IsDeleted && p.Category.IsActive)
            .OrderBy(p => p.Id).ToList();
        var tables = db.Tables.Where(t => t.Capacity >= 2 && t.Status == Enum.TableStatus.Available
                && t.Shape != "pha chế")
            .OrderBy(t => t.Id).ToList();

        if (staff == null || customer == null || products.Count < 2 || tables.Count == 0)
            return;

        // Số đơn đã thanh toán theo từng ngày, tính từ sáu ngày trước đến hôm nay.
        int[] orderCounts = [3, 3, 4, 2, 5, 3, 4];
        Enum.PaymentMethod[] paymentMethods =
            [Enum.PaymentMethod.Cash, Enum.PaymentMethod.BankTransfer, Enum.PaymentMethod.Card];
        int orderIndex = 0;
        for (int dayIndex = 0; dayIndex < orderCounts.Length; dayIndex++)
        {
            var date = now.Date.AddDays(dayIndex - (orderCounts.Length - 1));
            int count = orderCounts[dayIndex];
            for (int slot = 0; slot < count; slot++)
            {
                var createdAt = date == now.Date
                    ? date.AddTicks((now - date).Ticks * (slot + 1) / (count + 1))
                    : date.AddHours(9).AddMinutes(slot * 95);
                var order = CreateDemoOrder(staff, orderIndex % 3 == 0 ? null : customer,
                    orderIndex % 4 == 0 ? null : tables[orderIndex % tables.Count], createdAt,
                    products[orderIndex % products.Count], products[(orderIndex + 1) % products.Count],
                    1 + (orderIndex + dayIndex) % 3);
                order.Status = Enum.OrderStatus.Paid;
                order.PaymentMethod = paymentMethods[orderIndex % paymentMethods.Length];
                order.UpdatedAt = createdAt.AddMinutes(15) <= now ? createdAt.AddMinutes(15) : now;
                db.Orders.Add(order);
                orderIndex++;
            }
        }

        foreach (var date in new[] { now.Date.AddDays(-1).AddHours(14), now })
        {
            var cancelled = CreateDemoOrder(staff, customer, null, date, products[0], products[1], 1);
            cancelled.Status = Enum.OrderStatus.Cancelled;
            cancelled.UpdatedAt = date;
            db.Orders.Add(cancelled);
        }

        var occupied = tables[0];
        var unpaid = CreateDemoOrder(staff, customer, occupied, now, products[0], products[1], 1);
        occupied.Status = Enum.TableStatus.Occupied;
        db.Orders.Add(unpaid);
    }

    private static Order CreateDemoOrder(User staff, User? customer, DiningTable? table, DateTime createdAt,
        Product first, Product second, int quantity)
    {
        var order = new Order
        {
            Staff = staff,
            Customer = customer,
            GuestCount = table == null ? 1 : Math.Min(table.Capacity, quantity + 1),
            OrderType = table == null ? Enum.OrderType.TakeAway : Enum.OrderType.DineIn,
            Status = Enum.OrderStatus.Unpaid,
            CreatedAt = createdAt,
            Note = "Đơn mẫu demo",
            OrderDetails =
            {
                new OrderDetail { Product = first, Quantity = quantity, UnitPrice = first.Price },
                new OrderDetail { Product = second, Quantity = 1, UnitPrice = second.Price }
            }
        };

        if (table != null)
            order.OrderTables.Add(new OrderTable { Table = table });

        order.Subtotal = order.OrderDetails.Sum(detail => detail.Quantity * detail.UnitPrice);
        order.TotalPrice = order.Subtotal;
        return order;
    }

    private static void SeedFloorLayout(AppDbContext db)
    {
        // Tọa độ tâm (pixel) theo khung mặt bằng khoảng 1810 × 824 khi mở toàn màn hình. Chừa khoảng trước quầy, lối giữa hai dãy và lối vào bên phải.
        ApplyFloorLayout(db, "Tầng 1",
        [
            ("Quầy pha chế", "pha chế", 0, 800, 60),
            ("T1-01", "tròn",  2, 190, 285),
            ("T1-02", "vuông", 4, 460, 285),
            ("T1-03", "tròn",  2, 735, 285),
            ("T1-04", "vuông", 4, 1035, 285),
            ("T1-05", "hcn",   6, 1380, 285),
            ("T1-06", "tròn",  2, 190, 565),
            ("T1-07", "vuông", 4, 460, 565),
            ("T1-08", "hcn",   6, 755, 565),
            ("T1-09", "hcn",   6, 1080, 565),
            ("T1-10", "tròn",  2, 1380, 565)
        ]);

        ApplyFloorLayout(db, "Tầng 2",
        [
            ("T2-01", "tròn",  2, 245, 285),
            ("T2-02", "tròn",  2, 245, 565),
            ("T2-03", "vuông", 4, 690, 285),
            ("T2-04", "vuông", 4, 690, 565),
            ("T2-05", "hcn",   6, 1250, 425)
        ]);

        ApplyFloorLayout(db, "Tầng 3",
        [
            ("T3-01", "tròn",  2, 235, 285),
            ("T3-02", "vuông", 4, 235, 565),
            ("T3-03", "vuông", 4, 715, 285),
            ("T3-04", "hcn",   6, 715, 565),
            ("T3-05", "tròn",  2, 1250, 285),
            ("T3-06", "hcn",   6, 1250, 565)
        ], previousName: "Sân thượng");
    }

    private static void ApplyFloorLayout(AppDbContext db, string name,
        (string Name, string Shape, int Capacity, int X, int Y)[] definitions, string? previousName = null)
    {
        var floor = db.Floors.Include(f => f.Tables).FirstOrDefault(f => f.Name == name);
        if (floor == null && previousName != null)
            floor = db.Floors.Include(f => f.Tables).FirstOrDefault(f => f.Name == previousName);
        if (floor == null)
        {
            floor = new Floor { Name = name };
            db.Floors.Add(floor);
        }
        else
        {
            floor.Name = name;
        }

        foreach (var def in definitions)
        {
            var table = floor.Tables.FirstOrDefault(t => t.Name == def.Name);
            if (table == null)
            {
                floor.Tables.Add(new DiningTable
                {
                    Name = def.Name, Shape = def.Shape, Capacity = def.Capacity,
                    PositionX = def.X, PositionY = def.Y, Status = Enum.TableStatus.Available
                });
            }
            else
            {
                table.PositionX = def.X;
                table.PositionY = def.Y;
            }
        }
    }

    private static void UpgradeLegacyDatabase(AppDbContext db)
    {
        if (GetColumns(db, "Users").Contains("Email"))
        {
            db.Database.ExecuteSqlRaw("DROP INDEX IF EXISTS IX_Users_Email");
            db.Database.ExecuteSqlRaw("ALTER TABLE Users DROP COLUMN Email");
        }

        db.Database.ExecuteSqlRaw("UPDATE Users SET Role = 'Admin' WHERE Role = 'Manager'");
        db.Database.ExecuteSqlRaw("UPDATE Users SET Role = 'Customer' WHERE Role = 'Staff'");

        var products = GetColumns(db, "Products");
        if (!products.Contains("Unit"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Products ADD COLUMN Unit TEXT NOT NULL DEFAULT 'Ly'");
        if (!products.Contains("PurchasePrice"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Products ADD COLUMN PurchasePrice TEXT NOT NULL DEFAULT '0'");
        if (!products.Contains("IsDeleted"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Products ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0");

        var toppings = GetColumns(db, "Toppings");
        if (!toppings.Contains("Unit"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Toppings ADD COLUMN Unit TEXT NOT NULL DEFAULT 'Phần'");
        if (!toppings.Contains("PurchasePrice"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Toppings ADD COLUMN PurchasePrice TEXT NOT NULL DEFAULT '0'");
        if (!toppings.Contains("IsDeleted"))
            db.Database.ExecuteSqlRaw("ALTER TABLE Toppings ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0");

        // Chỉ gán giá vốn cho dữ liệu cũ khi cột vừa được thêm. Giá vốn 0 đã lưu vẫn hợp lệ.
        if (!products.Contains("PurchasePrice"))
        {
            foreach (var product in db.Products)
                product.PurchasePrice = Math.Round(product.Price * 0.4m, 0);
        }

        if (!toppings.Contains("PurchasePrice"))
        {
            foreach (var topping in db.Toppings)
                topping.PurchasePrice = Math.Round(topping.Price * 0.4m, 0);
        }
    }

    private static HashSet<string> GetColumns(AppDbContext db, string tableName) =>
        db.Database.SqlQuery<string>($"SELECT name AS Value FROM pragma_table_info({tableName})")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
}
