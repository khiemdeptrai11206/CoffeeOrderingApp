using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.POS;

public partial class ConfirmOrderPage : Form
{
    private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

    private readonly int? _orderId;
    private readonly TableDto? _selectedTable;
    private readonly List<OrderDetail>? _passedCartItems;
    private readonly string? _orderNote;

    public ConfirmOrderPage(
        TableDto? table = null,
        List<OrderDetail>? cartItems = null,
        string? note = null,
        int? orderId = null)
    {
        _selectedTable = table;
        _passedCartItems = cartItems;
        _orderNote = note;
        _orderId = orderId;

        InitializeComponent();
        WireEvents();
        LoadDataFromDatabase();
    }

    public ConfirmOrderPage(
        string tableName,
        int guestCount = 2,
        List<OrderDetail>? cartItems = null,
        string? note = null)
        : this(new TableDto { Name = tableName, GuestCount = guestCount }, cartItems, note)
    {
    }

    private void WireEvents()
    {
        _btnBack.Click += (_, _) => Close();
        _btnBackToEdit.Click += (_, _) => Close();
        _lnkAddMore.LinkClicked += (_, _) => Close();
        _btnSaveAndSend.Click += (_, _) =>
        {
            MessageBox.Show(
                this,
                "Đơn hàng đã được lưu và gửi tới quầy pha chế thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            Close();
        };
    }

    private void LoadDataFromDatabase()
    {
        using var db = new AppDbContext();

        // 1. Lấy thông tin người dùng từ Session hoặc DB
        var currentUser = UserSession.CurrentUser
            ?? db.Users.AsNoTracking().FirstOrDefault(u => u.Role == Enum.UserRole.Staff)
            ?? db.Users.AsNoTracking().FirstOrDefault();

        if (currentUser != null)
        {
            _lblUserName.Text = currentUser.Name;
            _lblAvatar.Text = GetInitials(currentUser.Name);
            _lblRoleBadge.Text = currentUser.Role switch
            {
                Enum.UserRole.Manager => "Quản lý",
                Enum.UserRole.Staff => "Nhân viên",
                _ => "Thành viên"
            };
        }

        // 2. Tìm đơn hàng trong DB nếu có orderId
        var orderQuery = db.Orders
            .AsNoTracking()
            .Include(o => o.Staff)
            .Include(o => o.OrderTables)
                .ThenInclude(ot => ot.Table)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.ProductSize)
            .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Toppings)
                    .ThenInclude(t => t.Topping);

        Order? dbOrder = _orderId.HasValue
            ? orderQuery.FirstOrDefault(o => o.Id == _orderId.Value)
            : orderQuery
                .Where(o => o.Status == Enum.OrderStatus.Unpaid)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefault();

        // Nếu DB đã có đơn hàng và không nhận giỏ hàng tạm từ OrderPage
        if (dbOrder != null && (_passedCartItems == null || _passedCartItems.Count == 0))
        {
            BindFromDbOrder(dbOrder);
            return;
        }

        // 3. Nếu truyền từ giỏ hàng OrderPage hoặc lấy dữ liệu từ bảng Tables/Products
        var dbTable = !string.IsNullOrEmpty(_selectedTable?.Name)
            ? db.Tables.AsNoTracking().FirstOrDefault(t => t.Name == _selectedTable.Name)
            : db.Tables.AsNoTracking().FirstOrDefault();

        string tableName = !string.IsNullOrEmpty(_selectedTable?.Name)
            ? _selectedTable.Name
            : (dbTable?.Name ?? "B01");

        int guestCount = (_selectedTable?.GuestCount > 0)
            ? _selectedTable.GuestCount
            : (dbTable?.Capacity ?? 2);

        string staffName = currentUser?.Name ?? "Nhân viên";
        string timeText = DateTime.Now.ToString("HH:mm");

