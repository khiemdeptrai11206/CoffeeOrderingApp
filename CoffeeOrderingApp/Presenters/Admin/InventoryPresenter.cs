using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public sealed class InventoryPresenter : IDisposable
{
    private readonly IInventoryView _view;
    private readonly InventoryService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _isLoading, _disposed;

    public InventoryPresenter(IInventoryView view, InventoryService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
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

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
