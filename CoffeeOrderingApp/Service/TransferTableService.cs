using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class TransferTableService
{
    private const string BarShape = "pha chế";

    private static IQueryable<OrderTable> QueryUserActiveOrderTables(AppDbContext db, int userId, AppEnum.UserRole role)
    {
        return db.OrderTables
            .Where(ot => ot.Order.Status == AppEnum.OrderStatus.Unpaid
                && ot.Table.Status != AppEnum.TableStatus.Inactive
                && ot.Table.Shape != BarShape
                && (ot.Order.CustomerId == userId || ot.Order.StaffId == userId));
    }

    // Kiểm tra nhanh người dùng hiện tại có bàn nào đang được phục vụ hay không.
    public bool HasActiveServingTables(int userId, AppEnum.UserRole role)
    {
        if (userId <= 0) return false;
        using var db = new AppDbContext();
        return QueryUserActiveOrderTables(db, userId, role).Any();
    }

    // Lấy danh sách các bàn đang phục vụ của người dùng hiện tại.
    public IReadOnlyList<ServingTableDto> LoadServingTablesForUser(int userId, AppEnum.UserRole role)
    {
        if (userId <= 0) return Array.Empty<ServingTableDto>();
        using var db = new AppDbContext();

        var rows = QueryUserActiveOrderTables(db, userId, role)
            .AsNoTracking()
            .OrderBy(ot => ot.Table.FloorId)
            .ThenBy(ot => ot.Table.Name)
            .ThenByDescending(ot => ot.Order.CreatedAt)
            .Select(ot => new
            {
                ot.TableId,
                Code = ot.Table.Name,
                ot.Table.FloorId,
                FloorName = ot.Table.Floor.Name,
                ot.OrderId,
                Guests = ot.Order.GuestCount,
                Items = ot.Order.OrderDetails.Sum(d => (int?)d.Quantity) ?? 0,
                Amount = ot.Order.TotalPrice
            })
            .ToList();

        return rows
            .GroupBy(r => r.TableId)
            .Select(g =>
            {
                var first = g.First();
                return new ServingTableDto(
                    first.TableId,
                    first.Code,
                    first.FloorId,
                    first.FloorName,
                    first.OrderId,
                    first.Guests,
                    g.Sum(x => x.Items),
                    g.Sum(x => x.Amount));
            })
            .ToList();
    }

    // Lấy danh sách bàn trống trong quán.
    public IReadOnlyList<FreeTableDto> LoadFreeTables()
    {
        using var db = new AppDbContext();
        return db.Tables
            .AsNoTracking()
            .Where(t => t.Status != AppEnum.TableStatus.Inactive
                && t.Shape != BarShape
                && !db.OrderTables.Any(ot => ot.TableId == t.Id && ot.Order.Status == AppEnum.OrderStatus.Unpaid))
            .OrderBy(t => t.FloorId)
            .ThenBy(t => t.Name)
            .ThenBy(t => t.Id)
            .Select(t => new FreeTableDto(t.Id, t.Name, t.FloorId, t.Floor.Name, t.Capacity))
            .ToList();
    }

    // Chuyển đơn đang phục vụ của người dùng từ bàn nguồn sang bàn trống mới.
    public (bool Success, string Message) TransferTable(int userId, AppEnum.UserRole role, int fromTableId, int toTableId)
    {
        if (userId <= 0)
            return (false, "Vui lòng đăng nhập để chuyển bàn.");
        if (fromTableId == toTableId)
            return (false, "Bàn chuyển đến phải khác bàn hiện tại.");

        using var db = new AppDbContext();
        using var tx = db.Database.BeginTransaction();

        var sourceLinks = db.OrderTables
            .Include(ot => ot.Order)
            .Include(ot => ot.Table)
            .Where(ot => ot.TableId == fromTableId
                && ot.Order.Status == AppEnum.OrderStatus.Unpaid
                && (ot.Order.CustomerId == userId || ot.Order.StaffId == userId))
            .ToList();

        if (sourceLinks.Count == 0)
            return (false, "Bàn nguồn không còn đơn đang phục vụ của bạn. Hãy làm mới danh sách.");

        var destTable = db.Tables.FirstOrDefault(t => t.Id == toTableId && t.Status != AppEnum.TableStatus.Inactive);
        if (destTable == null)
            return (false, "Không tìm thấy bàn chuyển đến hoặc bàn đã ngừng hoạt động.");

        bool destBusy = db.OrderTables.Any(ot => ot.TableId == toTableId && ot.Order.Status == AppEnum.OrderStatus.Unpaid);
        if (destBusy)
            return (false, $"Bàn {destTable.Name} vừa có khách. Vui lòng chọn bàn trống khác.");

        var sourceTable = sourceLinks[0].Table;
        string sourceCode = sourceTable?.Name ?? $"#{fromTableId}";

        foreach (var link in sourceLinks)
        {
            int orderId = link.OrderId;
            var order = link.Order;
            db.OrderTables.Remove(link);

            bool alreadyLinked = db.OrderTables.Local.Any(ot => ot.OrderId == orderId && ot.TableId == toTableId)
                || db.OrderTables.Any(ot => ot.OrderId == orderId && ot.TableId == toTableId);
            if (!alreadyLinked)
            {
                db.OrderTables.Add(new OrderTable
                {
                    OrderId = orderId,
                    TableId = toTableId
                });
            }

            if (order != null)
                order.UpdatedAt = DateTime.Now;
        }

        destTable.Status = AppEnum.TableStatus.Occupied;

        bool sourceHasOtherUnpaid = db.OrderTables.Any(ot =>
            ot.TableId == fromTableId
            && ot.Order.Status == AppEnum.OrderStatus.Unpaid
            && !(ot.Order.CustomerId == userId || ot.Order.StaffId == userId));

        if (sourceTable != null && !sourceHasOtherUnpaid)
            sourceTable.Status = AppEnum.TableStatus.Available;

        db.SaveChanges();
        tx.Commit();

        return (true, $"Đã chuyển đơn từ bàn {sourceCode} sang bàn {destTable.Name} thành công!");
    }
}
