using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;   // lưu hash, không lưu mật khẩu thô
    public string? Phone { get; set; }
    public Enum.UserRole Role { get; set; }
    public Enum.UserStatus Status { get; set; }
    public int Points { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Order> StaffOrders { get; set; } = new List<Order>();
    public ICollection<Order> CustomerOrders { get; set; } = new List<Order>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
}