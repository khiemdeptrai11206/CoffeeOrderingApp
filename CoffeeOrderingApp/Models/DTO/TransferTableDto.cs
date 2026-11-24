namespace CoffeeOrderingApp.Models.DTO;

// Bàn đang được phục vụ thuộc về người dùng hiện tại.
public sealed record ServingTableDto(
    int TableId,
    string Code,
    int FloorId,
    string FloorName,
    int OrderId,
    int Guests,
    int Items,
    decimal Amount);

// Bàn trống trong quán có thể chọn làm bàn chuyển đến.
public sealed record FreeTableDto(
    int TableId,
    string Code,
    int FloorId,
    string FloorName,
    int Capacity);
