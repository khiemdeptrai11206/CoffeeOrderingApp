using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class DiningTable
{
    public int Id { get; set; }
    public int FloorId { get; set; }
    public string Name { get; set; } = null!;
    public int Capacity { get; set; } = 4;
    public Enum.TableStatus Status { get; set; }
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public string? Shape { get; set; }

    public Floor Floor { get; set; } = null!;
    public ICollection<OrderTable> OrderTables { get; set; } = new List<OrderTable>();
}
