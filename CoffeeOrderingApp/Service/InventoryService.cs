using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class InventoryService
{
    public async Task<InventoryDto> LoadAsync(CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var categories = await db.Categories.AsNoTracking()
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new InventoryCategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);
        var products = await db.Products.AsNoTracking()
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.Category.SortOrder).ThenBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new { p.Id, p.Name, p.CategoryId, p.Price })
            .ToListAsync(cancellationToken);
        var toppings = await db.Toppings.AsNoTracking()
            .OrderBy(t => t.Name).ThenBy(t => t.Id)
            .Select(t => new { t.Id, t.Name, t.Price })
            .ToListAsync(cancellationToken);

        // SP/TP là mã hiển thị theo ID, không phải mã hàng được lưu trong database.
        // Topping thuộc nhóm riêng (-1), không trộn với ID danh mục sản phẩm.
        var items = products.Select(p => new InventoryItemDto($"SP-{p.Id:D4}", p.Name, p.CategoryId, p.Price))
            .Concat(toppings.Select(t => new InventoryItemDto($"TP-{t.Id:D4}", t.Name, -1, t.Price)))
            .ToList();
        categories.Add(new InventoryCategoryDto(-1, "Topping"));
        return new InventoryDto(items, categories);
    }
}
