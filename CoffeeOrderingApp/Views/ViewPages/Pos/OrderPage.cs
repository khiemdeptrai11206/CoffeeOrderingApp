using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Views.ViewInterfaces;
using System.ComponentModel;

namespace CoffeeOrderingApp.Views.POS;

/// <summary>
/// Trang gọi món - UserControl được host trong MainLayoutForm.contentPanel
/// </summary>
public partial class OrderPage : UserControl, IOrderView
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
    private string _tableId = string.Empty;


    public event EventHandler? BackClicked;
    public event EventHandler<Category>? CategorySelected;
    public event EventHandler<string>? SearchTextChanged;
    public event EventHandler<Product>? ProductAdded;
    public event EventHandler<OrderDetail>? QuantityIncreased;
    public event EventHandler<OrderDetail>? QuantityDecreased;
    public event EventHandler? CartCleared;
    public event EventHandler? CheckoutClicked;

    /// <summary>Người dùng xác nhận kiểm tra đơn (điều hướng sang trang xác nhận).</summary>
    public event EventHandler? CheckoutRequested;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string TableId
    {
        get => _tableId;
        set => _tableId = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string NoteText
    {
        get => _txtNote.Text;
        set => _txtNote.Text = value;
    }

    public OrderPage()
    {
        InitializeComponent();
        BuildLayout();
        WireEvents();
    }

    public void SetTableInfo(string tableId, int itemCount)
    {
        TableId = tableId;
        _lblSubTitle.Text = $"Bàn {tableId} · Món ngon đang chờ được chọn";
        _lblOrderSub.Text = $"Bàn {tableId} · {itemCount} món";
    }

    public void DisplayCategories(List<Category> categories, int selectedCategoryId)
    {
        ReplaceItems(_flpCategories, categories, category =>
        {
            var button = CreateCategoryButton(category.Name, category.Id == selectedCategoryId);
            button.Click += (_, _) => CategorySelected?.Invoke(this, category);
            return button;
        });
    }

    public void DisplayProducts(List<Product> products)
    {
        ReplaceItems(_flpProducts, products, product =>
            BuildProductCard(
                GetInitials(product.Name),
                product.Name,
                FormatMoney(product.Price),
                () => ProductAdded?.Invoke(this, product)));
    }

    private List<OrderDetail> _currentCartItems = new();

    /// <summary>Danh sách món hiện tại trong giỏ (dùng để chuyển sang trang xác nhận).</summary>
    public IReadOnlyList<OrderDetail> CartItems => _currentCartItems;

    public void DisplayCart(List<OrderDetail> items, decimal subTotal, decimal grandTotal)
    {
        _currentCartItems = items;
        ReplaceItems(_flpOrderItems, items, item =>
            BuildOrderItem(
                item.Product.Name,
                FormatMoney(item.UnitPrice),
                GetInitials(item.Product.Name),
                item.Quantity,
                () => QuantityDecreased?.Invoke(this, item),
                () => QuantityIncreased?.Invoke(this, item)));

        _btnClear.Enabled = items.Count > 0;
        _lblSubtotal.Text = FormatMoney(subTotal);
        _lblTotal.Text = FormatMoney(grandTotal);
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void WireEvents()
    {
        _btnBack.Click += OnBackClicked;
        _txtSearch.TextChanged += (_, _) => SearchTextChanged?.Invoke(this, _txtSearch.Text);
        _btnClear.Click += (_, _) => CartCleared?.Invoke(this, EventArgs.Empty);
        _btnCheckout.Click += (_, _) =>
        {
            if (_currentCartItems.Count == 0)
            {
                ShowMessage("Giỏ hàng đang trống! Vui lòng chọn món trước khi kiểm tra đơn.");
                return;
            }

            // Báo cho presenter (nếu có) và cho shell (MainLayoutForm) chuyển trang
            CheckoutClicked?.Invoke(this, EventArgs.Empty);
            CheckoutRequested?.Invoke(this, EventArgs.Empty);
        };
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackClicked?.Invoke(this, EventArgs.Empty);
    }

    private static void ReplaceItems<T>(
        FlowLayoutPanel panel, List<T> items, Func<T, Control> createControl)
    {
        panel.SuspendLayout();

        try
        {
            while (panel.Controls.Count > 0)
                panel.Controls[0].Dispose();

            foreach (var item in items)
                panel.Controls.Add(createControl(item));
        }
        finally
        {
            panel.ResumeLayout(true);
        }
    }

    private static string FormatMoney(decimal value) =>
        $"{value.ToString("N0", VietnameseCulture)} đ";

    private static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length switch
        {
            0 => string.Empty,
            1 => words[0][..Math.Min(2, words[0].Length)].ToUpper(VietnameseCulture),
            _ => $"{words[0][0]}{words[1][0]}".ToUpper(VietnameseCulture)
        };
    }
}
