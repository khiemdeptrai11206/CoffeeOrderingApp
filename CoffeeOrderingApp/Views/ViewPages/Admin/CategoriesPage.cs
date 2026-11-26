using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class CategoriesPage : UserControl, ICategoriesView
{
    private IReadOnlyList<AdminCategoryItemDto> _categories = Array.Empty<AdminCategoryItemDto>();
    private bool _activated, _loading, _viewClosed;

    public event EventHandler? LoadRequested;
    public event EventHandler? AddRequested;
    public event EventHandler<AdminCategoryItemDto>? EditRequested;
    public event EventHandler<AdminCategoryItemDto>? DeleteRequested;
    public event EventHandler? ViewClosed;

    public CategoriesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;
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
        _categories = Array.Empty<AdminCategoryItemDto>();
        categoriesGrid.Rows.Clear();
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = "Đang tải danh sách danh mục…";
    }

    public void ShowCategories(IReadOnlyList<AdminCategoryItemDto> categories)
    {
        _categories = categories;
        SetLoading(false);
        ApplyFilters();
    }

    public void ShowLoadError(string message)
    {
        _categories = Array.Empty<AdminCategoryItemDto>();
        categoriesGrid.Rows.Clear();
        SetLoading(false);
        subtitleLabel.ForeColor = AppTheme.Colors.RedAccent;
        subtitleLabel.Text = message;
    }

    public AdminCategorySaveRequestDto? ShowCategoryDialog(AdminCategoryItemDto? existing, int suggestedSortOrder)
    {
        using var dialog = new CategoryItemDialog(existing, suggestedSortOrder);
        return dialog.ShowDialog(FindForm() ?? (IWin32Window)this) == DialogResult.OK
            ? dialog.ResultRequest
            : null;
    }

    public bool ConfirmDelete(AdminCategoryItemDto category)
    {
        string warning = category.ProductCount > 0
            ? $"Danh mục \"{category.Name}\" hiện có {category.ProductCount} mặt hàng.\nXóa danh mục này sẽ ẩn luôn các mặt hàng thuộc danh mục khỏi thực đơn.\n\nBạn có chắc chắn muốn xóa?"
            : $"Bạn có chắc chắn muốn xóa danh mục \"{category.Name}\" khỏi thực đơn?";

        var result = MessageBox.Show(
            FindForm() ?? (IWin32Window)this,
            warning,
            "Xác nhận xóa danh mục",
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
        addButton.Enabled = !loading;
        searchTextBox.Enabled = !loading;
    }

    private void ApplyFilters()
    {
        if (_loading) return;
        string query = searchTextBox.Text.Trim();

        var visible = _categories
            .Where(c => query.Length == 0
                || c.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || c.Code.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        categoriesGrid.Rows.Clear();
        foreach (var cat in visible)
        {
            int idx = categoriesGrid.Rows.Add(
                cat.Code,
                cat.Name,
                cat.SortOrder,
                $"{cat.ProductCount} món",
                cat.CreatedAt.ToString("dd/MM/yyyy"),
                "Sửa",
                "Xóa");
            categoriesGrid.Rows[idx].Tag = cat;
        }
        categoriesGrid.ClearSelection();

        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Text = $"Hiển thị {visible.Count}/{_categories.Count} danh mục trong thực đơn";
    }

    private void CategoriesGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_loading || e.RowIndex < 0 || e.RowIndex >= categoriesGrid.Rows.Count) return;
        if (categoriesGrid.Rows[e.RowIndex].Tag is not AdminCategoryItemDto item) return;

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

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }
}
