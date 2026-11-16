using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class DashboardService
{
    public async Task<DashboardDto> LoadAsync(DateTime now)
    {
        using var db = new AppDbContext();
        DateTime today = now.Date;
        DateTime yesterday = today.AddDays(-1);
        DateTime yesterdayCutoff = now.AddDays(-1);

        // Chưa có PaidAt trong schema: dùng CreatedAt cho các đơn đã thanh toán.
        // SQLite không hỗ trợ mọi phép tổng hợp decimal; chỉ lấy cột cần thiết
        // rồi cộng bằng decimal trong bộ nhớ để giữ độ chính xác tiền tệ.
        var orders = await db.Orders.AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Paid
                && o.CreatedAt >= yesterday && o.CreatedAt <= now)
            .Select(o => new { o.CreatedAt, o.TotalPrice })
            .ToListAsync();

        var todayOrders = orders.Where(o => o.CreatedAt >= today).ToList();
        decimal[] hourly = new decimal[24];
        foreach (var order in todayOrders)
            hourly[order.CreatedAt.Hour] += order.TotalPrice;

        var details = await db.OrderDetails.AsNoTracking()
            .Where(d => d.Order.Status == AppEnum.OrderStatus.Paid
                && d.Order.CreatedAt >= today && d.Order.CreatedAt <= now)
            .Select(d => new { d.ProductId, d.Product.Name, d.Quantity, d.UnitPrice })
            .ToListAsync();

        // Doanh số món theo giá lưu lúc bán, trước giảm giá hóa đơn, không gồm topping.
        var bestSellers = details.GroupBy(d => new { d.ProductId, d.Name })
            .Select(g => new DashboardProductDto(g.Key.ProductId, g.Key.Name,
                g.Sum(d => d.Quantity), g.Sum(d => d.Quantity * d.UnitPrice)))
            .OrderByDescending(p => p.Quantity)
            .ThenByDescending(p => p.Revenue)
            .ThenBy(p => p.ProductId)
            .Take(4).ToList();

        return new DashboardDto(now, todayOrders.Sum(o => o.TotalPrice),
            orders.Where(o => o.CreatedAt < today && o.CreatedAt <= yesterdayCutoff)
                .Sum(o => o.TotalPrice),
            todayOrders.Count, hourly, bestSellers);
    }
}
