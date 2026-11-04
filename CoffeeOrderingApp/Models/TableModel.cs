namespace CoffeeOrderingApp.Models;
// Trạng thái trực tiếp của bàn trong quán.
public enum TableStatus
{
    Available,  // Bàn trống
    Occupied,   // Đang có khách / Chưa thanh toán
    Reserved,   // Đã đặt trước
    Cleaning    // Đang dọn dẹp
}
public class TableModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Floor { get; set; } = "Tầng 1";
    public int Seats { get; set; } = 4;
    public TableStatus Status { get; set; } = TableStatus.Available;
    public int GuestCount { get; set; } = 0;
    public decimal TotalAmount { get; set; } = 0m;
    public DateTime? OccupiedAt { get; set; }
    public string? CurrentOrderId { get; set; }
    #region Computed Properties (Thuộc tính hỗ trợ tính toán)
    public bool IsOccupied => Status == TableStatus.Occupied;
    public int MinutesOccupied
    {
        get
        {
            if (!OccupiedAt.HasValue) return 0;
            var minutes = (int)(DateTime.Now - OccupiedAt.Value).TotalMinutes;
            return minutes > 0 ? minutes : 0;
        }
    }

    #endregion

    #region Constructors

    public TableModel()
    {
    }
    
    public TableModel(string id, int seats, TableStatus status = TableStatus.Available, decimal totalAmount = 0m, string floor = "Tầng 1")
    {
        Id = id;
        Name = $"Bàn {id}";
        Seats = seats;
        Status = status;
        TotalAmount = totalAmount;
        Floor = floor;

        if (status == TableStatus.Occupied)
        {
            OccupiedAt = DateTime.Now.AddMinutes(-15); // Giả lập thời gian khách đã ngồi
        }
    }
    public TableModel(string id, int seats, bool isOccupied, decimal totalAmount = 0m, string floor = "Tầng 1")
        : this(id, seats, isOccupied ? TableStatus.Occupied : TableStatus.Available, totalAmount, floor)
    {
    }

    #endregion
}