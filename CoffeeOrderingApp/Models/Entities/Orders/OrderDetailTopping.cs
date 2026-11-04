using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class OrderDetailTopping
{
    public int Id { get; set; }
    public int OrderDetailId { get; set; }
    public int ToppingId { get; set; }
    public int Quantity { get; set; }

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public OrderDetail OrderDetail { get; set; } = null!;
    public Topping Topping { get; set; } = null!;
}