using System;
using System.Collections.Generic;
using System.Linq;
using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class ConfirmOrderPresenter
{
    private readonly IConfirmOrderView _view;
    private readonly OrderService _orderService;
    private readonly TableDto _table;
    private readonly List<CartItemDto> _cartItems;
    private readonly string? _note;

    public IReadOnlyList<CartItemDto> CurrentCartItems => _cartItems;

    public event EventHandler? BackRequested;
    public event EventHandler? OrderSubmitted;

    public ConfirmOrderPresenter(
        IConfirmOrderView view,
        TableDto table,
        List<CartItemDto> cartItems,
        string? note)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _table = table ?? throw new ArgumentNullException(nameof(table));
        _cartItems = cartItems != null ? new List<CartItemDto>(cartItems) : new List<CartItemDto>();
        _note = note;
        _orderService = new OrderService();

        _view.BackClicked += OnBackClicked;
        _view.SaveAndSendClicked += OnSaveAndSendClicked;
        _view.ItemDeleteClicked += OnItemDeleteClicked;

        RefreshView();
    }

    private void RefreshView()
    {
        string tableName = !string.IsNullOrWhiteSpace(_table.Name) ? _table.Name : "B01";
        int guestCount = _table.GuestCount > 0 ? _table.GuestCount : (_table.Capacity > 0 ? _table.Capacity : 2);
        string staffName = UserSession.CurrentUser?.Name ?? "Khách hàng";
        string timeText = DateTime.Now.ToString("HH:mm");

        int totalItemCount = _cartItems.Sum(i => i.Quantity);
        decimal grandTotal = _cartItems.Sum(i => i.TotalPrice);

        _view.SetOrderSummary(tableName, guestCount, staffName, timeText, totalItemCount, grandTotal);
        _view.DisplayOrderItems(_cartItems, _note);
    }

    private void OnItemDeleteClicked(object? sender, CartItemDto item)
    {
        _cartItems.Remove(item);
        RefreshView();
    }

    private void OnSaveAndSendClicked(object? sender, EventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            _view.ShowMessage("Đơn hàng chưa có món nào! Vui lòng quay lại chọn món.", isError: true);
            return;
        }

        try
        {
            var (success, message, _) = _orderService.SaveOrderDetails(
                _table.Id,
                _table.GuestCount,
                _cartItems,
                _note,
                _table.GroupTableIds);

            if (!success)
            {
                _view.ShowMessage(message, isError: true);
                return;
            }

            _table.IsOccupied = true;
            _view.ShowMessage("Đơn hàng đã được lưu và gửi tới quầy pha chế thành công!");
            OrderSubmitted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            _view.ShowMessage($"Lỗi lưu đơn hàng: {ex.Message}", isError: true);
        }
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}
