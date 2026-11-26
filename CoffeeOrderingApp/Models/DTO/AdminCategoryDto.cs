namespace CoffeeOrderingApp.Models.DTO;

public sealed record AdminCategoryItemDto(
    int Id,
    string Code,
    string Name,
    int SortOrder,
    int ProductCount,
    DateTime CreatedAt);

public sealed record AdminCategorySaveRequestDto(
    int? Id,
    string Name,
    int SortOrder);
