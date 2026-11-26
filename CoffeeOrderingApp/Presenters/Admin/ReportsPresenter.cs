using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public sealed class ReportsPresenter : IDisposable
{
    private readonly IReportsView _view;
    private readonly DashboardService _service;
    private bool _isLoading, _disposed;

    public ReportsPresenter(IReportsView view, DashboardService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    public void Load()
    {
        if (_disposed || _isLoading) return;
        _isLoading = true;
        try
        {
            var data = _service.LoadReport();
            if (!_disposed) _view.ShowReport(data);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Reports load failed: {0}", ex);
            if (!_disposed)
                _view.ShowErrorMessage("Không thể tải dữ liệu báo cáo doanh thu.");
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
    }
}
