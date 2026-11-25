using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class UserStatsService
{
    public async Task<UserStatsDto> LoadAsync(CancellationToken cancellationToken = default)
    {
        await using var db = new AppDbContext();

        var users = await db.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var paidOrders = await db.Orders
            .AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Paid)
            .Select(o => new
            {
                EffectiveUserId = o.CustomerId ?? o.StaffId,
                o.TotalPrice,
                o.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var orderStatsByUser = paidOrders
            .GroupBy(o => o.EffectiveUserId)
            .ToDictionary(
                g => g.Key,
                g => (
                    Count: g.Count(),
                    Spent: g.Sum(x => x.TotalPrice),
                    LastOrderAt: (DateTime?)g.Max(x => x.CreatedAt)
                ));

        var rows = users
            .Select(u =>
            {
                orderStatsByUser.TryGetValue(u.Id, out var stats);
                return new UserStatsRowDto(
                    u.Id,
                    u.Name,
                    string.IsNullOrWhiteSpace(u.Phone) ? "—" : u.Phone,
                    u.Role,
                    FormatRole(u.Role),
                    u.Status,
                    FormatStatus(u.Status),
                    u.Points,
                    u.CreatedAt,
                    stats.Count,
                    stats.Spent,
                    stats.LastOrderAt);
            })
            .OrderByDescending(r => r.TotalSpent)
            .ThenByDescending(r => r.PaidOrderCount)
            .ThenByDescending(r => r.Points)
            .ThenBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        return new UserStatsDto(
            TotalUsers: rows.Count,
            CustomerCount: rows.Count(r => r.Role == AppEnum.UserRole.Customer),
            ActiveCount: rows.Count(r => r.Status == AppEnum.UserStatus.Active),
            TotalPoints: rows.Sum(r => r.Points),
            TotalSpent: rows.Sum(r => r.TotalSpent),
            Users: rows);
    }

    private static string FormatRole(AppEnum.UserRole role) => role switch
    {
        AppEnum.UserRole.Admin => "Quản trị viên",
        _ => "Khách hàng"
    };

    private static string FormatStatus(AppEnum.UserStatus status) => status switch
    {
        AppEnum.UserStatus.Active => "Hoạt động",
        AppEnum.UserStatus.Inactive => "Chưa kích hoạt",
        AppEnum.UserStatus.Banned => "Đã khóa",
        _ => status.ToString()
    };
}
