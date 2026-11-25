using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public class OrderService
{
    public List<CategoryDto> GetActiveCategories()
    {
        using var db = new AppDbContext();
        return db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder
            })
            .ToList();
    }

    public List<ProductDto> GetAvailableProducts()
    {
        using var db = new AppDbContext();
        return db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsAvailable && !p.IsDeleted && p.Category.IsActive)
            .OrderBy(p => p.Category.SortOrder)
            .ThenBy(p => p.Id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                Name = p.Name,
                Price = p.Price,
                Image = p.Image,
                Description = p.Description,
                IsAvailable = p.IsAvailable
            })
            .ToList();
    }

    public (int? OrderId, string? Note, List<CartItemDto> Items) GetCurrentOrderByTable(int tableId)
    {
        using var db = new AppDbContext();
        var openOrder = db.OrderTables
            .AsNoTracking()
            .Include(ot => ot.Order)
                .ThenInclude(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
            .Where(ot => ot.TableId == tableId && ot.Order.Status == Enum.OrderStatus.Unpaid)
            .OrderByDescending(ot => ot.Order.CreatedAt)
            .Select(ot => ot.Order)
            .FirstOrDefault();

        if (openOrder == null)
        {
            return (null, null, new List<CartItemDto>());
        }

        var items = openOrder.OrderDetails
            .Select(d => new CartItemDto
            {
                ProductId = d.ProductId,
                ProductName = d.Product?.Name ?? $"Món #{d.ProductId}",
                Image = d.Product?.Image,
                Description = d.Product?.Description,
                UnitPrice = d.UnitPrice,
                Quantity = d.Quantity
            })
            .ToList();

        return (openOrder.Id, openOrder.Note, items);
    }

    public (bool Success, string Message, int? OrderId) SaveOrderDetails(
        int tableId,
        int guestCount,
        List<CartItemDto> cartItems,
        string? note,
        IReadOnlyList<int>? groupTableIds = null)
    {
        if (cartItems == null || cartItems.Count == 0)
        {
            return (false, "Giỏ hàng đang trống! Vui lòng chọn món.", null);
        }

        using var db = new AppDbContext();

        var openOrder = db.OrderTables
            .Include(ot => ot.Order)
                .ThenInclude(o => o.OrderDetails)
            .Where(ot => ot.TableId == tableId && ot.Order.Status == Enum.OrderStatus.Unpaid)
            .OrderByDescending(ot => ot.Order.CreatedAt)
            .Select(ot => ot.Order)
            .FirstOrDefault();

        var oldQuantities = new Dictionary<int, int>();
        if (openOrder == null)
        {
            // Đơn gộp: gắn tất cả bàn của nhóm vào 1 đơn (1 hóa đơn chung).
            var tableIds = groupTableIds is { Count: > 0 }
                ? groupTableIds.Append(tableId).Distinct().ToList()
                : new List<int> { tableId };
            var tables = db.Tables.Where(t => tableIds.Contains(t.Id)).ToList();
            if (tables.Count != tableIds.Count)
            {
                return (false, "Không tìm thấy bàn.", null);
            }
            var table = tables.First(t => t.Id == tableId);

            var busyNames = db.OrderTables
                .Where(ot => tableIds.Contains(ot.TableId) && ot.Order.Status == Enum.OrderStatus.Unpaid)
                .Select(ot => ot.Table.Name).Distinct().ToList();
            if (busyNames.Count > 0)
            {
                return (false, "Bàn " + string.Join(", ", busyNames) + " vừa có khách.", null);
            }

            var staff = UserSession.CurrentUser
                ?? db.Users.FirstOrDefault(u => u.Role == Enum.UserRole.Customer)
                ?? db.Users.FirstOrDefault();

            if (staff == null)
            {
                return (false, "Không tìm thấy thông tin nhân viên.", null);
            }

            openOrder = new Order
            {
                StaffId = staff.Id,
                GuestCount = guestCount > 0 ? guestCount : (tables.Sum(t => t.Capacity) > 0 ? tables.Sum(t => t.Capacity) : 1),
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                OrderType = Enum.OrderType.DineIn,
                Status = Enum.OrderStatus.Unpaid,
                CreatedAt = DateTime.Now
            };
            foreach (var t in tables)
            {
                openOrder.OrderTables.Add(new OrderTable { Table = t });
                t.Status = Enum.TableStatus.Occupied;
            }
            db.Orders.Add(openOrder);
        }
        else
        {
            foreach (var d in openOrder.OrderDetails)
            {
                oldQuantities[d.ProductId] = oldQuantities.GetValueOrDefault(d.ProductId) + d.Quantity;
            }

            if (guestCount > 0)
            {
                openOrder.GuestCount = guestCount;
            }
            openOrder.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            openOrder.UpdatedAt = DateTime.Now;

            if (openOrder.OrderDetails.Count > 0)
            {
                db.OrderDetails.RemoveRange(openOrder.OrderDetails);
                openOrder.OrderDetails.Clear();
            }
        }

        var newQuantities = new Dictionary<int, int>();
        decimal subTotal = 0m;
        foreach (var item in cartItems)
        {
            newQuantities[item.ProductId] = newQuantities.GetValueOrDefault(item.ProductId) + item.Quantity;
            subTotal += item.UnitPrice * item.Quantity;
            openOrder.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            });
        }

        // Đồng bộ tồn kho sản phẩm theo chênh lệch số lượng đặt.
        var affectedProductIds = oldQuantities.Keys.Union(newQuantities.Keys).ToList();
        if (affectedProductIds.Count > 0)
        {
            var products = db.Products.Where(p => affectedProductIds.Contains(p.Id)).ToList();
            foreach (var product in products)
            {
                int delta = newQuantities.GetValueOrDefault(product.Id) - oldQuantities.GetValueOrDefault(product.Id);
                if (delta != 0)
                {
                    product.Stock = Math.Max(0, product.Stock - delta);
                }
            }
        }

        openOrder.Subtotal = subTotal;
        openOrder.TotalPrice = Math.Max(0m, subTotal - openOrder.DiscountAmount);

        db.SaveChanges();
        return (true, "Đã cập nhật đơn hàng.", openOrder.Id);
    }
}
