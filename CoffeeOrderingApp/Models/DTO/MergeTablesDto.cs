namespace CoffeeOrderingApp.Models.DTO;

public sealed record MergeOrderDto(int OrderId, int Guests, int Items, decimal Amount);

public sealed record MergeTableDto(int TableId, string Code, string FloorName,
    IReadOnlyList<MergeOrderDto> Orders)
{
    public int Guests => Orders.Sum(o => o.Guests);
    public decimal Amount => Orders.Sum(o => o.Amount);
}

public sealed record MergePreviewDto(IReadOnlyList<string> TableCodes, string MainTable,
    int Guests, int Items, decimal Amount, bool HasSharedOrders);
