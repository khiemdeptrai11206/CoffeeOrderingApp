using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Models.DTO;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.Admin;

public partial class InventoryPage : Form, IInventoryView
{
    private IReadOnlyList<InventoryItemDto> _items = Array.Empty<InventoryItemDto>();
    private bool _loading, _bindingCategories, _viewClosed, _updatingLayout;
    private readonly Font _compactMetricFont = AppTheme.Typography.SemiBoldFace(18F);
    private readonly Font _compactStockFont = AppTheme.Typography.Regular(13F);
    private Font? _fullMetricFont, _fullStockFont;
    public event EventHandler? LoadRequested;
    public event EventHandler? ViewClosed;
    public event EventHandler? OverviewRequested;
    public event EventHandler? LogoutRequested;

    public InventoryPage()
    {
        InitializeComponent();
        categoryComboBox.SelectedIndex = 0;
        Shown += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        FormClosed += NotifyViewClosed;
        Disposed += NotifyViewClosed;
        Disposed += (_, _) => { _compactMetricFont.Dispose(); _compactStockFont.Dispose(); };
    }

    public void ShowUserProfile(string name, string role) => accountBar.ShowUserProfile(name, role);

    private void ContentPanel_Layout(object? sender, LayoutEventArgs e)
    {
        if (_updatingLayout) return;
        _updatingLayout = true;
        contentLayout.SuspendLayout();
        metricsLayout.SuspendLayout();
        try
        {
            float scale = DeviceDpi / 96f;
            int availableWidth = contentPanel.ClientSize.Width - (int)(56 * scale)
                - SystemInformation.VerticalScrollBarWidth;
            bool compact = availableWidth < 1000 * scale || contentPanel.ClientSize.Height < 740 * scale;
            // Luôn giữ ba thẻ trên một hàng; bỏ mô tả phụ khi thiếu diện tích.
            // Không tạo font/control mới trong sự kiện Layout.
            contentPanel.Padding = compact ? new Padding((int)(18 * scale), (int)(12 * scale), (int)(18 * scale), (int)(12 * scale))
                : new Padding((int)(28 * scale), (int)(20 * scale), (int)(28 * scale), (int)(20 * scale));
            var cardPadding = compact ? new Padding((int)(12 * scale), (int)(10 * scale), (int)(12 * scale), (int)(10 * scale))
                : new Padding((int)(22 * scale), (int)(14 * scale), (int)(22 * scale), (int)(14 * scale));
            totalCard.Padding = toppingCard.Padding = stockCard.Padding = cardPadding;
            _fullMetricFont ??= totalValue.Font;
            _fullStockFont ??= stockValue.Font;
            totalValue.Font = toppingValue.Font = compact ? _compactMetricFont : _fullMetricFont;
            stockValue.Font = compact ? _compactStockFont : _fullStockFont;
            totalHint.Visible = toppingHint.Visible = stockHint.Visible = !compact;
            metricsLayout.Margin = new Padding(0, 0, 0, (int)((compact ? 12 : 16) * scale));
            tableBorder.Padding = compact ? new Padding((int)(16 * scale), (int)(14 * scale), (int)(16 * scale), (int)(14 * scale))
                : new Padding((int)(24 * scale), (int)(18 * scale), (int)(24 * scale), (int)(18 * scale));
            contentLayout.RowStyles[0].Height = (compact ? 84 : 108) * scale;
            contentLayout.RowStyles[1].Height = (compact ? 104 : 144) * scale;
            headingLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            catalogLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            catalogLayout.RowStyles[1].Height = (compact ? 68 : 76) * scale;
            contentLayout.MinimumSize = new Size((int)(620 * scale), (int)((compact ? 680 : 880) * scale));
            contentLayout.Height = Math.Max(contentLayout.MinimumSize.Height,
                contentPanel.ClientSize.Height - contentPanel.Padding.Vertical);
            var minimum = new Size(contentLayout.MinimumSize.Width + contentPanel.Padding.Horizontal,
                contentLayout.MinimumSize.Height + contentPanel.Padding.Vertical);
            if (contentPanel.AutoScrollMinSize != minimum) contentPanel.AutoScrollMinSize = minimum;
        }
        finally
        {
            metricsLayout.ResumeLayout(true);
            contentLayout.ResumeLayout(true);
            _updatingLayout = false;
        }
    }

