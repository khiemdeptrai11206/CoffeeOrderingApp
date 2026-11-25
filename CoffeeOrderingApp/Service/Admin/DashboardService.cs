using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class DashboardService
{
    public DashboardDto Load(DateTime date, DashboardPeriod period)
    {
        DateTime start = period switch
        {
            DashboardPeriod.Month => new DateTime(date.Year, date.Month, 1),
            DashboardPeriod.Year => new DateTime(date.Year, 1, 1),
            _ => date.Date
        };
        var (previousStart, end) = period switch
        {
            DashboardPeriod.Month => (start.AddMonths(-1), start.AddMonths(1)),
            DashboardPeriod.Year => (start.AddYears(-1), start.AddYears(1)),
            _ => (start.AddDays(-1), start.AddDays(1))
        };

        using var db = new AppDbContext();
        // Schema chưa có PaidAt. Các đơn đã thanh toán được chia kỳ theo CreatedAt.
        var orders = db.Orders.AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Paid &&
                o.CreatedAt >= previousStart && o.CreatedAt < end)
            .Select(o => new { o.CreatedAt, o.TotalPrice })
            .ToList();

        var currentOrders = orders.Where(o => o.CreatedAt >= start).ToList();
        var previousRevenue = orders.Where(o => o.CreatedAt < start).Sum(o => o.TotalPrice);

        // Giữ đủ các mốc bằng 0 để biểu đồ không bỏ mất giờ/ngày/tháng chưa có đơn.
        int pointCount = period switch
        {
            DashboardPeriod.Month => DateTime.DaysInMonth(start.Year, start.Month),
            DashboardPeriod.Year => 12,
            _ => 24
        };
        var totals = new decimal[pointCount];
        foreach (var order in currentOrders)
        {
            int index = period switch
            {
                DashboardPeriod.Month => order.CreatedAt.Day - 1,
                DashboardPeriod.Year => order.CreatedAt.Month - 1,
                _ => order.CreatedAt.Hour
            };
            totals[index] += order.TotalPrice;
        }
        var revenuePoints = Enumerable.Range(0, pointCount)
            .Select(i => new DashboardRevenuePointDto(period switch
            {
                DashboardPeriod.Month => start.AddDays(i),
                DashboardPeriod.Year => start.AddMonths(i),
                _ => start.AddHours(i)
            }, totals[i])).ToList();

        // Tính tổng decimal trong bộ nhớ để giữ độ chính xác tiền tệ trên SQLite.
        var bestSellers = db.OrderDetails.AsNoTracking()
            .Where(d => d.Order.Status == AppEnum.OrderStatus.Paid &&
                d.Order.CreatedAt >= start && d.Order.CreatedAt < end)
            .Select(d => new { d.ProductId, d.Product.Name, d.Quantity, d.UnitPrice })
            .ToList()
            .GroupBy(d => new { d.ProductId, d.Name })
            .Select(g => new DashboardProductDto(g.Key.ProductId, g.Key.Name,
                g.Sum(d => d.Quantity), g.Sum(d => d.Quantity * d.UnitPrice)))
            .OrderByDescending(p => p.Revenue)
            .ThenByDescending(p => p.Quantity)
            .ThenBy(p => p.ProductId)
            .Take(4).ToList();

        return new DashboardDto(start, end.AddDays(-1), currentOrders.Sum(o => o.TotalPrice),
            previousRevenue, currentOrders.Count, bestSellers, revenuePoints);
    }
}
