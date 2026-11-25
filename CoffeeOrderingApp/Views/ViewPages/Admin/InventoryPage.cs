using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Models.DTO;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.Admin;

public partial class InventoryPage : UserControl, IInventoryView
{
    private IReadOnlyList<InventoryItemDto> _items = Array.Empty<InventoryItemDto>();
    private bool _activated, _loading, _bindingCategories, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler? AddRequested;
    public event EventHandler<InventoryItemDto>? EditRequested;
    public event EventHandler<InventoryItemDto>? DeleteRequested;
    public event EventHandler? ViewClosed;

    public InventoryPage()
    {
        InitializeComponent();
        DoubleBuffered = true;
        categoryComboBox.SelectedIndex = 0;
        Disposed += NotifyViewClosed;
    }

    public void EnsureLoaded()
    {
        if (IsDisposed || DesignMode) return;
        if (!_activated)
        {
            _activated = true;
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Reload()
    {
        if (IsDisposed || DesignMode || _loading) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowLoading()
    {
        SetLoading(true);
        _items = Array.Empty<InventoryItemDto>();
        inventoryGrid.Rows.Clear();
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = "Đang tải danh sách hàng hóa…";
    }

    public void ShowInventory(InventoryDto data)
    {
        int? selectedCategory = (categoryComboBox.SelectedItem as InventoryCategoryDto)?.Id;
        _items = data.Items;

        _bindingCategories = true;
        try
        {
            var categories = new List<InventoryCategoryDto> { new(null, "Tất cả danh mục") };
            categories.AddRange(data.Categories);
            categoryComboBox.DisplayMember = nameof(InventoryCategoryDto.Name);
            categoryComboBox.DataSource = categories;
            categoryComboBox.SelectedIndex = Math.Max(0, categories.FindIndex(c => c.Id == selectedCategory));
        }
        finally
        {
            _bindingCategories = false;
        }

        SetLoading(false);
        ApplyFilters();
    }

    public void ShowLoadError(string message)
    {
        _items = Array.Empty<InventoryItemDto>();
        inventoryGrid.Rows.Clear();
        SetLoading(false);
        subtitleLabel.ForeColor = AppTheme.Colors.RedAccent;
        subtitleLabel.Text = message;
    }

    public InventorySaveRequestDto? ShowItemDialog(
        IReadOnlyList<InventoryCategoryDto> categories,
        InventoryItemDto? existing)
    {
        using var dialog = new InventoryItemDialog(categories, existing);
        return dialog.ShowDialog(FindForm() ?? (IWin32Window)this) == DialogResult.OK
            ? dialog.ResultRequest
            : null;
    }

    public bool ConfirmDelete(InventoryItemDto item)
    {
        var result = MessageBox.Show(
            FindForm() ?? (IWin32Window)this,
            $"Bạn có chắc chắn muốn xóa \"{item.Name}\" khỏi danh sách hàng hóa?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        return result == DialogResult.Yes;
    }

    public void ShowFeedbackMessage(string message, bool isError = false)
    {
        if (isError)
        {
            MessageBox.Show(FindForm() ?? (IWin32Window)this, message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            subtitleLabel.ForeColor = AppTheme.Colors.Success;
            subtitleLabel.Text = message;
        }
    }

    private void SetLoading(bool loading)
    {
        _loading = loading;
        refreshButton.Enabled = !loading;
        addButton.Enabled = !loading;
        searchTextBox.Enabled = !loading;
        categoryComboBox.Enabled = !loading;
    }

    private void ApplyFilters()
    {
        if (_loading || _bindingCategories) return;
        string query = searchTextBox.Text.Trim();
        int? categoryId = (categoryComboBox.SelectedItem as InventoryCategoryDto)?.Id;

        var visibleItems = _items.Where(item =>
            (!categoryId.HasValue || item.CategoryId == categoryId) &&
            (query.Length == 0 || item.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)))
            .ToList();

        inventoryGrid.Rows.Clear();
        foreach (var item in visibleItems)
        {
            int idx = inventoryGrid.Rows.Add(
                item.Name,
                item.CategoryName,
                item.PurchasePrice ?? 0m,
                item.SalePrice,
                $"{item.Stock ?? 0} / {item.MinimumStock ?? 0} {item.Unit}",
                "Sửa",
                "Xóa");
            inventoryGrid.Rows[idx].Tag = item;
        }
        inventoryGrid.ClearSelection();

        int lowCount = _items.Count(i => (i.Stock ?? 0) <= (i.MinimumStock ?? 0));
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = lowCount > 0
            ? $"Hiển thị {visibleItems.Count}/{_items.Count} mặt hàng · {lowCount} mặt hàng sắp hết"
            : $"Hiển thị {visibleItems.Count}/{_items.Count} mặt hàng · Đủ tồn kho";
    }

    private void InventoryGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != stockColumn.Index) return;
        if (inventoryGrid.Rows[e.RowIndex].Tag is not InventoryItemDto item) return;

        bool lowStock = (item.Stock ?? 0) <= (item.MinimumStock ?? 0);
        if (lowStock)
        {
            e.CellStyle.ForeColor = AppTheme.Colors.RedAccent;
            e.CellStyle.SelectionForeColor = AppTheme.Colors.RedAccent;
            e.CellStyle.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        }
    }

    private void InventoryGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.RowIndex < 0 || e.RowIndex >= inventoryGrid.Rows.Count) return;
        if (inventoryGrid.Rows[e.RowIndex].Tag is not InventoryItemDto item) return;

        if (e.ColumnIndex == editColumn.Index)
            EditRequested?.Invoke(this, item);
        else if (e.ColumnIndex == deleteColumn.Index)
            DeleteRequested?.Invoke(this, item);
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (!_loading) AddRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Filters_Changed(object? sender, EventArgs e) => ApplyFilters();

    private void RefreshButton_Click(object? sender, EventArgs e)
    {
        if (!_loading) LoadRequested?.Invoke(this, e);
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
