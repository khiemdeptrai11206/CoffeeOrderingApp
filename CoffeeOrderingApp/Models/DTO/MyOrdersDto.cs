using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Models.DTO;

public enum MyOrdersPeriod { All, Today, LastSevenDays, ThisMonth }

public sealed record MyOrderHeaderDto(int Id, DateTime CreatedAt, string Tables,
    decimal Total, AppEnum.PaymentMethod? PaymentMethod)
{
    // Schema chưa có mã hóa đơn riêng: mã hiển thị được tạo từ khóa chính.
    public string Code => $"#MM-{Id:D4}";
    public override string ToString() => $"{Code} · {Tables}";
}

public sealed record MyOrderItemDto(string Name, int Quantity, decimal Total);

public sealed record MyActiveOrderDto(MyOrderHeaderDto Header, IReadOnlyList<MyOrderItemDto> Items);

public sealed record CheckoutMemberDto(int Id, string Name);

public sealed record CheckoutRequestDto(int OrderId, decimal ExpectedTotal,
    AppEnum.PaymentMethod Method, decimal? CashReceived, int? MemberId);

public sealed record MyOrdersDto(IReadOnlyList<MyActiveOrderDto> ActiveOrders,
    IReadOnlyList<MyOrderHeaderDto> History);
