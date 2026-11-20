using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public sealed class DashboardPresenter : IDisposable
{
    private readonly IDashboardView _view;
    private readonly DashboardService _dashboardService;
    private bool _isLoading;
    private bool _disposed;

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
            _view.ShowLoading();

            var data = _dashboardService.Load(DateTime.Now);
            if (_disposed) return;
            decimal average = data.OrderCount == 0 ? 0 : data.Revenue / data.OrderCount;
            decimal? growth = data.YesterdayRevenue == 0 ? null
                : (data.Revenue - data.YesterdayRevenue) / data.YesterdayRevenue * 100;
            _view.ShowDashboard(data, average, growth);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Dashboard load failed: {0}", ex);
            if (!_disposed)
                _view.ShowLoadError("Không thể tải tổng quan bán hàng. Vui lòng kiểm tra kết nối database và mở lại trang.");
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
