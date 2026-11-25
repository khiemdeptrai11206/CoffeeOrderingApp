using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public sealed class DashboardPresenter : IDisposable
{
    private readonly IDashboardView _view;
    private readonly DashboardService _dashboardService;
    private bool _isLoading, _disposed;

    public DashboardPresenter(IDashboardView view, DashboardService dashboardService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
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
            var data = _dashboardService.LoadTodayOverview(DateTime.Today);
            if (!_disposed) _view.ShowOverview(data);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Dashboard overview load failed: {0}", ex);
            if (!_disposed)
                _view.ShowErrorMessage("Không thể tải dữ liệu tổng quan hôm nay.");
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
