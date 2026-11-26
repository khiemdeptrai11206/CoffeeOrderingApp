using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Service;

public sealed class InventoryService
{
    public const int ToppingCategoryId = -1;

    public async Task<InventoryDto> LoadAsync(CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        var categories = await db.Categories.AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new InventoryCategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);

        var products = await db.Products.AsNoTracking()
            .Where(p => !p.IsDeleted && p.Category.IsActive)
            .OrderBy(p => p.Category.SortOrder).ThenBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.CategoryId,
                CategoryName = p.Category.Name,
                p.Price,
                p.Unit,
                p.PurchasePrice,
                p.IsAvailable,
                p.Description,
                p.Image
            })
            .ToListAsync(cancellationToken);

        var toppings = await db.Toppings.AsNoTracking()
            .Where(t => !t.IsDeleted)
            .OrderBy(t => t.Name).ThenBy(t => t.Id)
            .Select(t => new
            {
                t.Id,
                t.Name,
                t.Price,
                t.Unit,
                t.PurchasePrice,
                t.IsAvailable
            })
            .ToListAsync(cancellationToken);

        var items = products.Select(p => new InventoryItemDto(
                p.Id,
                false,
                $"SP-{p.Id:D4}",
                p.Name,
                p.CategoryId,
                p.CategoryName,
                p.Price,
                string.IsNullOrWhiteSpace(p.Unit) ? "Ly" : p.Unit,
                p.PurchasePrice,
                p.IsAvailable,
                p.Description,
                p.Image))
            .Concat(toppings.Select(t => new InventoryItemDto(
                t.Id,
                true,
                $"TP-{t.Id:D4}",
                t.Name,
                ToppingCategoryId,
                "Topping",
                t.Price,
                string.IsNullOrWhiteSpace(t.Unit) ? "Phần" : t.Unit,
                t.PurchasePrice,
                t.IsAvailable)))
            .ToList();

        categories.Add(new InventoryCategoryDto(ToppingCategoryId, "Topping"));
        return new InventoryDto(items, categories);
    }

    public async Task<(bool Success, string Message)> AddAsync(
        InventorySaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = ValidateRequest(request);
        if (!validation.Valid) return (false, validation.Error);

        string name = request.Name.Trim();
        string unit = request.Unit.Trim();
        using var db = new AppDbContext();
        var now = DateTime.Now;

        if (request.IsTopping)
        {
            var existing = await db.Toppings.Where(t => !t.IsDeleted).ToListAsync(cancellationToken);
            if (existing.Any(t => string.Equals(t.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
                return (false, $"Topping \"{name}\" đã tồn tại.");

            db.Toppings.Add(new Topping
            {
                Name = name,
                Unit = unit,
                PurchasePrice = request.PurchasePrice,
                Price = request.SalePrice,
                IsAvailable = true,
                IsDeleted = false
            });
            await db.SaveChangesAsync(cancellationToken);
            return (true, $"Đã thêm topping \"{name}\" mới.");
        }

        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (category == null)
            return (false, "Vui lòng chọn danh mục sản phẩm hợp lệ.");

        var existingProducts = await db.Products.Where(p => !p.IsDeleted).ToListAsync(cancellationToken);
        if (existingProducts.Any(p => string.Equals(p.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
            return (false, $"Sản phẩm \"{name}\" đã tồn tại.");

        var product = new Product
        {
            CategoryId = category.Id,
            Name = name,
            Unit = unit,
            PurchasePrice = request.PurchasePrice,
            Price = request.SalePrice,
            Image = request.Image,
            IsAvailable = true,
            Point = Math.Max(1, (int)(request.SalePrice / 10000m)),
            CreatedAt = now,
            IsDeleted = false
        };
        db.Products.Add(product);

        if (!string.Equals(category.Name, "Bánh", StringComparison.CurrentCultureIgnoreCase))
        {
            db.ProductSizes.AddRange(
                new ProductSize { Product = product, SizeName = "S", ExtraPrice = 0 },
                new ProductSize { Product = product, SizeName = "M", ExtraPrice = 5000 },
                new ProductSize { Product = product, SizeName = "L", ExtraPrice = 10000 });
        }

        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã thêm món \"{name}\" mới.");
    }

    public async Task<(bool Success, string Message)> UpdateAsync(
        InventorySaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.EntityId is not int id || id <= 0)
            return (false, "Không xác định được mặt hàng cần sửa.");

        var validation = ValidateRequest(request);
        if (!validation.Valid) return (false, validation.Error);

        string name = request.Name.Trim();
        string unit = request.Unit.Trim();
        using var db = new AppDbContext();

        if (request.IsTopping)
        {
            var topping = await db.Toppings.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted, cancellationToken);
            if (topping == null)
                return (false, "Không tìm thấy topping cần cập nhật.");

            var duplicate = await db.Toppings
                .Where(t => !t.IsDeleted && t.Id != id)
                .ToListAsync(cancellationToken);
            if (duplicate.Any(t => string.Equals(t.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
                return (false, $"Topping \"{name}\" đã tồn tại.");

            topping.Name = name;
            topping.Unit = unit;
            topping.PurchasePrice = request.PurchasePrice;
            topping.Price = request.SalePrice;
            await db.SaveChangesAsync(cancellationToken);
            return (true, $"Đã cập nhật topping \"{name}\".");
        }

        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);
        if (category == null)
            return (false, "Vui lòng chọn danh mục hợp lệ.");

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);
        if (product == null)
            return (false, "Không tìm thấy món cần cập nhật.");

        var duplicateProducts = await db.Products
            .Where(p => !p.IsDeleted && p.Id != id)
            .ToListAsync(cancellationToken);
        if (duplicateProducts.Any(p => string.Equals(p.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
            return (false, $"Món \"{name}\" đã tồn tại.");

        product.CategoryId = category.Id;
        product.Name = name;
        product.Unit = unit;
        product.PurchasePrice = request.PurchasePrice;
        product.Price = request.SalePrice;
        product.Image = request.Image;
        product.Point = Math.Max(1, (int)(request.SalePrice / 10000m));
        product.UpdatedAt = DateTime.Now;

        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã cập nhật món \"{name}\".");
    }

    public async Task<(bool Success, string Message)> SoftDeleteAsync(
        int entityId,
        bool isTopping,
        CancellationToken cancellationToken = default)
    {
        using var db = new AppDbContext();
        if (isTopping)
        {
            var topping = await db.Toppings.FirstOrDefaultAsync(t => t.Id == entityId && !t.IsDeleted, cancellationToken);
            if (topping == null)
                return (false, "Không tìm thấy topping cần xóa.");

            topping.IsDeleted = true;
            topping.IsAvailable = false;
            await db.SaveChangesAsync(cancellationToken);
            return (true, $"Đã xóa mềm topping \"{topping.Name}\".");
        }

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == entityId && !p.IsDeleted, cancellationToken);
        if (product == null)
            return (false, "Không tìm thấy món cần xóa.");

        product.IsDeleted = true;
        product.IsAvailable = false;
        product.UpdatedAt = DateTime.Now;
        await db.SaveChangesAsync(cancellationToken);
        return (true, $"Đã xóa mềm món \"{product.Name}\".");
    }

    private static (bool Valid, string Error) ValidateRequest(InventorySaveRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return (false, "Vui lòng nhập tên mặt hàng.");
        if (string.IsNullOrWhiteSpace(request.Unit))
            return (false, "Vui lòng nhập đơn vị tính (ví dụ: Ly, Phần).");
        if (request.PurchasePrice < 0 || request.SalePrice < 0)
            return (false, "Giá vốn và giá bán không được âm.");
        return (true, string.Empty);
    }
}