    public void ShowLoading()
    {
        SetLoading(true);
        _items = Array.Empty<InventoryItemDto>();
        inventoryGrid.DataSource = null;
        totalValue.Text = toppingValue.Text = "—";
        catalogSubtitle.Text = "Đang tải danh sách hàng hóa…";
        sampleNote.ForeColor = AppTheme.Colors.TextMuted;
        sampleNote.Text = "Đang tải hàng hóa từ database…";
    }

    public void ShowInventory(InventoryDto data)
    {
        int? selectedCategory = (categoryComboBox.SelectedItem as InventoryCategoryDto)?.Id;
        _items = data.Items;
        totalValue.Text = data.Items.Count.ToString("N0");
        toppingValue.Text = data.Items.Count(item => item.CategoryId == -1).ToString("N0");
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
        totalValue.Text = toppingValue.Text = "—";
        catalogSubtitle.Text = "Không thể tải dữ liệu · Nhấn Làm mới để thử lại";
        inventoryGrid.DataSource = null;
        SetLoading(false);
        sampleNote.ForeColor = AppTheme.Colors.RedAccent;
        sampleNote.Text = message;
    }

    private void SetLoading(bool loading)
    {
        _loading = loading;
        refreshButton.Enabled = !loading;
        refreshButton.Text = loading ? "Đang tải…" : "Làm mới";
        searchTextBox.Enabled = !loading;
        categoryComboBox.Enabled = !loading;
    }

    private void ApplyFilters()
    {
        if (_loading || _bindingCategories) return;
        string query = searchTextBox.Text.Trim();
        int? categoryId = (categoryComboBox.SelectedItem as InventoryCategoryDto)?.Id;
        var visibleItems = _items.Where(item => (!categoryId.HasValue || item.CategoryId == categoryId)
            && (query.Length == 0 || item.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || item.Code.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();
        inventoryGrid.DataSource = visibleItems;
        inventoryGrid.ClearSelection();
        sampleNote.ForeColor = AppTheme.Colors.TextMuted;
        string count = _items.Count == 0 ? "Chưa có hàng hóa" : visibleItems.Count == 0 ? "Không tìm thấy hàng hóa"
            : $"{visibleItems.Count}/{_items.Count} hàng hóa";
        catalogSubtitle.Text = count + " · Sản phẩm và topping từ thực đơn";
        sampleNote.Text = count + " · Mã SP/TP theo ID. “—”: dữ liệu chưa có trong database.\r\n"
            + "Chưa lưu đơn vị, giá nhập, tồn kho và tồn tối thiểu. Thêm/sửa/xóa chưa triển khai.";
    }

    private void InventoryGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != stockColumn.Index) return;
        if (inventoryGrid.Rows[e.RowIndex].DataBoundItem is not InventoryItemDto item) return;

        bool lowStock = item.Stock.HasValue && item.MinimumStock.HasValue && item.Stock.Value < item.MinimumStock.Value;
        e.CellStyle.ForeColor = lowStock ? AppTheme.Colors.RedAccent : AppTheme.Colors.TextPrimary;
        e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        e.CellStyle.Font = lowStock ? nameColumn.DefaultCellStyle.Font : inventoryGrid.DefaultCellStyle.Font;
    }

    private void AdminNavigation_OverviewRequested(object? sender, EventArgs e) => OverviewRequested?.Invoke(this, e);
    private void AccountBar_LogoutRequested(object? sender, EventArgs e) => LogoutRequested?.Invoke(this, e);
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
