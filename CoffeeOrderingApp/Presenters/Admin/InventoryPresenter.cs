using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Presenters;

public sealed class InventoryPresenter : IDisposable
{
    private readonly IInventoryView _view;
    private readonly InventoryService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private IReadOnlyList<InventoryCategoryDto> _categories = Array.Empty<InventoryCategoryDto>();
    private bool _isLoading, _isMutating, _disposed;

    public event EventHandler? InventoryChanged;

    public InventoryPresenter(IInventoryView view, InventoryService service)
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
            var data = await _service.LoadAsync(_lifetime.Token);
            _categories = data.Categories;
            if (!_disposed) _view.ShowInventory(data);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Inventory load failed: {0}", ex);
            if (!_disposed)
                _view.ShowLoadError("Không thể tải hàng hóa. Vui lòng kiểm tra database và nhấn Làm mới để thử lại.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void OnAddRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading || _isMutating) return;
        if (_categories.Count == 0)
            await LoadAsync();
        if (_disposed) return;

        var request = _view.ShowItemDialog(_categories, existing: null);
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
            InventoryChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Inventory add failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể thêm mặt hàng. Vui lòng thử lại.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private async void OnEditRequested(object? sender, InventoryItemDto item)
    {
        if (_disposed || _isLoading || _isMutating) return;
        var request = _view.ShowItemDialog(_categories, item);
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
            InventoryChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Inventory update failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể cập nhật mặt hàng. Vui lòng thử lại.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private async void OnDeleteRequested(object? sender, InventoryItemDto item)
    {
        if (_disposed || _isLoading || _isMutating) return;
        if (!_view.ConfirmDelete(item)) return;

        _isMutating = true;
        try
        {
            var (success, message) = await _service.SoftDeleteAsync(item.EntityId, item.IsTopping, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            InventoryChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Inventory soft delete failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể xóa mặt hàng. Vui lòng thử lại.", isError: true);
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
