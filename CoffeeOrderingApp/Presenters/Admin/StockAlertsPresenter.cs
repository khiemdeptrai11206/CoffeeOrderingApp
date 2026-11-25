using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Presenters;

public sealed class StockAlertsPresenter : IDisposable
{
    private readonly IStockAlertsView _view;
    private readonly InventoryService _service;
    private bool _disposed;

    public event EventHandler? StockUpdated;

    public StockAlertsPresenter(IStockAlertsView view, InventoryService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.QuickRestockRequested += OnQuickRestockRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    public void Load()
    {
        if (_disposed) return;
        try
        {
            var items = _service.LoadStockAlerts();
            _view.ShowAlerts(items);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("StockAlerts load failed: {0}", ex);
            if (!_disposed)
                _view.ShowErrorMessage("Không thể tải danh sách cảnh báo tồn kho.");
        }
    }

    private void OnQuickRestockRequested(object? sender, RestockItemRequestDto request)
    {
        if (_disposed) return;
        try
        {
            var (success, message, _) = _service.CreateStockReceipt(new[] { request });
            if (!success)
            {
                _view.ShowErrorMessage(message);
                return;
            }

            Load();
            StockUpdated?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Quick restock failed: {0}", ex);
            if (!_disposed)
                _view.ShowErrorMessage("Không thể cập nhật số lượng tồn kho. Vui lòng thử lại.");
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.QuickRestockRequested -= OnQuickRestockRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
