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
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new InventoryCategoryDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);

        var products = await db.Products.AsNoTracking()
            .Where(p => !p.IsDeleted)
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
                p.Stock,
                p.MinimumStock,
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
                t.Stock,
                t.MinimumStock,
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
                p.Stock,
                p.MinimumStock,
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
                t.Stock,
                t.MinimumStock,
                t.IsAvailable)))
            .ToList();

        int totalStock = items.Sum(i => i.Stock ?? 0);
        int lowStockCount = items.Count(i => (i.Stock ?? 0) <= (i.MinimumStock ?? 0));

        categories.Add(new InventoryCategoryDto(ToppingCategoryId, "Topping"));
        return new InventoryDto(items, categories, totalStock, lowStockCount);
    }

    public async Task<(bool Success, string Message)> SaveAsync(
        InventorySaveRequestDto request,
        CancellationToken cancellationToken = default)
    {
        string name = (request.Name ?? string.Empty).Trim();
        string unit = (request.Unit ?? string.Empty).Trim();
        if (name.Length == 0)
            return (false, "Vui lòng nhập tên hàng hóa.");
        if (unit.Length == 0)
            return (false, "Vui lòng nhập đơn vị tính (ví dụ: Ly, Phần).");
        if (request.PurchasePrice < 0 || request.SalePrice < 0)
            return (false, "Giá nhập và giá bán không được âm.");
        if (request.Stock < 0 || request.MinimumStock < 0)
            return (false, "Số lượng tồn kho và tồn tối thiểu không được âm.");

        using var db = new AppDbContext();
        var now = DateTime.Now;

        if (request.IsTopping)
        {
            var existingDuplicate = await db.Toppings
                .Where(t => !t.IsDeleted && t.Id != (request.EntityId ?? 0))
                .ToListAsync(cancellationToken);
            if (existingDuplicate.Any(t => string.Equals(t.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
                return (false, $"Topping \"{name}\" đã tồn tại.");

            if (request.EntityId is int toppingId && toppingId > 0)
            {
                var topping = await db.Toppings.FirstOrDefaultAsync(t => t.Id == toppingId && !t.IsDeleted, cancellationToken);
                if (topping == null)
                    return (false, "Không tìm thấy topping cần cập nhật.");

                topping.Name = name;
                topping.Unit = unit;
                topping.PurchasePrice = request.PurchasePrice;
                topping.Price = request.SalePrice;
                topping.Stock = request.Stock;
                topping.MinimumStock = request.MinimumStock;
                topping.IsAvailable = request.IsAvailable;
                await db.SaveChangesAsync(cancellationToken);
                return (true, $"Đã cập nhật topping \"{name}\".");
            }
            else
            {
                var topping = new Topping
                {
                    Name = name,
                    Unit = unit,
                    PurchasePrice = request.PurchasePrice,
                    Price = request.SalePrice,
                    Stock = request.Stock,
                    MinimumStock = request.MinimumStock,
                    IsAvailable = request.IsAvailable,
                    IsDeleted = false
                };
                db.Toppings.Add(topping);
                await db.SaveChangesAsync(cancellationToken);
                return (true, $"Đã thêm topping \"{name}\" mới.");
            }
        }
        else
        {
            var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, cancellationToken);
            if (category == null)
                return (false, "Vui lòng chọn danh mục sản phẩm hợp lệ.");

            var existingProducts = await db.Products
                .Where(p => !p.IsDeleted && p.Id != (request.EntityId ?? 0))
                .ToListAsync(cancellationToken);
            if (existingProducts.Any(p => string.Equals(p.Name.Trim(), name, StringComparison.CurrentCultureIgnoreCase)))
                return (false, $"Sản phẩm \"{name}\" đã tồn tại.");

            string? savedImageName = CopyProductImageIfExternal(request.Image);

            if (request.EntityId is int productId && productId > 0)
            {
                var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted, cancellationToken);
                if (product == null)
                    return (false, "Không tìm thấy sản phẩm cần cập nhật.");

                product.CategoryId = category.Id;
                product.Name = name;
                product.Unit = unit;
                product.PurchasePrice = request.PurchasePrice;
                product.Price = request.SalePrice;
                product.Stock = request.Stock;
                product.MinimumStock = request.MinimumStock;
                product.IsAvailable = request.IsAvailable;
                product.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
                if (savedImageName != null)
                    product.Image = savedImageName;
                product.Point = Math.Max(1, (int)(request.SalePrice / 10000m));
                product.UpdatedAt = now;

                await db.SaveChangesAsync(cancellationToken);
                return (true, $"Đã cập nhật sản phẩm \"{name}\".");
            }
            else
            {
                var product = new Product
                {
                    CategoryId = category.Id,
                    Name = name,
                    Unit = unit,
                    PurchasePrice = request.PurchasePrice,
                    Price = request.SalePrice,
                    Stock = request.Stock,
                    MinimumStock = request.MinimumStock,
                    IsAvailable = request.IsAvailable,
                    Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                    Image = savedImageName,
                    Point = Math.Max(1, (int)(request.SalePrice / 10000m)),
                    CreatedAt = now,
                    IsDeleted = false
                };
                db.Products.Add(product);

                // Đồ uống mặc định khởi tạo 3 size chuẩn S / M / L.
                if (!string.Equals(category.Name, "Bánh", StringComparison.CurrentCultureIgnoreCase))
                {
                    db.ProductSizes.AddRange(
                        new ProductSize { Product = product, SizeName = "S", ExtraPrice = 0 },
                        new ProductSize { Product = product, SizeName = "M", ExtraPrice = 5000 },
                        new ProductSize { Product = product, SizeName = "L", ExtraPrice = 10000 });
                }

                await db.SaveChangesAsync(cancellationToken);
                return (true, $"Đã thêm sản phẩm \"{name}\" mới.");
            }
        }
    }

    public async Task<(bool Success, string Message)> DeleteAsync(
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
            return (true, $"Đã xóa topping \"{topping.Name}\".");
        }
        else
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.Id == entityId && !p.IsDeleted, cancellationToken);
            if (product == null)
                return (false, "Không tìm thấy sản phẩm cần xóa.");

            product.IsDeleted = true;
            product.IsAvailable = false;
            product.UpdatedAt = DateTime.Now;
            await db.SaveChangesAsync(cancellationToken);
            return (true, $"Đã xóa sản phẩm \"{product.Name}\".");
        }
    }

    public IReadOnlyList<StockAlertItemDto> LoadStockAlerts()
    {
        using var db = new AppDbContext();
        var productAlerts = db.Products.AsNoTracking()
            .Where(p => !p.IsDeleted && p.Stock <= p.MinimumStock)
            .Select(p => new
            {
                p.Id,
                IsTopping = false,
                Code = $"SP-{p.Id:D4}",
                p.Name,
                Unit = string.IsNullOrWhiteSpace(p.Unit) ? "Ly" : p.Unit,
                p.Stock,
                p.MinimumStock
            })
            .ToList();

        var toppingAlerts = db.Toppings.AsNoTracking()
            .Where(t => !t.IsDeleted && t.Stock <= t.MinimumStock)
            .Select(t => new
            {
                t.Id,
                IsTopping = true,
                Code = $"TP-{t.Id:D4}",
                t.Name,
                Unit = string.IsNullOrWhiteSpace(t.Unit) ? "Phần" : t.Unit,
                t.Stock,
                t.MinimumStock
            })
            .ToList();

        return productAlerts.Concat(toppingAlerts)
            .OrderBy(x => x.Stock == 0 ? 0 : 1)
            .ThenByDescending(x => x.MinimumStock - x.Stock)
            .ThenBy(x => x.Name)
            .Select(x =>
            {
                int reorder = Math.Max(x.MinimumStock * 2 - x.Stock, Math.Max(10, x.MinimumStock - x.Stock + 5));
                string status = x.Stock <= 0 ? "Hết hàng" : "Sắp hết";
                return new StockAlertItemDto(
                    x.Id,
                    x.IsTopping,
                    x.Code,
                    x.Name,
                    x.Unit,
                    x.Stock,
                    x.MinimumStock,
                    reorder,
                    status);
            })
            .ToList();
    }

    public (bool Success, string Message, int UpdatedCount) CreateStockReceipt(
        IReadOnlyList<RestockItemRequestDto> requests)
    {
        if (requests == null || requests.Count == 0)
            return (false, "Chưa có mặt hàng nào được chọn để nhập kho.", 0);

        var valid = requests.Where(r => r.AddedQuantity > 0).ToList();
        if (valid.Count == 0)
            return (false, "Số lượng nhập thêm phải lớn hơn 0.", 0);

        using var db = new AppDbContext();
        using var tx = db.Database.BeginTransaction();

        int updated = 0;
        var now = DateTime.Now;

        foreach (var req in valid)
        {
            if (req.IsTopping)
            {
                var topping = db.Toppings.FirstOrDefault(t => t.Id == req.EntityId && !t.IsDeleted);
                if (topping != null)
                {
                    topping.Stock += req.AddedQuantity;
                    updated++;
                }
            }
            else
            {
                var product = db.Products.FirstOrDefault(p => p.Id == req.EntityId && !p.IsDeleted);
                if (product != null)
                {
                    product.Stock += req.AddedQuantity;
                    product.UpdatedAt = now;
                    updated++;
                }
            }
        }

        if (updated == 0)
            return (false, "Không tìm thấy mặt hàng cần nhập kho.", 0);

        db.SaveChanges();
        tx.Commit();
        return (true, $"Đã tạo phiếu nhập kho thành công cho {updated} mặt hàng!", updated);
    }

    private static string? CopyProductImageIfExternal(string? imagePathOrName)
    {
        if (string.IsNullOrWhiteSpace(imagePathOrName))
            return null;

        string trimmed = imagePathOrName.Trim();
        if (!Path.IsPathRooted(trimmed) || !File.Exists(trimmed))
            return Path.GetFileName(trimmed);

        string fileName = Path.GetFileName(trimmed);
        string targetDir = Path.Combine(AppContext.BaseDirectory, "Resource", "ProductImages");
        Directory.CreateDirectory(targetDir);
        string targetPath = Path.Combine(targetDir, fileName);

        if (!string.Equals(Path.GetFullPath(trimmed), Path.GetFullPath(targetPath), StringComparison.OrdinalIgnoreCase))
        {
            File.Copy(trimmed, targetPath, overwrite: true);
        }

        return fileName;
    }
}
