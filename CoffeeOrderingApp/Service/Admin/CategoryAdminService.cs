using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class CategoryAdminService
{
    public async Task<IReadOnlyList<AdminCategoryItemDto>> LoadAsync(CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var raw = await db.Categories.AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.SortOrder,
                ProductCount = c.Products.Count(p => !p.IsDeleted),
                c.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return raw
            .Select(c => new AdminCategoryItemDto(
                c.Id,
                $"DM-{c.Id:D3}",
                c.Name,
                c.SortOrder,
                c.ProductCount,
                c.CreatedAt))
            .ToList();
    }

    public async Task<(bool Success, string Message)> AddAsync(
        AdminCategorySaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        string name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
            return (false, "Vui lòng nhập tên danh mục.");

        using var db = new AppDbContext();
        var activeCategories = await db.Categories
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);

        if (activeCategories.Any(c => string.Equals(c.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
            return (false, $"Danh mục \"{name}\" đã tồn tại.");

        int sortOrder = request.SortOrder > 0
            ? request.SortOrder
            : (activeCategories.Count > 0 ? activeCategories.Max(c => c.SortOrder) + 1 : 1);

        var category = new Category
        {
            Name = name,
            SortOrder = sortOrder,
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã thêm danh mục \"{name}\" mới.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(
        AdminCategorySaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id is not int id || id <= 0)
            return (false, "Không xác định được danh mục cần sửa.");

        string name = (request.Name ?? string.Empty).Trim();
        if (name.Length == 0)
            return (false, "Vui lòng nhập tên danh mục.");

        using var db = new AppDbContext();
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.IsActive, cancellationToken);
        if (category == null)
            return (false, "Không tìm thấy danh mục cần cập nhật.");

        var others = await db.Categories
            .Where(c => c.IsActive && c.Id != id)
            .ToListAsync(cancellationToken);

        if (others.Any(c => string.Equals(c.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
            return (false, $"Danh mục \"{name}\" đã tồn tại.");

        category.Name = name;
        category.SortOrder = Math.Max(1, request.SortOrder);
        category.UpdatedAt = DateTime.Now;

        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã cập nhật danh mục \"{name}\".");
    }

    public async Task<(bool Success, string Message)> SoftDeleteAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var category = await db.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.IsActive, cancellationToken);

        if (category == null)
            return (false, "Không tìm thấy danh mục cần xóa.");

        var now = DateTime.Now;
        category.IsActive = false;
        category.UpdatedAt = now;

        foreach (var product in category.Products.Where(p => !p.IsDeleted))
        {
            product.IsDeleted = true;
            product.IsAvailable = false;
            product.UpdatedAt = now;
        }

        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã xóa danh mục \"{category.Name}\".");
    }
}
