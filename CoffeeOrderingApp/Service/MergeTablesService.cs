using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

// Chỉ đọc dữ liệu; không gộp đơn hoặc đổi trạng thái bàn.
public sealed class MergeTablesService
{
    public async Task<IReadOnlyList<MergeTableDto>> LoadServingTablesAsync(CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        // Bàn có khách được xác định qua liên kết đơn Unpaid, giống TableService.
        var rows = await db.OrderTables.AsNoTracking()
            .Where(t => t.Order.Status == AppEnum.OrderStatus.Unpaid
                && t.Table.Status != AppEnum.TableStatus.Inactive
                && t.Table.Shape != "pha chế")
            .OrderBy(t => t.Table.FloorId).ThenBy(t => t.Table.Name).ThenBy(t => t.TableId).ThenBy(t => t.OrderId)
            .Select(t => new
            {
                t.TableId,
                Code = t.Table.Name,
                FloorName = t.Table.Floor.Name,
                t.OrderId,
                Guests = t.Order.GuestCount,
                Items = t.Order.OrderDetails.Sum(d => (int?)d.Quantity) ?? 0,
                Amount = t.Order.TotalPrice
            }).ToListAsync(cancellationToken);

        // Tổng hợp decimal trong bộ nhớ để không phụ thuộc phép SUM decimal của SQLite.
        return rows.GroupBy(t => new { t.TableId, t.Code, t.FloorName })
            .Select(g => new MergeTableDto(g.Key.TableId, g.Key.Code, g.Key.FloorName,
                g.GroupBy(t => t.OrderId).Select(o => o.First())
                    .Select(o => new MergeOrderDto(o.OrderId, o.Guests, o.Items, o.Amount)).ToList()))
            .ToList();
    }
}
