using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class OrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int? ProductSizeId { get; set; }   // trỏ tới bảng Size, null nếu sản phẩm không có size
    public int Quantity { get; set; }

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }    // lưu giá tại thời điểm bán

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ProductSize? ProductSize { get; set; }
    public ICollection<OrderDetailTopping> Toppings { get; set; } = new List<OrderDetailTopping>();
}