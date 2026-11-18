using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public class TableService
{
    private const string BarShape = "pha chế";

    public List<FloorDto> GetAllFloors()
    {
        using var db = new AppDbContext();
        return db.Floors
            .AsNoTracking()
            .OrderBy(f => f.Id)
            .Select(f => new FloorDto
            {
                Id = f.Id,
                Name = f.Name,
                TableCount = f.Tables.Count(t => t.Shape != BarShape)
            })
            .ToList();
    }

    public List<TableDto> GetTableByFLoor(int floorId)
    {
        using var db = new AppDbContext();
        var tables = db.Tables.Where(t => t.FloorId == floorId)
            .OrderBy(t => t.Name)
            .ToList();

        var openOrders = db.OrderTables.Where(ot => ot.Order.Status == Enum.OrderStatus.Unpaid)
            .Select(ot => new { ot.TableId, ot.Order.GuestCount, ot.Order.CreatedAt })
            .ToList();
        return tables.Select(t =>
        {
            var order = openOrders.FirstOrDefault(o => o.TableId == t.Id);
            return new TableDto
            {
                Id = t.Id,
                Name = t.Name,
                FloorId = t.FloorId,
                Capacity = t.Capacity,
                Shape = t.Shape ?? "",
                PositionX = t.PositionX,
                PositionY = t.PositionY,
                IsOccupied = order != null,
                GuestCount = order?.GuestCount ?? 0,
                MinutesOccupied = order == null ? 0 : (int)(DateTime.Now - order.CreatedAt).TotalMinutes
            };
        }).ToList();
    }
    
    public (bool Success, string Message) OpenTable(int tableId, int guestCount, string? note)
    {
        var staff = UserSession.CurrentUser;
        if (staff == null) return (false, "Chưa đăng nhập.");
        if (guestCount < 1) return (false, "Số khách phải từ 1 trở lên.");
        using var db = new AppDbContext();
        var table = db.Tables.FirstOrDefault(t => t.Id == tableId);
        if (table == null) return (false, "Không tìm thấy bàn.");
        bool busy = db.OrderTables.Any(ot => ot.TableId == tableId
                                             && ot.Order.Status == Enum.OrderStatus.Unpaid);
        if (busy) return (false, "Bàn đang có khách.");
        var order = new Order
        {
            StaffId = staff.Id,
            GuestCount = guestCount,
            Note = note,
            OrderType = Enum.OrderType.DineIn,
            Status = Enum.OrderStatus.Unpaid,
            CreatedAt = DateTime.Now
        };
        order.OrderTables.Add(new OrderTable { Table = table });
        table.Status = Enum.TableStatus.Occupied;
        db.Orders.Add(order);
        db.SaveChanges();
        return (true, "Mở bàn thành công.");
    }
}