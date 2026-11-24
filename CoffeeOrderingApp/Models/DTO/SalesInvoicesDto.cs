using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Models.DTO;

public enum SalesInvoicePeriod { Today, Yesterday, LastSevenDays, ThisMonth }

public sealed record SalesInvoicesFilter(string Search, AppEnum.PaymentMethod? Payment,
    AppEnum.OrderStatus? Status, SalesInvoicePeriod Period);

public sealed record SalesInvoiceRowDto(int OrderId, DateTime CreatedAt, string Customer,
    string Channel, string Cashier, AppEnum.PaymentMethod? Payment, decimal Total, AppEnum.OrderStatus Status)
{
    // Mã tra cứu được tạo từ ngày và ID đơn, không phải số hóa đơn thuế.
    public string Code => $"HD-{CreatedAt:yyyyMMdd}-{OrderId:D6}";
    public string PaymentText => Payment switch
    {
        AppEnum.PaymentMethod.Cash => "Tiền mặt",
        AppEnum.PaymentMethod.BankTransfer => "Chuyển khoản",
        AppEnum.PaymentMethod.Card => "Thẻ",
        _ => "—"
    };
    public string StatusText => Status == AppEnum.OrderStatus.Paid ? "Đã thanh toán" : "Đã hủy";
}

public sealed record SalesInvoicesReportDto(DateTime Start, DateTime EndExclusive, DateTime UpdatedAt,
    IReadOnlyList<SalesInvoiceRowDto> Items);

public sealed record SalesInvoicesPageDto(IReadOnlyList<SalesInvoiceRowDto> Items, int TotalCount,
    int Page, int PageCount, decimal Revenue, int PaidCount, decimal Average, int CancelledCount,
    DateTime UpdatedAt, int PageSize = 20);

public sealed record SalesInvoiceLineDto(string Product, string Options, int Quantity, decimal UnitPrice, decimal Total);

public sealed record SalesInvoiceDetailDto(SalesInvoiceRowDto Invoice, int GuestCount, string Note,
    decimal Subtotal, decimal Discount, IReadOnlyList<SalesInvoiceLineDto> Lines);
