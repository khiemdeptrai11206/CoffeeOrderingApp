namespace CoffeeOrderingApp.Models.DTO;

public class TableDto
{
    public int Id { get; set; }           
    public string Name { get; set; } = "";   
    public int Capacity { get; set; }
    public string Shape { get; set; } = "";
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public bool IsOccupied { get; set; }
    public int FloorId { get; set; }
    public int GuestCount { get; set; }     
    public int MinutesOccupied { get; set; } 
    public string? Note { get; set; }

    // Đơn gộp nhiều bàn: Id = bàn chính, GroupTableIds = tất cả bàn của đơn (rỗng = đơn 1 bàn).
    public List<int> GroupTableIds { get; set; } = new();
}