using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public interface ISalesInvoicesService
{
    Task<SalesInvoicesReportDto> LoadAsync(SalesInvoicePeriod period, DateTime now, CancellationToken cancellationToken = default);
    Task<SalesInvoiceDetailDto?> LoadDetailAsync(int orderId, CancellationToken cancellationToken = default);
}

public sealed class SalesInvoicesService : ISalesInvoicesService
{
    public async Task<SalesInvoicesReportDto> LoadAsync(SalesInvoicePeriod period, DateTime now,
        CancellationToken cancellationToken = default)
    {
        DateTime today = now.Date;
        DateTime start = period switch
        {
            SalesInvoicePeriod.Today => today,
            SalesInvoicePeriod.Yesterday => today.AddDays(-1),
            SalesInvoicePeriod.LastSevenDays => today.AddDays(-6),
            SalesInvoicePeriod.ThisMonth => new DateTime(today.Year, today.Month, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(period))
        };
        DateTime end = period == SalesInvoicePeriod.Yesterday ? today : today.AddDays(1);
        using var db = new AppDbContext();
        // Không xem đơn đang mở là hóa đơn; đơn hủy không phải giao dịch hoàn tiền.
        var orders = await db.Orders.AsNoTracking()
            .Where(o => (o.Status == AppEnum.OrderStatus.Paid || o.Status == AppEnum.OrderStatus.Cancelled)
                && o.CreatedAt >= start && o.CreatedAt < end && o.CreatedAt <= now)
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            .Select(o => new
            {
                o.Id, o.CreatedAt, Customer = o.Customer != null ? o.Customer.Name : "Khách lẻ",
                Cashier = o.Staff.Name, o.OrderType, o.PaymentMethod, o.TotalPrice, o.Status,
                Tables = o.OrderTables.Select(t => t.Table.Name).ToList()
            }).ToListAsync(cancellationToken);
        var items = orders.Select(o => new SalesInvoiceRowDto(o.Id, o.CreatedAt, o.Customer,
            Channel(o.OrderType, o.Tables), o.Cashier, o.PaymentMethod, o.TotalPrice, o.Status)).ToList();
        return new SalesInvoicesReportDto(start, end, now, items);
    }

    public async Task<SalesInvoiceDetailDto?> LoadDetailAsync(int orderId, CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var order = await db.Orders.AsNoTracking().AsSplitQuery()
            .Include(o => o.Customer).Include(o => o.Staff)
            .Include(o => o.OrderTables).ThenInclude(t => t.Table)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Include(o => o.OrderDetails).ThenInclude(d => d.ProductSize)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Toppings).ThenInclude(t => t.Topping)
            .SingleOrDefaultAsync(o => o.Id == orderId
                && (o.Status == AppEnum.OrderStatus.Paid || o.Status == AppEnum.OrderStatus.Cancelled), cancellationToken);
        if (order == null) return null;
        var row = new SalesInvoiceRowDto(order.Id, order.CreatedAt, order.Customer?.Name ?? "Khách lẻ",
            Channel(order.OrderType, order.OrderTables.Select(t => t.Table.Name)), order.Staff.Name,
            order.PaymentMethod, order.TotalPrice, order.Status);
        var lines = order.OrderDetails.OrderBy(d => d.Id).Select(d =>
        {
            var options = new List<string>();
            if (d.ProductSize != null) options.Add("Size " + d.ProductSize.SizeName);
            options.AddRange(d.Toppings.OrderBy(t => t.Id).Select(t => $"{t.Topping.Name} ×{t.Quantity}"));
            // Dùng giá lưu trên chi tiết, không lấy giá hiện tại trong thực đơn.
            return new SalesInvoiceLineDto(d.Product.Name, string.Join(", ", options), d.Quantity, d.UnitPrice,
                d.UnitPrice * d.Quantity + d.Toppings.Sum(t => t.Price * t.Quantity));
        }).ToList();
        return new SalesInvoiceDetailDto(row, order.GuestCount, order.Note ?? "", order.Subtotal, order.DiscountAmount, lines);
    }

    private static string Channel(AppEnum.OrderType type, IEnumerable<string> tables)
    {
        string names = string.Join(", ", tables.OrderBy(n => n, StringComparer.OrdinalIgnoreCase));
        return names.Length > 0 ? "Bàn " + names : type == AppEnum.OrderType.TakeAway ? "Mang đi" : "Tại quầy";
    }
}
