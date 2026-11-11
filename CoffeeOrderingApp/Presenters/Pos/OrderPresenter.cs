using System;
using System.Collections.Generic;
using System.Linq;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class OrderPresenter
{
    private readonly IOrderView _view;
    private readonly TableDto _table;
    
    private readonly List<Category> _categories = new();
    private readonly List<Product> _allProducts = new();
    private readonly List<OrderDetail> _cartItems = new();
    
    private int _selectedCategoryId = 1;
    private string _searchKeyword = "";

    public event EventHandler? BackRequested;

    public OrderPresenter(IOrderView view, TableDto table)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _table = table ?? throw new ArgumentNullException(nameof(table));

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
        // Giả lập danh sách Danh mục từ CSDL
        _categories.AddRange(new[]
        {
            new Category { Id = 1, Name = "Cà phê" },
            new Category { Id = 2, Name = "Sinh tố" },
            new Category { Id = 3, Name = "Hướng dương" }
        });

        // Giả lập danh sách Sản phẩm theo Entity Product của dự án
        _allProducts.AddRange(new[]
        {
            new Product { Id = 1, CategoryId = 1, Name = "Cà phê sữa đá", Price = 25000, IsAvailable = true },
            new Product { Id = 2, CategoryId = 1, Name = "Bạc xỉu", Price = 29000, IsAvailable = true },
            new Product { Id = 3, CategoryId = 1, Name = "Cà phê đen đá", Price = 22000, IsAvailable = true },
            new Product { Id = 4, CategoryId = 1, Name = "Cà phê muối", Price = 35000, IsAvailable = true },
            new Product { Id = 5, CategoryId = 2, Name = "Sinh tố bơ", Price = 40000, IsAvailable = true },
            new Product { Id = 6, CategoryId = 3, Name = "Hướng dương vị dừa", Price = 15000, IsAvailable = true }
        });

        _view.DisplayCategories(_categories, _selectedCategoryId);
        RefreshProductsView();
        UpdateCartView();
    }

    private void OnCategorySelected(object? sender, Category category)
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
        var filtered = _allProducts.Where(p => p.CategoryId == _selectedCategoryId).ToList();
        
        if (!string.IsNullOrEmpty(_searchKeyword))
        {
            filtered = filtered.Where(p => p.Name.Contains(_searchKeyword, StringComparison.CurrentCultureIgnoreCase)).ToList();
        }

        _view.DisplayProducts(filtered);
    }

    private void OnProductAdded(object? sender, Product product)
    {
        var existing = _cartItems.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _cartItems.Add(new OrderDetail
            {
                ProductId = product.Id,
                Product = product,
                UnitPrice = product.Price,
                Quantity = 1
            });
        }
        UpdateCartView();
    }

    private void OnQuantityIncreased(object? sender, OrderDetail item)
    {
        item.Quantity++;
        UpdateCartView();
    }

    private void OnQuantityDecreased(object? sender, OrderDetail item)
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

        decimal total = _cartItems.Sum(i => i.UnitPrice * i.Quantity);
        _view.ShowMessage($"Đã xác nhận đơn hàng cho Bàn {_table.Name}!\nTổng tiền: {total:N0}đ");
    }

    private void UpdateCartView()
    {
        decimal subTotal = _cartItems.Sum(i => i.UnitPrice * i.Quantity);
        _view.SetTableInfo(_table.Name, _cartItems.Sum(i => i.Quantity));
        _view.DisplayCart(_cartItems, subTotal, subTotal);
    }
}