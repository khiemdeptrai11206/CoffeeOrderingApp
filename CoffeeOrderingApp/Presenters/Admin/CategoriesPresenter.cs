using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Presenters;

public sealed class CategoriesPresenter : IDisposable
{
    private readonly ICategoriesView _view;
    private readonly CategoryAdminService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private IReadOnlyList<AdminCategoryItemDto> _items = Array.Empty<AdminCategoryItemDto>();
    private bool _isLoading, _isMutating, _disposed;

    public event EventHandler? CategoriesChanged;

    public CategoriesPresenter(ICategoriesView view, CategoryAdminService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.AddRequested += OnAddRequested;
        _view.EditRequested += OnEditRequested;
        _view.DeleteRequested += OnDeleteRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private async void OnLoadRequested(object? sender, EventArgs e) => await LoadAsync();

    public async Task LoadAsync()
    {
        if (_disposed || _isLoading) return;
        _isLoading = true;
        try
        {
            _view.ShowLoading();
            var items = await _service.LoadAsync(_lifetime.Token);
            _items = items;
            if (!_disposed) _view.ShowCategories(items);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Categories load failed: {0}", ex);
            if (!_disposed)
                _view.ShowLoadError("Không thể tải danh sách danh mục.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void OnAddRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading || _isMutating) return;
        int nextSort = _items.Count > 0 ? _items.Max(x => x.SortOrder) + 1 : 1;
        var request = _view.ShowCategoryDialog(existing: null, suggestedSortOrder: nextSort);
        if (request == null) return;

        _isMutating = true;
        try
        {
            var (success, message) = await _service.AddAsync(request, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            CategoriesChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Category add failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể thêm danh mục. Vui lòng thử lại.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private async void OnEditRequested(object? sender, AdminCategoryItemDto item)
    {
        if (_disposed || _isLoading || _isMutating) return;
        var request = _view.ShowCategoryDialog(existing: item, suggestedSortOrder: item.SortOrder);
        if (request == null) return;

        _isMutating = true;
        try
        {
            var (success, message) = await _service.UpdateAsync(request, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            CategoriesChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Category update failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể cập nhật danh mục. Vui lòng thử lại.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private async void OnDeleteRequested(object? sender, AdminCategoryItemDto item)
    {
        if (_disposed || _isLoading || _isMutating) return;
        if (!_view.ConfirmDelete(item)) return;

        _isMutating = true;
        try
        {
            var (success, message) = await _service.SoftDeleteAsync(item.Id, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            CategoriesChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Category delete failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể xóa danh mục. Vui lòng thử lại.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.AddRequested -= OnAddRequested;
        _view.EditRequested -= OnEditRequested;
        _view.DeleteRequested -= OnDeleteRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
