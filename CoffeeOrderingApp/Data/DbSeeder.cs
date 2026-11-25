using AppQuanLyQuanCaPhe.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Data;

public class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // -------------------------------------------------------------------
        // Xóa cột Email và đồng bộ lại Role trong bảng Users của SQLite
        // -------------------------------------------------------------------
        DropEmailColumnIfExists(db);
        NormalizeUserRoles(db);
        EnsureInventoryColumns(db);

        // -------------------------------------------------------------------
        // Cập nhật vị trí các bàn cho hợp lý trên mặt bằng quán
        // -------------------------------------------------------------------
        SeedOrUpdateTables(db);

        if (db.Users.Any())
        {
            SeedOrUpdateProductImages(db);
            SeedDefaultInventoryIfMissing(db);
            return;
        }

        var now = DateTime.Now;

        // ===================================================================
        // 1. Khối Tài khoản & Người dùng (Users)
        // ===================================================================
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

        // ===================================================================
        // 2. Khối Không gian & Bàn ghế (Floors & Tables)
        // ===================================================================
        // Đã được xử lý đầy đủ và tối ưu trong SeedOrUpdateTables() ở trên.

        // ===================================================================
        // 3. Khối Thực đơn (Menu: Categories, Products, Sizes, Toppings)
        // ===================================================================
        // Danh mục món sắp xếp theo thứ tự SortOrder chuẩn
        var coffee = new Category { Name = "Cà phê",   SortOrder = 1, IsActive = true, CreatedAt = now };
        var tea    = new Category { Name = "Trà",      SortOrder = 2, IsActive = true, CreatedAt = now };
        var smooth = new Category { Name = "Sinh tố",  SortOrder = 3, IsActive = true, CreatedAt = now };
        var cake   = new Category { Name = "Bánh",     SortOrder = 4, IsActive = true, CreatedAt = now };
        db.Categories.AddRange(coffee, tea, smooth, cake);

        // Sản phẩm theo từng danh mục
        var cfDen    = new Product { Category = coffee, Name = "Cà phê đen",     Price = 25000, Unit = "Ly",   PurchasePrice = 8000,  Stock = 45, MinimumStock = 15, Image = "cafe-den.png",       Description = "Cà phê phin truyền thống", IsAvailable = true, Point = 2, CreatedAt = now };
        var cfSua    = new Product { Category = coffee, Name = "Cà phê sữa",     Price = 29000, Unit = "Ly",   PurchasePrice = 10000, Stock = 38, MinimumStock = 15, Image = "cafe-sua.png",       Description = "Cà phê phin với sữa đặc",   IsAvailable = true, Point = 3, CreatedAt = now };
        var bacXiu   = new Product { Category = coffee, Name = "Bạc xỉu",        Price = 32000, Unit = "Ly",   PurchasePrice = 12000, Stock = 10, MinimumStock = 15, Image = "bac-xiu.png",        Description = "Nhiều sữa, ít cà phê",       IsAvailable = true, Point = 3, CreatedAt = now };
        var traDao   = new Product { Category = tea,    Name = "Trà đào cam sả", Price = 45000, Unit = "Ly",   PurchasePrice = 16000, Stock = 8,  MinimumStock = 15, Image = "tra-dao-cam-sa.png", Description = "Trà đào, cam, sả tươi",      IsAvailable = true, Point = 4, CreatedAt = now };
        var traVai   = new Product { Category = tea,    Name = "Trà vải",        Price = 42000, Unit = "Ly",   PurchasePrice = 15000, Stock = 28, MinimumStock = 12, Image = "tra-vai.png",        Description = "Trà vải thanh mát",          IsAvailable = true, Point = 4, CreatedAt = now };
        var stBo     = new Product { Category = smooth, Name = "Sinh tố bơ",     Price = 48000, Unit = "Ly",   PurchasePrice = 20000, Stock = 0,  MinimumStock = 10, Image = "sinh-to-bo.png",     Description = "Bơ sáp xay sữa",             IsAvailable = true, Point = 5, CreatedAt = now };
        var tiramisu = new Product { Category = cake,   Name = "Bánh tiramisu",  Price = 55000, Unit = "Phần", PurchasePrice = 25000, Stock = 6,  MinimumStock = 10, Image = "tiramisu.png",       Description = "Bánh ngọt vị cà phê",        IsAvailable = true, Point = 5, CreatedAt = now };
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
        var tranChau = new Topping { Name = "Trân châu đen", Price = 8000,  Unit = "Phần", PurchasePrice = 3000, Stock = 35, MinimumStock = 12, IsAvailable = true };
        var thachDua = new Topping { Name = "Thạch dừa",     Price = 7000,  Unit = "Phần", PurchasePrice = 2500, Stock = 30, MinimumStock = 12, IsAvailable = true };
        var kem      = new Topping { Name = "Kem cheese",    Price = 12000, Unit = "Phần", PurchasePrice = 5000, Stock = 5,  MinimumStock = 10, IsAvailable = true };
        var pudding  = new Topping { Name = "Pudding",       Price = 10000, Unit = "Phần", PurchasePrice = 4000, Stock = 22, MinimumStock = 10, IsAvailable = true };
        db.Toppings.AddRange(tranChau, thachDua, kem, pudding);

        // Liên kết Product - Topping
        foreach (var p in new[] { traDao, traVai })
            foreach (var t in new[] { tranChau, thachDua, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        foreach (var p in new[] { cfSua, bacXiu })
            foreach (var t in new[] { kem, pudding })
                db.ProductToppings.Add(new ProductTopping { Product = p, Topping = t });

        // ===================================================================
        // 4. Khối Khuyến mãi (Vouchers)
        // ===================================================================
        db.Vouchers.AddRange(
            new Voucher { Code = "WELCOME10", DiscountValue = 10000, MinOrderValue = 50000,  MaxDiscount = 10000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(3), IsActive = true, CreatedAt = now },
            new Voucher { Code = "SALE20K",   DiscountValue = 20000, MinOrderValue = 100000, MaxDiscount = 20000,
                          StartDate = now.Date, ExpiredDate = now.Date.AddMonths(1), IsActive = true, CreatedAt = now });

        db.SaveChanges();
    }

    /// <summary>
    /// Đồng bộ hoặc tạo mới danh sách bàn Tầng 1 và Tầng 2 với tọa độ chuẩn, không bị chồng đè.
    /// </summary>
    private static void SeedOrUpdateTables(AppDbContext db)
    {
        var f1 = db.Floors.FirstOrDefault(f => f.Name == "Tầng 1");
        if (f1 == null)
        {
            f1 = new Floor { Name = "Tầng 1" };
            db.Floors.Add(f1);
            db.SaveChanges();
        }

        var f2 = db.Floors.FirstOrDefault(f => f.Name == "Tầng 2");
        if (f2 == null)
        {
            f2 = new Floor { Name = "Tầng 2" };
            db.Floors.Add(f2);
            db.SaveChanges();
        }

        var f3 = db.Floors.FirstOrDefault(f => f.Name == "Tầng 3" || f.Name == "Sân thượng");
        if (f3 == null)
        {
            f3 = new Floor { Name = "Tầng 3" };
            db.Floors.Add(f3);
            db.SaveChanges();
        }
        else if (f3.Name != "Tầng 3")
        {
            f3.Name = "Tầng 3";
            db.SaveChanges();
        }

        // Danh sách định nghĩa bàn chuẩn cho Tầng 1 (bố cục thực tế quán cà phê: không cấn quầy bar, phủ đều sảnh)
        var floor1Definitions = new (string Name, string Shape, int Capacity, double X, double Y)[]
        {
            ("Quầy pha chế", "pha chế", 0, 700, 50),

            // ── KHU TRONG NHÀ (Bên trái: bố trí so le ziczac 2 hàng) ───────
            ("T1-01", "tròn",  2, 90,  150),
            ("T1-02", "vuông", 4, 90,  320),
            ("T1-03", "tròn",  2, 90,  490),
            ("T1-04", "vuông", 4, 270, 230),  // So le giữa T1-01 và T1-02
            ("T1-05", "hcn",   6, 280, 410),  // So le giữa T1-02 và T1-03

            // ── SẢNH CHÍNH & KHU BÊN PHẢI (Lùi sâu xuống Y >= 320, cách xa quầy bar) ───
            ("T1-06", "tròn",  2, 520,  320),
            ("T1-07", "vuông", 4, 740,  320),
            ("T1-08", "hcn",   6, 630,  480),  // So le ở giữa hàng dưới
            ("T1-09", "hcn",   6, 1000, 320),  // Phủ không gian bên phải
            ("T1-10", "tròn",  2, 1160, 440)   // Góc phải gần cửa vào
        };

        foreach (var def in floor1Definitions)
        {
            var table = db.Tables.FirstOrDefault(t => t.FloorId == f1.Id && t.Name == def.Name);
            if (table != null)
            {
                table.Shape = def.Shape;
                table.Capacity = def.Capacity;
                table.PositionX = def.X;
                table.PositionY = def.Y;
            }
            else
            {
                db.Tables.Add(new DiningTable
                {
                    Floor = f1,
                    Name = def.Name,
                    Shape = def.Shape,
                    Capacity = def.Capacity,
                    PositionX = def.X,
                    PositionY = def.Y,
                    Status = Enum.TableStatus.Available
                });
            }
        }

        // Danh sách định nghĩa bàn chuẩn cho Tầng 2
        var floor2Definitions = new (string Name, string Shape, int Capacity, double X, double Y)[]
        {
            ("T2-01", "tròn",  2, 160, 180),
            ("T2-02", "tròn",  2, 160, 380),
            ("T2-03", "vuông", 4, 520, 180),
            ("T2-04", "vuông", 4, 520, 380),
            ("T2-05", "hcn",   6, 880, 280)
        };

        foreach (var def in floor2Definitions)
        {
            var table = db.Tables.FirstOrDefault(t => t.FloorId == f2.Id && t.Name == def.Name);
            if (table != null)
            {
                table.Shape = def.Shape;
                table.Capacity = def.Capacity;
                table.PositionX = def.X;
                table.PositionY = def.Y;
            }
            else
            {
                db.Tables.Add(new DiningTable
                {
                    Floor = f2,
                    Name = def.Name,
                    Shape = def.Shape,
                    Capacity = def.Capacity,
                    PositionX = def.X,
                    PositionY = def.Y,
                    Status = Enum.TableStatus.Available
                });
            }
        }

        // Danh sách định nghĩa bàn chuẩn cho Tầng 3
        var floor3Definitions = new (string Name, string Shape, int Capacity, double X, double Y)[]
        {
            ("T3-01", "tròn",  2, 130, 170),
            ("T3-02", "vuông", 4, 130, 390),
            ("T3-03", "vuông", 4, 460, 220),
            ("T3-04", "hcn",   6, 460, 430),
            ("T3-05", "tròn",  2, 820, 200),
            ("T3-06", "hcn",   6, 900, 410)
        };

        foreach (var def in floor3Definitions)
        {
            var table = db.Tables.FirstOrDefault(t => t.FloorId == f3.Id && t.Name == def.Name);
            if (table != null)
            {
                table.Shape = def.Shape;
                table.Capacity = def.Capacity;
                table.PositionX = def.X;
                table.PositionY = def.Y;
            }
            else
            {
                db.Tables.Add(new DiningTable
                {
                    Floor = f3,
                    Name = def.Name,
                    Shape = def.Shape,
                    Capacity = def.Capacity,
                    PositionX = def.X,
                    PositionY = def.Y,
                    Status = Enum.TableStatus.Available
                });
            }
        }

        db.SaveChanges();
    }

    /// <summary>
    /// Đồng bộ tên file hình ảnh cho các sản phẩm đã tồn tại trong CSDL.
    /// </summary>
    private static void SeedOrUpdateProductImages(AppDbContext db)
    {
        var imageMap = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase)
        {
            ["Cà phê đen"]     = "cafe-den.png",
            ["Cà phê sữa"]     = "cafe-sua.png",
            ["Bạc xỉu"]        = "bac-xiu.png",
            ["Trà đào cam sả"] = "tra-dao-cam-sa.png",
            ["Trà vải"]        = "tra-vai.png",
            ["Sinh tố bơ"]     = "sinh-to-bo.png",
            ["Bánh tiramisu"]  = "tiramisu.png"
        };

        var products = db.Products.ToList();
        bool changed = false;

        foreach (var product in products)
        {
            if (imageMap.TryGetValue(product.Name, out var imageName) && product.Image != imageName)
            {
                product.Image = imageName;
                changed = true;
            }
        }

        if (changed)
        {
            db.SaveChanges();
        }
    }

    /// <summary>
    /// Xóa cột Email và index IX_Users_Email khỏi bảng Users trong SQLite nếu còn tồn tại.
    /// </summary>
    private static void DropEmailColumnIfExists(AppDbContext db)
    {
        try
        {
            var conn = db.Database.GetDbConnection();
            bool wasClosed = conn.State != System.Data.ConnectionState.Open;
            if (wasClosed) conn.Open();

            bool hasEmail = false;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA table_info(Users);";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var colName = reader["name"]?.ToString();
                    if (string.Equals(colName, "Email", StringComparison.OrdinalIgnoreCase))
                    {
                        hasEmail = true;
                        break;
                    }
                }
            }

            if (hasEmail)
            {
                using var dropIdx = conn.CreateCommand();
                dropIdx.CommandText = "DROP INDEX IF EXISTS IX_Users_Email;";
                dropIdx.ExecuteNonQuery();

                using var dropCol = conn.CreateCommand();
                dropCol.CommandText = "ALTER TABLE Users DROP COLUMN Email;";
                dropCol.ExecuteNonQuery();
            }

            if (wasClosed) conn.Close();
        }
        catch
        {
            // Bỏ qua nếu bảng Users chưa được tạo
        }
    }

    /// <summary>
    /// Chuyển đổi các giá trị Role cũ ('Manager', 'Staff') trong bảng Users sang 2 Role chuẩn ('Admin', 'Customer')
    /// và đồng bộ mật khẩu mẫu của tài khoản 0900000002.
    /// </summary>
    private static void NormalizeUserRoles(AppDbContext db)
    {
        try
        {
            db.Database.ExecuteSqlRaw(@"
                UPDATE Users SET Role = 'Admin' WHERE Role = 'Manager';
                UPDATE Users SET Role = 'Customer' WHERE Role = 'Staff';
            ");

            var user2 = db.Users.FirstOrDefault(u => u.Phone == "0900000002");
            if (user2 != null && user2.Name == "Nhân viên A")
            {
                user2.Name = "Khách hàng";
                user2.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123");
                db.SaveChanges();
            }
        }
        catch
        {
            // Bỏ qua nếu bảng Users chưa tồn tại
        }
    }

    /// <summary>
    /// Bổ sung các cột quản lý tồn kho và giá vốn cho Products và Toppings trên SQLite hiện có.
    /// </summary>
    private static void EnsureInventoryColumns(AppDbContext db)
    {
        EnsureTableColumns(db, "Products", "Ly");
        EnsureTableColumns(db, "Toppings", "Phần");
    }

    private static void EnsureTableColumns(AppDbContext db, string tableName, string defaultUnit)
    {
        try
        {
            var conn = db.Database.GetDbConnection();
            bool wasClosed = conn.State != System.Data.ConnectionState.Open;
            if (wasClosed) conn.Open();

            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"PRAGMA table_info({tableName});";
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var colName = reader["name"]?.ToString();
                    if (!string.IsNullOrEmpty(colName))
                        existingColumns.Add(colName);
                }
            }

            if (existingColumns.Count > 0)
            {
                var statements = new List<string>();
                if (!existingColumns.Contains("Unit"))
                    statements.Add($"ALTER TABLE {tableName} ADD COLUMN Unit TEXT NOT NULL DEFAULT '{defaultUnit}';");
                if (!existingColumns.Contains("PurchasePrice"))
                    statements.Add($"ALTER TABLE {tableName} ADD COLUMN PurchasePrice TEXT NOT NULL DEFAULT '0';");
                if (!existingColumns.Contains("Stock"))
                    statements.Add($"ALTER TABLE {tableName} ADD COLUMN Stock INTEGER NOT NULL DEFAULT 0;");
                if (!existingColumns.Contains("MinimumStock"))
                    statements.Add($"ALTER TABLE {tableName} ADD COLUMN MinimumStock INTEGER NOT NULL DEFAULT 0;");
                if (!existingColumns.Contains("IsDeleted"))
                    statements.Add($"ALTER TABLE {tableName} ADD COLUMN IsDeleted INTEGER NOT NULL DEFAULT 0;");

                foreach (var sql in statements)
                {
                    using var alterCmd = conn.CreateCommand();
                    alterCmd.CommandText = sql;
                    alterCmd.ExecuteNonQuery();
                }
            }

            if (wasClosed) conn.Close();
        }
        catch
        {
            // Bỏ qua nếu bảng chưa được tạo
        }
    }

    /// <summary>
    /// Gán dữ liệu tồn kho và giá vốn mặc định cho các mặt hàng cũ vừa nâng cấp schema.
    /// </summary>
    private static void SeedDefaultInventoryIfMissing(AppDbContext db)
    {
        var productDefaults = new Dictionary<string, (string Unit, decimal PurchasePrice, int Stock, int MinStock)>(
            StringComparer.CurrentCultureIgnoreCase)
        {
            ["Cà phê đen"]     = ("Ly",   8000m,  45, 15),
            ["Cà phê sữa"]     = ("Ly",   10000m, 38, 15),
            ["Bạc xỉu"]        = ("Ly",   12000m, 10, 15),
            ["Trà đào cam sả"] = ("Ly",   16000m, 8,  15),
            ["Trà vải"]        = ("Ly",   15000m, 28, 12),
            ["Sinh tố bơ"]     = ("Ly",   20000m, 0,  10),
            ["Bánh tiramisu"]  = ("Phần", 25000m, 6,  10)
        };

        var toppingDefaults = new Dictionary<string, (string Unit, decimal PurchasePrice, int Stock, int MinStock)>(
            StringComparer.CurrentCultureIgnoreCase)
        {
            ["Trân châu đen"] = ("Phần", 3000m, 35, 12),
            ["Thạch dừa"]     = ("Phần", 2500m, 30, 12),
            ["Kem cheese"]    = ("Phần", 5000m, 5,  10),
            ["Pudding"]       = ("Phần", 4000m, 22, 10)
        };

        bool changed = false;

        foreach (var p in db.Products.ToList())
        {
            if (p.PurchasePrice == 0m && p.Stock == 0 && p.MinimumStock == 0)
            {
                if (productDefaults.TryGetValue(p.Name, out var def))
                {
                    p.Unit = def.Unit;
                    p.PurchasePrice = def.PurchasePrice;
                    p.Stock = def.Stock;
                    p.MinimumStock = def.MinStock;
                }
                else
                {
                    p.Unit = string.IsNullOrWhiteSpace(p.Unit) ? "Ly" : p.Unit;
                    p.PurchasePrice = Math.Round(p.Price * 0.4m, 0);
                    p.Stock = 25;
                    p.MinimumStock = 10;
                }
                changed = true;
            }
        }

        foreach (var t in db.Toppings.ToList())
        {
            if (t.PurchasePrice == 0m && t.Stock == 0 && t.MinimumStock == 0)
            {
                if (toppingDefaults.TryGetValue(t.Name, out var def))
                {
                    t.Unit = def.Unit;
                    t.PurchasePrice = def.PurchasePrice;
                    t.Stock = def.Stock;
                    t.MinimumStock = def.MinStock;
                }
                else
                {
                    t.Unit = string.IsNullOrWhiteSpace(t.Unit) ? "Phần" : t.Unit;
                    t.PurchasePrice = Math.Round(t.Price * 0.4m, 0);
                    t.Stock = 20;
                    t.MinimumStock = 10;
                }
                changed = true;
            }
        }

        if (changed)
        {
            db.SaveChanges();
        }
    }
}