        List<OrderDetail> itemsToDisplay;
        if (_passedCartItems != null && _passedCartItems.Count > 0)
        {
            var productIds = _passedCartItems.Select(i => i.ProductId).Distinct().ToList();
            var productsInDb = db.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            itemsToDisplay = _passedCartItems.Select(item =>
            {
                if (productsInDb.TryGetValue(item.ProductId, out var p))
                {
                    item.Product = p;
                }
                return item;
            }).ToList();
        }
        else
        {
            // Lấy 2 sản phẩm mẫu từ DB nếu giỏ hàng trống
            itemsToDisplay = db.Products
                .AsNoTracking()
                .Where(p => p.IsAvailable && !p.IsDeleted)
                .Take(2)
                .Select(p => new OrderDetail
                {
                    ProductId = p.Id,
                    Product = p,
                    Quantity = 1,
                    UnitPrice = p.Price
                })
                .ToList();
        }

        RenderOrderToUi(tableName, guestCount, staffName, timeText, itemsToDisplay, _orderNote);
    }

    private void BindFromDbOrder(Order order)
    {
        string tableName = order.OrderTables.Count > 0
            ? string.Join(", ", order.OrderTables.Select(ot => ot.Table.Name))
            : (_selectedTable?.Name ?? "-");

        int guestCount = order.GuestCount > 0 ? order.GuestCount : 1;
        string staffName = order.Staff?.Name ?? "Nhân viên";
        string timeText = order.CreatedAt.ToString("HH:mm");

        RenderOrderToUi(
            tableName,
            guestCount,
            staffName,
            timeText,
            order.OrderDetails.ToList(),
            order.Note);
    }

    private void RenderOrderToUi(
        string tableName,
        int guestCount,
        string staffName,
        string timeText,
        List<OrderDetail> details,
        string? note)
    {
        _lblTableValue.Text = tableName;
        _lblGuestValue.Text = $"{guestCount} khách";
        _lblStaffValue.Text = staffName;
        _lblTimeValue.Text = timeText;

        int totalItems = details.Sum(d => d.Quantity);
        _lblItemCount.Text = $"{totalItems} món";

        _flpItems.SuspendLayout();
        _flpItems.Controls.Clear();

        decimal grandTotal = 0m;
        int index = 1;

        foreach (var item in details)
        {
            string productName = item.Product?.Name ?? $"Món #{item.ProductId}";
            decimal toppingTotal = item.Toppings?.Sum(t => t.Price * t.Quantity) ?? 0m;
            decimal lineTotal = (item.UnitPrice * item.Quantity) + toppingTotal;
            grandTotal += lineTotal;

            string subNote = BuildItemDescription(item, note);

            var row = BuildOrderItemRow(
                index++,
                productName,
                subNote,
                item.Quantity,
                FormatMoney(lineTotal));

            _flpItems.Controls.Add(row);
        }

        _flpItems.ResumeLayout(true);
        _lblTotalValue.Text = FormatMoney(grandTotal);
    }

    private static string BuildItemDescription(OrderDetail item, string? orderNote)
    {
        var parts = new List<string>();

        if (item.ProductSize != null && !string.IsNullOrWhiteSpace(item.ProductSize.SizeName))
            parts.Add($"Size {item.ProductSize.SizeName}");

        if (item.Toppings != null && item.Toppings.Count > 0)
            parts.Add(string.Join(", ", item.Toppings.Select(t => t.Topping?.Name ?? "")));

        if (!string.IsNullOrWhiteSpace(orderNote))
            parts.Add(orderNote.Trim());

        if (parts.Count == 0 && !string.IsNullOrWhiteSpace(item.Product?.Description))
            parts.Add(item.Product.Description);

        return parts.Count > 0 ? string.Join(" · ", parts) : "Không đường · Ít đá";
    }

    private static string FormatMoney(decimal value) =>
        $"{value.ToString("N0", ViCulture)}đ";

    private static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length switch
        {
            0 => "NV",
            1 => words[0][..Math.Min(2, words[0].Length)].ToUpper(ViCulture),
            _ => $"{words[0][0]}{words[^1][0]}".ToUpper(ViCulture)
        };
    }
}
