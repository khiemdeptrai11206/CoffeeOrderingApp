using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

// Chỉ đọc dữ liệu. Đơn gộp được tạo ở bước lưu đơn (OrderService.SaveOrderDetails) như luồng Mở bàn.
public sealed class MergeTablesService
{
    private const string BarShape = "pha chế";

    public IReadOnlyList<MergeTableDto> LoadFreeTables()
    {
        using var db = new AppDbContext();
        // Bàn trống = không thuộc đơn Unpaid nào, giống TableService.
        return db.Tables.AsNoTracking()
            .Where(t => t.Status != AppEnum.TableStatus.Inactive
                && t.Shape != BarShape
                && !db.OrderTables.Any(ot => ot.TableId == t.Id && ot.Order.Status == AppEnum.OrderStatus.Unpaid))
            .OrderBy(t => t.FloorId).ThenBy(t => t.Name).ThenBy(t => t.Id)
            .Select(t => new MergeTableDto(t.Id, t.Name, t.FloorId, t.Floor.Name, t.Capacity))
            .ToList();
    }

    // Kiểm tra lại ngay trước khi gộp: các bàn phải còn trống và còn hoạt động.
    public (bool Success, string Message) CheckTablesFree(IReadOnlyList<int> tableIds)
    {
        var ids = tableIds.Distinct().ToList();
        if (ids.Count < 2) return (false, "Chọn ít nhất 2 bàn để gộp.");
        using var db = new AppDbContext();
        var tables = db.Tables.AsNoTracking().Where(t => ids.Contains(t.Id)).ToList();
        if (tables.Count != ids.Count || tables.Any(t => t.Status == AppEnum.TableStatus.Inactive))
            return (false, "Có bàn không còn tồn tại hoặc ngừng hoạt động. Hãy làm mới danh sách.");
        var busy = db.OrderTables.AsNoTracking()
            .Where(ot => ids.Contains(ot.TableId) && ot.Order.Status == AppEnum.OrderStatus.Unpaid)
            .Select(ot => ot.Table.Name).Distinct().ToList();
        return busy.Count > 0
            ? (false, "Bàn " + string.Join(", ", busy) + " vừa có khách. Hãy làm mới danh sách.")
            : (true, "");
    }
}
