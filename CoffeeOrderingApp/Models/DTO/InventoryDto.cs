namespace CoffeeOrderingApp.Models.DTO;

public sealed record InventoryCategoryDto(int? Id, string Name);

public sealed record InventoryItemDto(
    int EntityId,
    bool IsTopping,
    string Code,
    string Name,
    int CategoryId,
    string CategoryName,
    decimal SalePrice,
    string? Unit = null,
    decimal? PurchasePrice = null,
    bool IsAvailable = true,
    string? Description = null,
    string? Image = null);

public sealed record InventorySaveRequestDto(
    int? EntityId,
    bool IsTopping,
    int CategoryId,
    string Name,
    string Unit,
    decimal PurchasePrice,
    decimal SalePrice,
    bool IsAvailable,
    string? Description = null,
    string? Image = null);

public sealed record InventoryDto(
    IReadOnlyList<InventoryItemDto> Items,
    IReadOnlyList<InventoryCategoryDto> Categories);
