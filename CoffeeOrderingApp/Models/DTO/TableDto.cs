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
}