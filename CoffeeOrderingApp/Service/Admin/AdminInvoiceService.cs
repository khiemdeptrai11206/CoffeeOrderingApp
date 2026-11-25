using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class AdminInvoiceService
{
    public async Task<AdminInvoicesDto> LoadAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        IQueryable<Order> query = db.Orders.AsNoTracking();

        if (fromDate.HasValue)
        {
            DateTime start = fromDate.Value.Date;
            query = query.Where(o => o.CreatedAt >= start);
        }

        if (toDate.HasValue)
        {
            DateTime endExclusive = toDate.Value.Date.AddDays(1);
            query = query.Where(o => o.CreatedAt < endExclusive);
        }

        var orders = await query
            .Include(o => o.Staff)
            .Include(o => o.Customer)
            .Include(o => o.Voucher)
            .Include(o => o.OrderTables).ThenInclude(ot => ot.Table)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
            .Include(o => o.OrderDetails).ThenInclude(d => d.ProductSize)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Toppings).ThenInclude(t => t.Topping)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var rows = orders.Select(MapOrder).ToList();
        decimal paidRevenue = rows.Where(r => r.Status == AppEnum.OrderStatus.Paid).Sum(r => r.TotalPrice);
        int unpaidCount = rows.Count(r => r.Status == AppEnum.OrderStatus.Unpaid);
        int cancelledCount = rows.Count(r => r.Status == AppEnum.OrderStatus.Cancelled);

        return new AdminInvoicesDto(rows, rows.Count, paidRevenue, unpaidCount, cancelledCount);
    }

    public async Task<(bool Success, string Message)> MarkPaidAsync(
        int orderId,
        AppEnum.PaymentMethod paymentMethod,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

        var order = await db.Orders
            .Include(o => o.OrderTables).ThenInclude(ot => ot.Table)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order == null)
            return (false, "Không tìm thấy hóa đơn.");
        if (order.Status != AppEnum.OrderStatus.Unpaid)
            return (false, "Chỉ có thể xác nhận thanh toán cho hóa đơn đang chờ thanh toán.");

        order.Status = AppEnum.OrderStatus.Paid;
        order.PaymentMethod = paymentMethod;
        order.UpdatedAt = DateTime.Now;

        ReleaseTablesIfFree(db, order);

        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return (true, $"Đã xác nhận thanh toán hóa đơn #HD-{order.Id:D4}.");
    }

    public async Task<(bool Success, string Message)> CancelOrderAsync(
        int orderId,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);

        var order = await db.Orders
            .Include(o => o.OrderTables).ThenInclude(ot => ot.Table)
            .Include(o => o.OrderDetails).ThenInclude(d => d.Toppings)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order == null)
            return (false, "Không tìm thấy hóa đơn cần hủy.");
        if (order.Status != AppEnum.OrderStatus.Unpaid)
            return (false, "Chỉ có thể hủy hóa đơn chưa thanh toán.");

        // Hoàn lại tồn kho sản phẩm và topping khi hủy đơn chưa thanh toán.
        var productQty = order.OrderDetails
            .GroupBy(d => d.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
        if (productQty.Count > 0)
        {
            var products = await db.Products
                .Where(p => productQty.Keys.Contains(p.Id))
                .ToListAsync(cancellationToken);
            foreach (var p in products)
                p.Stock += productQty[p.Id];
        }

        var toppingQty = order.OrderDetails
            .SelectMany(d => d.Toppings)
            .GroupBy(t => t.ToppingId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
        if (toppingQty.Count > 0)
        {
            var toppings = await db.Toppings
                .Where(t => toppingQty.Keys.Contains(t.Id))
                .ToListAsync(cancellationToken);
            foreach (var t in toppings)
                t.Stock += toppingQty[t.Id];
        }

        order.Status = AppEnum.OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.Now;

        ReleaseTablesIfFree(db, order);

        await db.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);
        return (true, $"Đã hủy hóa đơn #HD-{order.Id:D4} và giải phóng bàn.");
    }

    private static void ReleaseTablesIfFree(AppDbContext db, Order order)
    {
        foreach (var ot in order.OrderTables)
        {
            if (ot.Table == null) continue;
            bool hasOtherUnpaid = db.OrderTables.Any(other =>
                other.TableId == ot.TableId &&
                other.OrderId != order.Id &&
                other.Order.Status == AppEnum.OrderStatus.Unpaid);

            if (!hasOtherUnpaid)
                ot.Table.Status = AppEnum.TableStatus.Available;
        }
    }

    private static AdminInvoiceRowDto MapOrder(Order o)
    {
        string tables = string.Join(", ", o.OrderTables
            .Where(ot => ot.Table != null)
            .OrderBy(ot => ot.TableId)
            .Select(ot => ot.Table.Name));
        if (string.IsNullOrWhiteSpace(tables))
            tables = o.OrderType == AppEnum.OrderType.TakeAway ? "Mang đi" : "Chưa gán bàn";

        string paymentText = o.PaymentMethod switch
        {
            AppEnum.PaymentMethod.Cash => "Tiền mặt",
            AppEnum.PaymentMethod.BankTransfer => "Chuyển khoản",
            AppEnum.PaymentMethod.Card => "Thẻ",
            _ => "—"
        };

        string statusText = o.Status switch
        {
            AppEnum.OrderStatus.Paid => "Đã thanh toán",
            AppEnum.OrderStatus.Unpaid => "Chưa thanh toán",
            AppEnum.OrderStatus.Cancelled => "Đã hủy",
            _ => o.Status.ToString()
        };

        var items = o.OrderDetails
            .OrderBy(d => d.Id)
            .Select(d =>
            {
                string toppingsSummary = d.Toppings.Count == 0
                    ? "—"
                    : string.Join(", ", d.Toppings.Select(t =>
                        t.Quantity > 1 ? $"{t.Topping?.Name ?? "Topping"} x{t.Quantity}" : (t.Topping?.Name ?? "Topping")));
                decimal toppingTotal = d.Toppings.Sum(t => t.Price * t.Quantity);
                decimal lineTotal = d.UnitPrice * d.Quantity + toppingTotal;
                return new AdminInvoiceItemDto(
                    d.Product?.Name ?? $"Món #{d.ProductId}",
                    d.ProductSize?.SizeName,
                    toppingsSummary,
                    d.Quantity,
                    d.UnitPrice,
                    lineTotal);
            })
            .ToList();

        return new AdminInvoiceRowDto(
            o.Id,
            $"#HD-{o.Id:D4}",
            o.CreatedAt,
            tables,
            o.Customer?.Name ?? "Khách vãng lai",
            o.Staff?.Name ?? $"NV #{o.StaffId}",
            o.Subtotal,
            o.DiscountAmount,
            o.TotalPrice,
            o.PaymentMethod,
            paymentText,
            o.Status,
            statusText,
            o.Voucher?.Code,
            o.Note,
            items);
    }
}
