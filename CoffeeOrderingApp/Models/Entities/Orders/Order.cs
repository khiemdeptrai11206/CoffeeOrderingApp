using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class Order
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public int? CustomerId { get; set; }     // khách vãng lai thì null
    public int GuestCount { get; set; }
    public int? VoucherId { get; set; }
    public string? Note { get; set; }
    public Enum.OrderType OrderType { get; set; }

    [Precision(18, 2)]
    public decimal Subtotal { get; set; }

    [Precision(18, 2)]
    public decimal DiscountAmount { get; set; }

    [Precision(18, 2)]
    public decimal TotalPrice { get; set; }

    public Enum.PaymentMethod? PaymentMethod { get; set; }   // chưa thanh toán thì null
    public Enum.OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public User Staff { get; set; } = null!;
    public User? Customer { get; set; }
    public Voucher? Voucher { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public ICollection<DiningTable> OrderTables { get; set; } = new List<DiningTable>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
}