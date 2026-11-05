using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class PointTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? OrderId { get; set; }          // điều chỉnh thủ công thì không có order
    public int Points { get; set; }            // dương: cộng, âm: trừ
    public Enum.PointTransactionType TransactionType { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Order? Order { get; set; }
}