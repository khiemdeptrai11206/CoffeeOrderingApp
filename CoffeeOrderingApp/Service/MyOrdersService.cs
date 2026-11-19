using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class MyOrdersService
{
    public async Task<MyOrdersDto> LoadAsync(int userId, AppEnum.UserRole role,
        MyOrdersPeriod period, string search, DateTime now, CancellationToken cancellationToken = default)
    {
        if (userId <= 0) throw new ArgumentOutOfRangeException(nameof(userId));
        using var db = new AppDbContext();
        IQueryable<Order> owned = role switch
        {
            AppEnum.UserRole.Customer => db.Orders.Where(o => o.CustomerId == userId),
            AppEnum.UserRole.Staff or AppEnum.UserRole.Manager => db.Orders.Where(o => o.StaffId == userId),
            _ => throw new ArgumentOutOfRangeException(nameof(role))
        };

        var active = await owned.AsNoTracking()
            .Where(o => o.Status == AppEnum.OrderStatus.Unpaid)
            .Include(o => o.OrderTables).ThenInclude(t => t.Table)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Include(o => o.OrderDetails).ThenInclude(d => d.ProductSize)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Toppings)
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            .AsSplitQuery().ToListAsync(cancellationToken);

        var historyQuery = owned.AsNoTracking().Where(o => o.Status == AppEnum.OrderStatus.Paid);
        DateTime? start = period switch
        {
            MyOrdersPeriod.All => null,
            MyOrdersPeriod.Today => now.Date,
            MyOrdersPeriod.LastSevenDays => now.Date.AddDays(-6),
            MyOrdersPeriod.ThisMonth => new DateTime(now.Year, now.Month, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(period))
        };
        // Chưa có PaidAt: lọc lịch sử theo ngày tạo đơn, giống dashboard hiện tại.
        if (start.HasValue)
        {
            DateTime from = start.Value;
            DateTime until = now.Date.AddDays(1);
            historyQuery = historyQuery.Where(o => o.CreatedAt >= from && o.CreatedAt < until);
        }
        var paid = await historyQuery.Include(o => o.OrderTables).ThenInclude(t => t.Table)
            .OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            .AsSplitQuery().ToListAsync(cancellationToken);

        string keyword = (search ?? string.Empty).Trim();
        // Tìm sau khi ánh xạ để hỗ trợ mã hiển thị #MM-0001 và tên bàn tiếng Việt.
        var history = paid.Select(ToHeader)
            .Where(o => keyword.Length == 0
                || o.Code.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
                || o.Tables.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
            .ToList();
        var activeOrders = active.Select(o => new MyActiveOrderDto(ToHeader(o),
            o.OrderDetails.OrderBy(d => d.Id).Select(d => new MyOrderItemDto(
                d.Product.Name + (d.ProductSize == null ? "" : $" ({d.ProductSize.SizeName})"),
                d.Quantity,
                d.UnitPrice * d.Quantity + d.Toppings.Sum(t => t.Price * t.Quantity)))
                .ToList())).ToList();
        return new MyOrdersDto(activeOrders, history);
    }

    private static MyOrderHeaderDto ToHeader(Order order)
    {
        string tables = string.Join(", ", order.OrderTables.OrderBy(t => t.TableId).Select(t => t.Table.Name));
        if (tables.Length == 0)
            tables = order.OrderType == AppEnum.OrderType.TakeAway ? "Mang đi" : "Chưa gán bàn";
        return new MyOrderHeaderDto(order.Id, order.CreatedAt, tables, order.TotalPrice, order.PaymentMethod);
    }

    public async Task<(bool Success, string Message)> CheckoutOrderAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var order = await db.Orders
            .Include(o => o.OrderTables)
                .ThenInclude(ot => ot.Table)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order == null)
        {
            return (false, "Không tìm thấy đơn hàng cần thanh toán.");
        }

        if (order.Status == AppEnum.OrderStatus.Paid)
        {
            return (false, "Đơn hàng này đã được thanh toán trước đó.");
        }

        order.Status = AppEnum.OrderStatus.Paid;
        order.PaymentMethod ??= AppEnum.PaymentMethod.Cash;
        order.UpdatedAt = DateTime.Now;

        foreach (var ot in order.OrderTables)
        {
            if (ot.Table != null)
            {
                bool hasOtherUnpaid = await db.OrderTables.AnyAsync(
                    other => other.TableId == ot.TableId
                          && other.OrderId != order.Id
                          && other.Order.Status == AppEnum.OrderStatus.Unpaid,
                    cancellationToken);

                if (!hasOtherUnpaid)
                {
                    ot.Table.Status = AppEnum.TableStatus.Available;
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return (true, "Thanh toán thành công!");
    }
}
