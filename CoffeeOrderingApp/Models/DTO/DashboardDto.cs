namespace CoffeeOrderingApp.Models.DTO;

public enum DashboardPeriod { Day, Month, Year }

public sealed record DashboardProductDto(int ProductId, string Name, int Quantity, decimal Revenue);

public sealed record DailyRevenueItemDto(DateTime Date, int OrderCount, decimal Revenue);

public sealed record DashboardOverviewDto(
    DateTime Today,
    decimal TodayRevenue,
    int TodayOrders,
    decimal TodayProfit,
    IReadOnlyList<DailyRevenueItemDto> LastSevenDaysRevenue,
    IReadOnlyList<DashboardProductDto> TopProducts);

public sealed record ReportItemRowDto(
    string Name,
    string CategoryName,
    int SoldQuantity,
    decimal Revenue,
    decimal Profit);

public sealed record SalesReportDto(
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalRevenue,
    int OrderCount,
    decimal EstimatedProfit,
    IReadOnlyList<ReportItemRowDto> Items);
