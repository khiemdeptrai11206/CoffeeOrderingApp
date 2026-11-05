namespace AppQuanLyQuanCaPhe.Models.Entities;

public class OrderTable
{
    public int OrderId { get; set; }
    public int TableId { get; set; }

    public Order Order { get; set; } = null!;
    public DiningTable Table { get; set; } = null!;
}