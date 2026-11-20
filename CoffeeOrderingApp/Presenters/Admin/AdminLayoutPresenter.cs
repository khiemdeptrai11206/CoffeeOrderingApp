using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters;

// Tài khoản và đăng xuất thuộc Form chung, không phụ thuộc trang đang mở.
public sealed class AdminLayoutPresenter : IDisposable
{
    private readonly IAdminLayoutView _view;
    private readonly AuthService _authService;
    private bool _isLoggingOut, _disposed;

    public AdminLayoutPresenter(IAdminLayoutView view, AuthService authService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _view.LogoutRequested += OnLogoutRequested;
        _view.ViewClosed += OnViewClosed;
    }

    public void LoadProfile()
    {
        if (_disposed) return;
        var user = UserSession.CurrentUser;
        string role = user?.Role switch
        {
            AppEnum.UserRole.Admin => "Quản lý",
            AppEnum.UserRole.Customer => "Khách hàng",
            _ => "—"
        };
        _view.ShowUserProfile(user?.Name ?? "Chưa đăng nhập", role);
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
            System.Diagnostics.Trace.TraceError("Admin logout failed: {0}", ex);
            if (!_disposed) _view.ShowErrorMessage("Không thể đăng xuất. Vui lòng thử lại.");
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LogoutRequested -= OnLogoutRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
