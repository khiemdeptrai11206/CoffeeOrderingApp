using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Models.DTO;

public sealed record AdminInvoiceItemDto(
    string ProductName,
    string? SizeName,
    string ToppingsSummary,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

public sealed record AdminInvoiceRowDto(
    int OrderId,
    string Code,
    DateTime CreatedAt,
    string TablesOrType,
    string CustomerName,
    string StaffName,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalPrice,
    AppEnum.PaymentMethod? PaymentMethod,
    string PaymentMethodText,
    AppEnum.OrderStatus Status,
    string StatusText,
    string? VoucherCode,
    string? Note,
    IReadOnlyList<AdminInvoiceItemDto> Items);

public sealed record AdminInvoicesDto(
    IReadOnlyList<AdminInvoiceRowDto> Invoices,
    int TotalOrders,
    decimal PaidRevenue,
    int UnpaidCount,
    int CancelledCount);
