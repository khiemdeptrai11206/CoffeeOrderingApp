namespace CoffeeOrderingApp.Models.DTO;

public sealed record DashboardProductDto(int ProductId, string Name, int Quantity, decimal Revenue);

public sealed record DashboardDto(
    DateTime UpdatedAt,
    decimal Revenue,
    decimal YesterdayRevenue,
    int OrderCount,
    decimal[] HourlyRevenue,
    IReadOnlyList<DashboardProductDto> BestSellers);
