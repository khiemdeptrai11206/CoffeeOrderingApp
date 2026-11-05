using AppQuanLyQuanCaPhe.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<Topping> Toppings => Set<Topping>();
    public DbSet<ProductTopping> ProductToppings => Set<ProductTopping>();
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<DiningTable> Tables => Set<DiningTable>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OrderDetailTopping> OrderDetailToppings => Set<OrderDetailTopping>();
    public DbSet<OrderTable> OrderTables => Set<OrderTable>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "coffee.db");
        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<ProductTopping>().HasKey(x => new { x.ProductId, x.ToppingId });

        mb.Entity<DiningTable>().ToTable("Tables");

        mb.Entity<Order>()
            .HasOne(o => o.Staff).WithMany(u => u.StaffOrders)
            .HasForeignKey(o => o.StaffId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Order>()
            .HasOne(o => o.Customer).WithMany(u => u.CustomerOrders)
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<OrderDetail>()
            .HasOne(d => d.ProductSize).WithMany(s => s.OrderDetails)
            .HasForeignKey(d => d.ProductSizeId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<User>().Property(x => x.Role).HasConversion<string>();
        mb.Entity<User>().Property(x => x.Status).HasConversion<string>();
        mb.Entity<DiningTable>().Property(x => x.Status).HasConversion<string>();
        mb.Entity<Order>().Property(x => x.OrderType).HasConversion<string>();
        mb.Entity<Order>().Property(x => x.PaymentMethod).HasConversion<string>();
        mb.Entity<Order>().Property(x => x.Status).HasConversion<string>();
        mb.Entity<PointTransaction>().Property(x => x.TransactionType).HasConversion<string>();

        // Order - OrderTable (N-N)
        mb.Entity<OrderTable>()
            .HasKey(x => new { x.OrderId, x.TableId });

        mb.Entity<OrderTable>()
            .HasOne(x => x.Order)
            .WithMany(x => x.OrderTables)
            .HasForeignKey(x => x.OrderId);

        mb.Entity<OrderTable>()
            .HasOne(x => x.Table)
            .WithMany(x => x.OrderTables)
            .HasForeignKey(x => x.TableId);
        
        mb.Entity<User>().HasIndex(x => x.Email).IsUnique();
        mb.Entity<Voucher>().HasIndex(x => x.Code).IsUnique();
    }
}
