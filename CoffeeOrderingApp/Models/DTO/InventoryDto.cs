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
    int? Stock = null,
    int? MinimumStock = null,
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
    int Stock,
    int MinimumStock,
    bool IsAvailable,
    string? Description = null,
    string? Image = null);

public sealed record StockAlertItemDto(
    int EntityId,
    bool IsTopping,
    string Code,
    string Name,
    string Unit,
    int CurrentStock,
    int MinimumStock,
    int ReorderQuantity,
    string StatusText);

public sealed record RestockItemRequestDto(
    int EntityId,
    bool IsTopping,
    int AddedQuantity);

public sealed record InventoryDto(
    IReadOnlyList<InventoryItemDto> Items,
    IReadOnlyList<InventoryCategoryDto> Categories,
    int TotalStock = 0,
    int LowStockCount = 0);
