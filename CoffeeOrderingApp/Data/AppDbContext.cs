using AppQuanLyQuanCaPhe.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Data;

public class AppDbContext : DbContext
{
    // ===== 1. Khối Tài khoản & Người dùng =====
    public DbSet<User> Users => Set<User>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();

    // ===== 2. Khối Không gian & Bàn ghế =====
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<DiningTable> Tables => Set<DiningTable>();

    // ===== 3. Khối Thực đơn (Menu) =====
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<Topping> Toppings => Set<Topping>();
    public DbSet<ProductTopping> ProductToppings => Set<ProductTopping>();

    // ===== 4. Khối Khuyến mãi & Đơn hàng =====
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderTable> OrderTables => Set<OrderTable>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderDetailTopping> OrderDetailToppings => Set<OrderDetailTopping>();

    public static string GetDataDirectory()
    {
        var processPath = Environment.ProcessPath;
        var exeDir = !string.IsNullOrEmpty(processPath)
            && !string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase)
            ? (Path.GetDirectoryName(processPath) ?? AppContext.BaseDirectory)
            : AppContext.BaseDirectory;

        var dataDir = Path.Combine(exeDir, "Data");
        Directory.CreateDirectory(dataDir);
        return dataDir;
    }

    public static string GetDatabasePath() =>
        Path.Combine(GetDataDirectory(), "coffee.db");

    public static string GetImagesDirectory()
    {
        var imagesDir = Path.Combine(GetDataDirectory(), "ProductImages");
        Directory.CreateDirectory(imagesDir);
        return imagesDir;
    }

    public static void EnsureEmbeddedDatabaseReady()
    {
        var dbPath = GetDatabasePath();
        var dir = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var assembly = typeof(AppDbContext).Assembly;

        if (!File.Exists(dbPath) || new FileInfo(dbPath).Length == 0)
        {
            using var stream = assembly.GetManifestResourceStream("CoffeeOrderingApp.Resource.coffee.db");
            if (stream != null)
            {
                using var fileStream = new FileStream(dbPath, FileMode.Create, FileAccess.Write, FileShare.None);
                stream.CopyTo(fileStream);
            }
        }

        const string imagePrefix = "CoffeeOrderingApp.Resource.ProductImages.";
        var imagesDir = GetImagesDirectory();
        foreach (var resourceName in assembly.GetManifestResourceNames())
        {
            if (!resourceName.StartsWith(imagePrefix, StringComparison.Ordinal))
                continue;

            string fileName = resourceName[imagePrefix.Length..];
            string destImagePath = Path.Combine(imagesDir, fileName);
            if (File.Exists(destImagePath))
                continue;

            using var imgStream = assembly.GetManifestResourceStream(resourceName);
            if (imgStream == null)
                continue;

            using var outStream = new FileStream(destImagePath, FileMode.Create, FileAccess.Write, FileShare.None);
            imgStream.CopyTo(outStream);
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = GetDatabasePath();
        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // -------------------------------------------------------------------
        // 1. Cấu hình Tài khoản & Người dùng (Users & Points)
        // -------------------------------------------------------------------
        mb.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Phone).IsUnique();
            entity.Property(x => x.Role).HasConversion<string>();
            entity.Property(x => x.Status).HasConversion<string>();
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
        });

        mb.Entity<PointTransaction>(entity =>
        {
            entity.Property(x => x.TransactionType).HasConversion<string>();
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
        });

        // -------------------------------------------------------------------
        // 2. Cấu hình Không gian & Bàn ghế (Floors & Tables)
        // -------------------------------------------------------------------
        mb.Entity<DiningTable>(entity =>
        {
            entity.ToTable("Tables");
            entity.Property(x => x.Status).HasConversion<string>();
            entity.Property(x => x.Shape).HasMaxLength(50);
        });

        // -------------------------------------------------------------------
        // 3. Cấu hình Thực đơn (Menu)
        // -------------------------------------------------------------------
        mb.Entity<Category>(entity =>
        {
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
            entity.Property(x => x.UpdatedAt).HasColumnType("DATETIME");
        });

        mb.Entity<Product>(entity =>
        {
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
            entity.Property(x => x.UpdatedAt).HasColumnType("DATETIME");
        });

        mb.Entity<ProductTopping>(entity =>
        {
            entity.HasKey(x => new { x.ProductId, x.ToppingId });
        });

        // -------------------------------------------------------------------
        // 4. Cấu hình Khuyến mãi & Đơn hàng (Vouchers & Orders)
        // -------------------------------------------------------------------
        mb.Entity<Voucher>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.StartDate).HasColumnType("DATETIME");
            entity.Property(x => x.ExpiredDate).HasColumnType("DATETIME");
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
        });

        mb.Entity<Order>(entity =>
        {
            entity.Property(x => x.OrderType).HasConversion<string>();
            entity.Property(x => x.PaymentMethod).HasConversion<string>();
            entity.Property(x => x.Status).HasConversion<string>();
            entity.Property(x => x.CreatedAt).HasColumnType("DATETIME");
            entity.Property(x => x.UpdatedAt).HasColumnType("DATETIME");

            entity.HasOne(o => o.Staff)
                .WithMany(u => u.StaffOrders)
                .HasForeignKey(o => o.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.Customer)
                .WithMany(u => u.CustomerOrders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Chi tiết món
        mb.Entity<OrderDetail>(entity =>
        {
            entity.HasOne(d => d.ProductSize)
                .WithMany(s => s.OrderDetails)
                .HasForeignKey(d => d.ProductSizeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Liên kết N-N: Order - Table
        mb.Entity<OrderTable>(entity =>
        {
            entity.HasKey(x => new { x.OrderId, x.TableId });

            entity.HasOne(x => x.Order)
                .WithMany(x => x.OrderTables)
                .HasForeignKey(x => x.OrderId);

            entity.HasOne(x => x.Table)
                .WithMany(x => x.OrderTables)
                .HasForeignKey(x => x.TableId);
        });
    }
}
