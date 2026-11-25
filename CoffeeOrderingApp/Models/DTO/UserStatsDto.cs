using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Models.DTO;

public sealed record UserStatsRowDto(
    int Id,
    string Name,
    string Phone,
    AppEnum.UserRole Role,
    string RoleText,
    AppEnum.UserStatus Status,
    string StatusText,
    int Points,
    DateTime CreatedAt,
    int PaidOrderCount,
    decimal TotalSpent,
    DateTime? LastOrderAt);

public sealed record UserStatsDto(
    int TotalUsers,
    int CustomerCount,
    int ActiveCount,
    int TotalPoints,
    decimal TotalSpent,
    IReadOnlyList<UserStatsRowDto> Users);
