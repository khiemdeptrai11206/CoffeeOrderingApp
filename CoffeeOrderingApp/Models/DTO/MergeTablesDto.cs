namespace CoffeeOrderingApp.Models.DTO;

// Bàn trống có thể ghép cho nhóm đông.
public sealed record MergeTableDto(int TableId, string Code, int FloorId, string FloorName, int Capacity);

public sealed record MergePreviewDto(IReadOnlyList<string> TableCodes, string MainTable, int Capacity);
