

using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class ProductSize
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string SizeName { get; set; } = null!;

    [Precision(18, 2)]
    public decimal ExtraPrice { get; set; }

    public Product Product { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}