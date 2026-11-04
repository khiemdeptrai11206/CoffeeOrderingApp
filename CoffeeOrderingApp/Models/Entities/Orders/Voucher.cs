using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class Voucher
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;

    [Precision(18, 2)]
    public decimal DiscountValue { get; set; }   // số tiền được giảm

    [Precision(18, 2)]
    public decimal MinOrderValue { get; set; }

    [Precision(18, 2)]
    public decimal MaxDiscount { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime ExpiredDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}