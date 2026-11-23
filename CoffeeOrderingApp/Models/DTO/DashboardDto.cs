namespace CoffeeOrderingApp.Models.DTO;

public enum DashboardPeriod { Day, Month, Year }

public sealed record DashboardProductDto(int ProductId, string Name, int Quantity, decimal Revenue);
public sealed record DashboardRevenuePointDto(DateTime Time, decimal Revenue);

public sealed record DashboardDto(
    DateTime StartDate,
    DateTime EndDate,
    decimal Revenue,
    decimal PreviousRevenue,
    int OrderCount,
    IReadOnlyList<DashboardProductDto> BestSellers,
    IReadOnlyList<DashboardRevenuePointDto> RevenuePoints);
