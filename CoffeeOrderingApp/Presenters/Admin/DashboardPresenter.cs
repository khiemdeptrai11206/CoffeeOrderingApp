using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters;

public sealed class DashboardPresenter : IDisposable
{
    private readonly IDashboardView _view;
    private readonly DashboardService _dashboardService;
    private readonly AuthService _authService;
    private bool _isLoading;
    private bool _isLoggingOut;
    private bool _disposed;

    public DashboardPresenter(IDashboardView view, DashboardService dashboardService, AuthService authService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _view.LoadRequested += OnLoadRequested;
        _view.LogoutRequested += OnLogoutRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private async void OnLoadRequested(object? sender, EventArgs e) => await LoadAsync();

    public async Task LoadAsync()
    {
        if (_disposed || _isLoading || _isLoggingOut) return;
        _isLoading = true;
        try
        {
            var user = UserSession.CurrentUser;
            string role = user?.Role switch
            {
                AppEnum.UserRole.Manager => "Quản lý",
                AppEnum.UserRole.Staff => "Nhân viên",
                AppEnum.UserRole.Customer => "Khách hàng",
                _ => "—"
            };
            _view.ShowUserProfile(user?.Name ?? "Chưa đăng nhập", role);
            _view.ShowLoading();

            var data = await _dashboardService.LoadAsync(DateTime.Now);
            // Không cập nhật View nếu đã đóng hoặc đang đăng xuất trong lúc tải.
            if (_disposed || _isLoggingOut) return;
            decimal average = data.OrderCount == 0 ? 0 : data.Revenue / data.OrderCount;
            decimal? growth = data.YesterdayRevenue == 0 ? null
                : (data.Revenue - data.YesterdayRevenue) / data.YesterdayRevenue * 100;
            _view.ShowDashboard(data, average, growth);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Dashboard load failed: {0}", ex);
            if (!_disposed && !_isLoggingOut)
                _view.ShowLoadError("Không thể tải tổng quan bán hàng. Vui lòng kiểm tra kết nối database và mở lại trang.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoggingOut) return;
        _isLoggingOut = true;
        try
        {
            var (success, message) = _authService.logout();
            if (!success)
            {
                _isLoggingOut = false;
                _view.ShowErrorMessage(message);
                return;
            }
            _view.CompleteLogout();
        }
        catch (Exception ex)
        {
            _isLoggingOut = false;
            System.Diagnostics.Trace.TraceError("Dashboard logout failed: {0}", ex);
            if (!_disposed)
                _view.ShowErrorMessage("Không thể đăng xuất. Vui lòng thử lại.");
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.LogoutRequested -= OnLogoutRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
