namespace CoffeeOrderingApp.Models.DTO;

public sealed record InventoryCategoryDto(int? Id, string Name);

// Các trường kho chưa tồn tại trong schema nên để null, không giả định bằng 0.
public sealed record InventoryItemDto(string Code, string Name, int CategoryId, decimal SalePrice,
    string? Unit = null, decimal? PurchasePrice = null, int? Stock = null, int? MinimumStock = null);

public sealed record InventoryDto(IReadOnlyList<InventoryItemDto> Items,
    IReadOnlyList<InventoryCategoryDto> Categories);
