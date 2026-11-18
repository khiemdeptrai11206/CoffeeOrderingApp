using System;
using System.Collections.Generic;
using System.Linq;
using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class OrderPresenter
{
    private readonly IOrderView _view;
    private readonly TableDto _table;
    private readonly OrderService _orderService;
    
    private readonly List<CategoryDto> _categories = new();
    private readonly List<ProductDto> _allProducts = new();
    private readonly List<CartItemDto> _cartItems = new();
    
    private int _selectedCategoryId;
    private string _searchKeyword = "";

    public event EventHandler? BackRequested;
    public event EventHandler<int?>? OrderSavedForCheckout;

    public OrderPresenter(IOrderView view, TableDto table)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _table = table ?? throw new ArgumentNullException(nameof(table));
        _orderService = new OrderService();

        // Đăng ký sự kiện tương tác từ View
        _view.BackClicked += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);
        _view.CategorySelected += OnCategorySelected;
        _view.SearchTextChanged += OnSearchTextChanged;
        _view.ProductAdded += OnProductAdded;
        _view.QuantityIncreased += OnQuantityIncreased;
        _view.QuantityDecreased += OnQuantityDecreased;
        _view.CartCleared += OnCartCleared;
        _view.CheckoutClicked += OnCheckoutClicked;

        InitData();
    }

    private void InitData()
    {
        try
        {
            _categories.Clear();
            _categories.AddRange(_orderService.GetActiveCategories());

            _allProducts.Clear();
            _allProducts.AddRange(_orderService.GetAvailableProducts());

            _selectedCategoryId = _categories.FirstOrDefault()?.Id ?? 0;

            _cartItems.Clear();
            var (_, note, existingItems) = _orderService.GetCurrentOrderByTable(_table.Id);
            if (existingItems.Count > 0)
            {
                _cartItems.AddRange(existingItems);
            }
            if (!string.IsNullOrWhiteSpace(note))
            {
                _view.NoteText = note;
            }

            _view.DisplayCategories(_categories, _selectedCategoryId);
            RefreshProductsView();
            UpdateCartView();
        }
        catch (Exception ex)
        {
            _view.ShowMessage($"Không thể tải thực đơn từ cơ sở dữ liệu: {ex.Message}");
        }
    }

    private void OnCategorySelected(object? sender, CategoryDto category)
    {
        _selectedCategoryId = category.Id;
        _view.DisplayCategories(_categories, _selectedCategoryId);
        RefreshProductsView();
    }

    private void OnSearchTextChanged(object? sender, string keyword)
    {
        _searchKeyword = keyword.Trim();
        RefreshProductsView();
    }

    private void RefreshProductsView()
    {
        IEnumerable<ProductDto> filtered = _allProducts;

        if (_selectedCategoryId > 0)
        {
            filtered = filtered.Where(p => p.CategoryId == _selectedCategoryId);
        }

        if (!string.IsNullOrEmpty(_searchKeyword))
        {
            filtered = filtered.Where(p =>
                p.Name.Contains(_searchKeyword, StringComparison.CurrentCultureIgnoreCase));
        }

        _view.DisplayProducts(filtered.ToList());
    }

    private void OnProductAdded(object? sender, ProductDto product)
    {
        var existing = _cartItems.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _cartItems.Add(new CartItemDto
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Image = product.Image,
                Description = product.Description,
                UnitPrice = product.Price,
                Quantity = 1
            });
        }
        UpdateCartView();
    }

    private void OnQuantityIncreased(object? sender, CartItemDto item)
    {
        item.Quantity++;
        UpdateCartView();
    }

    private void OnQuantityDecreased(object? sender, CartItemDto item)
    {
        item.Quantity--;
        if (item.Quantity <= 0)
        {
            _cartItems.Remove(item);
        }
        UpdateCartView();
    }

    private void OnCartCleared(object? sender, EventArgs e)
    {
        _cartItems.Clear();
        UpdateCartView();
    }

    private void OnCheckoutClicked(object? sender, EventArgs e)
    {
        if (!_cartItems.Any())
        {
            _view.ShowMessage("Giỏ hàng đang trống! Vui lòng chọn món trước khi kiểm tra đơn.");
            return;
        }

        try
        {
            var (success, message, orderId) = _orderService.SaveOrderDetails(
                _table.Id,
                _cartItems,
                _view.NoteText);

            if (!success)
            {
                _view.ShowMessage(message);
                return;
            }

            OrderSavedForCheckout?.Invoke(this, orderId);
        }
        catch (Exception ex)
        {
            _view.ShowMessage($"Không thể lưu chi tiết đơn hàng: {ex.Message}");
        }
    }

    private void UpdateCartView()
    {
        decimal subTotal = _cartItems.Sum(i => i.TotalPrice);
        _view.SetTableInfo(_table.Name, _cartItems.Sum(i => i.Quantity));
        _view.DisplayCart(_cartItems, subTotal, subTotal);
    }
}
