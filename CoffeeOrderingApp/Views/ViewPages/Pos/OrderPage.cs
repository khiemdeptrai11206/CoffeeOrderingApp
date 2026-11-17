using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;
using AppQuanLyQuanCaPhe.Models.Entities;
using CoffeeOrderingApp.Views.ViewInterfaces;
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

/// <summary>
/// Trang gọi món - UserControl được host trong MainLayoutForm.contentPanel
/// </summary>
public partial class OrderPage : UserControl, IOrderView
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");
    private string _tableId = string.Empty;
    // Font dùng chung cho các control được tạo động, không tạo lại khi vẽ.
    private readonly Font _categoryFont = AppTheme.Typography.SemiBold(9.5F);
    private readonly Font _productNameFont = AppTheme.Typography.SemiBold(11F);
    private readonly Font _productInitialsFont = AppTheme.Typography.SemiBold(23F);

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
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<OrderDetail> CartItems => _currentCartItems;

    public void DisplayCart(List<OrderDetail> items, decimal subTotal, decimal grandTotal)
    {
        _currentCartItems = items;
        _cartGrid.Rows.Clear();
        foreach (var item in items)
        {
            int row = _cartGrid.Rows.Add(item.Product.Name, FormatMoney(item.UnitPrice), "−", item.Quantity, "+");
            // Giữ đúng đối tượng món để chuyển cho Presenter khi nhấn + hoặc −.
            _cartGrid.Rows[row].Tag = item;
        }
        _cartGrid.ClearSelection();

        _btnClear.Enabled = items.Count > 0;
        _btnCheckout.Enabled = items.Count > 0;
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
        _cartGrid.CellContentClick += CartGrid_CellContentClick;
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

    private void CartGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || _cartGrid.Rows[e.RowIndex].Tag is not OrderDetail item) return;
        if (e.ColumnIndex == _decreaseColumn.Index)
            QuantityDecreased?.Invoke(this, item);
        else if (e.ColumnIndex == _increaseColumn.Index)
            QuantityIncreased?.Invoke(this, item);
    }

    // Danh mục/sản phẩm phụ thuộc dữ liệu nên tạo động bằng control chuẩn.
    private Button CreateCategoryButton(string text, bool isActive)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(12, 8, 12, 8),
            Margin = new Padding(0, 0, 12, 0),
            Font = _categoryFont,
            FlatStyle = FlatStyle.Flat,
            BackColor = isActive ? AppTheme.Colors.TealPrimary : AppTheme.Colors.SurfacePaper,
            ForeColor = isActive ? Color.White : AppTheme.Colors.TextPrimary,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        return button;
    }

    private Panel BuildProductCard(string shortName, string name, string price, Action addProduct)
    {
        float scale = DeviceDpi / 96f;
        int gap = (int)(AppTheme.Spacing.Medium * scale);
        var card = new Panel
        {
            Size = new Size((int)(248 * scale), (int)(216 * scale)),
            Padding = new Padding(gap),
            Margin = new Padding(0, 0, gap, gap),
            BackColor = AppTheme.Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48 * scale));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38 * scale));
        var initials = new Label
        {
            Text = shortName, Dock = DockStyle.Fill, Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleCenter, Font = _productInitialsFont,
            BackColor = AppTheme.Colors.PrimaryLight, ForeColor = AppTheme.Colors.Primary
        };
        var productName = new Label
        {
            Text = name, Dock = DockStyle.Fill, Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Font = _productNameFont
        };
        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76 * scale));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var priceLabel = new Label
        {
            Text = price, Dock = DockStyle.Fill, Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft, ForeColor = AppTheme.Colors.TealPrimary,
            Font = _productNameFont, AutoEllipsis = true
        };
        var addButton = new Button
        {
            Text = "Thêm", Dock = DockStyle.Fill, Margin = Padding.Empty,
            FlatStyle = FlatStyle.Flat, BackColor = AppTheme.Colors.TealPrimary,
            ForeColor = Color.White, UseVisualStyleBackColor = false, Cursor = Cursors.Hand
        };
        addButton.FlatAppearance.BorderSize = 0;
        addButton.Click += (_, _) => addProduct();
        footer.Controls.Add(priceLabel, 0, 0);
        footer.Controls.Add(addButton, 1, 0);
        layout.Controls.Add(initials, 0, 0);
        layout.Controls.Add(productName, 0, 1);
        layout.Controls.Add(footer, 0, 2);
        card.Controls.Add(layout);
        return card;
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
