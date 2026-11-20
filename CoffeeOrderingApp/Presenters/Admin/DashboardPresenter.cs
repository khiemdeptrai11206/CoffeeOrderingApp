using System.Text;
using CoffeeOrderingApp.Models.DTO;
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
    private DashboardDto? _report;

    public DashboardPresenter(IDashboardView view, DashboardService dashboardService, AuthService authService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _dashboardService = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _view.LoadRequested += OnLoadRequested;
        _view.ExportRequested += OnExportRequested;
        _view.StockAlertsRequested += OnStockAlertsRequested;
        _view.LogoutRequested += OnLogoutRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    public void Load()
    {
        if (_disposed || _isLoading || _isLoggingOut) return;
        _isLoading = true;
        _report = null;
        try
        {
            var user = UserSession.CurrentUser;
            string role = user?.Role switch
            {
                AppEnum.UserRole.Admin => "Quản lý",
                AppEnum.UserRole.Customer => "Khách hàng",
                _ => "—"
            };
            _view.ShowUserProfile(user?.Name ?? "Chưa đăng nhập", role);
            _view.ShowLoading();

            var data = _dashboardService.Load(_view.ReportDate, _view.ReportPeriod);
            if (_disposed || _isLoggingOut) return;
            decimal average = data.OrderCount == 0 ? 0 : data.Revenue / data.OrderCount;
            decimal? growth = data.PreviousRevenue == 0 ? null
                : (data.Revenue - data.PreviousRevenue) / data.PreviousRevenue * 100;
            _report = data;
            _view.ShowDashboard(data, average, growth);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Dashboard load failed: {0}", ex);
            if (!_disposed && !_isLoggingOut)
                _view.ShowLoadError("Không thể tải báo cáo bán hàng. Vui lòng kiểm tra kết nối database và mở lại trang.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void OnStockAlertsRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoggingOut) return;
        _view.ShowStockAlertsUnavailable("Cơ sở dữ liệu chưa lưu số lượng tồn và ngưỡng tối thiểu.");
    }

    private void OnExportRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading || _isLoggingOut || _report is not { } report) return;
        try
        {
            string? path = _view.SelectExportPath($"BaoCao_{report.StartDate:yyyyMMdd}_{report.EndDate:yyyyMMdd}.csv");
            if (path is null) return;

            var csv = new StringBuilder();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Từ ngày,{report.StartDate:dd/MM/yyyy}");
            csv.AppendLine($"Đến ngày,{report.EndDate:dd/MM/yyyy}");
            csv.AppendLine(FormattableString.Invariant($"Doanh thu (VND),{report.Revenue}"));
            csv.AppendLine(FormattableString.Invariant($"Số hóa đơn,{report.OrderCount}"));
            csv.AppendLine(FormattableString.Invariant($"Doanh thu kỳ trước (VND),{report.PreviousRevenue}"));
            csv.AppendLine();
            csv.AppendLine("Sản phẩm,Đã bán,Doanh thu món (VND)");
            foreach (var product in report.BestSellers)
            {
                string name = product.Name;
                if (name.TrimStart() is [char first, ..] && first is ('=' or '+' or '-' or '@')) name = "'" + name;
                name = name.Replace("\"", "\"\"");
                csv.AppendLine(FormattableString.Invariant($"\"{name}\",{product.Quantity},{product.Revenue}"));
            }
            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Dashboard export failed: {0}", ex);
            _view.ShowErrorMessage("Không thể lưu báo cáo. Bạn hãy kiểm tra đường dẫn hoặc đóng tệp nếu đang mở.");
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
        _view.ExportRequested -= OnExportRequested;
        _view.StockAlertsRequested -= OnStockAlertsRequested;
        _view.LogoutRequested -= OnLogoutRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
