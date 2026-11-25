using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class DashboardService
{
    public DashboardOverviewDto LoadTodayOverview(DateTime today)
    {
        DateTime todayStart = today.Date;
        DateTime sevenDaysStart = todayStart.AddDays(-6);
        DateTime tomorrowStart = todayStart.AddDays(1);

        using var db = new AppDbContext();

        var recentOrders = db.Orders.AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Paid
                && o.CreatedAt >= sevenDaysStart
                && o.CreatedAt < tomorrowStart)
            .Select(o => new { o.CreatedAt, o.TotalPrice })
            .ToList();

        var todayOrders = recentOrders.Where(o => o.CreatedAt >= todayStart).ToList();
        decimal todayRevenue = todayOrders.Sum(o => o.TotalPrice);

        var ordersByDate = recentOrders
            .GroupBy(o => o.CreatedAt.Date)
            .ToDictionary(g => g.Key, g => (Count: g.Count(), Revenue: g.Sum(x => x.TotalPrice)));

        var lastSevenDays = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                DateTime date = todayStart.AddDays(-offset);
                var stat = ordersByDate.GetValueOrDefault(date);
                return new DailyRevenueItemDto(date, stat.Count, stat.Revenue);
            })
            .ToList();

        var todayDetails = db.OrderDetails.AsNoTracking()
            .Where(d => d.Order.Status == AppEnum.OrderStatus.Paid
                && d.Order.CreatedAt >= todayStart
                && d.Order.CreatedAt < tomorrowStart)
            .Select(d => new
            {
                d.ProductId,
                ProductName = d.Product.Name,
                ProductCost = d.Product.PurchasePrice,
                d.Quantity,
                d.UnitPrice,
                ToppingCost = d.Toppings.Select(t => new { t.Quantity, Cost = t.Topping.PurchasePrice }).ToList()
            })
            .ToList();

        decimal todayCost = 0m;
        foreach (var d in todayDetails)
        {
            todayCost += d.Quantity * d.ProductCost;
            foreach (var t in d.ToppingCost)
                todayCost += t.Quantity * t.Cost;
        }

        var topProducts = todayDetails
            .GroupBy(d => new { d.ProductId, d.ProductName })
            .Select(g => new DashboardProductDto(
                g.Key.ProductId,
                g.Key.ProductName,
                g.Sum(d => d.Quantity),
                g.Sum(d => d.Quantity * d.UnitPrice)))
            .OrderByDescending(p => p.Revenue)
            .ThenByDescending(p => p.Quantity)
            .Take(5)
            .ToList();

        return new DashboardOverviewDto(
            todayStart,
            todayRevenue,
            todayOrders.Count,
            todayRevenue - todayCost,
            lastSevenDays,
            topProducts);
    }

    public SalesReportDto LoadReport(DateTime date, DashboardPeriod period)
    {
        DateTime start = period switch
        {
            DashboardPeriod.Month => new DateTime(date.Year, date.Month, 1),
            DashboardPeriod.Year => new DateTime(date.Year, 1, 1),
            _ => date.Date
        };
        DateTime end = period switch
        {
            DashboardPeriod.Month => start.AddMonths(1),
            DashboardPeriod.Year => start.AddYears(1),
            _ => start.AddDays(1)
        };

        using var db = new AppDbContext();
        var orders = db.Orders.AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Paid && o.CreatedAt >= start && o.CreatedAt < end)
            .Select(o => o.TotalPrice)
            .ToList();

        decimal totalRevenue = orders.Sum();

        var orderDetails = db.OrderDetails.AsNoTracking()
            .Where(d => d.Order.Status == AppEnum.OrderStatus.Paid && d.Order.CreatedAt >= start && d.Order.CreatedAt < end)
            .Select(d => new
            {
                d.ProductId,
                ProductCost = d.Product.PurchasePrice,
                d.Quantity,
                d.UnitPrice,
                ToppingCost = d.Toppings.Select(t => new { t.Quantity, Cost = t.Topping.PurchasePrice }).ToList()
            })
            .ToList();

        decimal totalCost = 0m;
        foreach (var d in orderDetails)
        {
            totalCost += d.Quantity * d.ProductCost;
            foreach (var t in d.ToppingCost)
                totalCost += t.Quantity * t.Cost;
        }

        var salesByProduct = orderDetails
            .GroupBy(d => d.ProductId)
            .ToDictionary(
                g => g.Key,
                g => (
                    Qty: g.Sum(x => x.Quantity),
                    Rev: g.Sum(x => x.Quantity * x.UnitPrice),
                    Cost: g.Sum(x => x.Quantity * x.ProductCost)));

        var products = db.Products.AsNoTracking()
            .Where(p => !p.IsDeleted)
            .Select(p => new { p.Id, p.Name, CategoryName = p.Category.Name })
            .ToList();

        var rows = products
            .Select(p =>
            {
                var stat = salesByProduct.GetValueOrDefault(p.Id);
                return new ReportItemRowDto(
                    p.Name,
                    p.CategoryName,
                    stat.Qty,
                    stat.Rev,
                    stat.Rev - stat.Cost);
            })
            .OrderByDescending(r => r.Revenue)
            .ThenByDescending(r => r.SoldQuantity)
            .ThenBy(r => r.Name)
            .ToList();

        return new SalesReportDto(
            start,
            end.AddDays(-1),
            totalRevenue,
            orders.Count,
            totalRevenue - totalCost,
            rows);
    }
}
