using System.Text;
using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Presenters;

public sealed class UserStatsPresenter : IDisposable
{
    private readonly IUserStatsView _view;
    private readonly UserStatsService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private UserStatsDto? _lastStats;
    private bool _isLoading, _disposed;

    public UserStatsPresenter(IUserStatsView view, UserStatsService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.ExportRequested += OnExportRequested;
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
            _lastStats = data;
            if (!_disposed) _view.ShowUserStats(data);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("UserStats load failed: {0}", ex);
            if (!_disposed)
                _view.ShowLoadError("Không thể tải thống kê người dùng. Vui lòng nhấn Làm mới để thử lại.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private void OnExportRequested(object? sender, EventArgs e)
    {
        if (_disposed || _lastStats is not { } stats) return;
        try
        {
            string? path = _view.SelectExportPath($"ThongKeNguoiDung_{DateTime.Now:yyyyMMdd}.csv");
            if (path is null) return;

            var csv = new StringBuilder();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Ngày xuất,{DateTime.Now:dd/MM/yyyy HH:mm}");
            csv.AppendLine(FormattableString.Invariant($"Tổng tài khoản,{stats.TotalUsers}"));
            csv.AppendLine(FormattableString.Invariant($"Khách hàng thành viên,{stats.CustomerCount}"));
            csv.AppendLine(FormattableString.Invariant($"Đang hoạt động,{stats.ActiveCount}"));
            csv.AppendLine(FormattableString.Invariant($"Tổng điểm tích lũy,{stats.TotalPoints}"));
            csv.AppendLine(FormattableString.Invariant($"Tổng chi tiêu (VND),{stats.TotalSpent}"));
            csv.AppendLine();
            csv.AppendLine("Họ và tên,Số điện thoại,Vai trò,Ngày tham gia,Điểm tích lũy,Số đơn mua,Tổng chi tiêu (VND),Trạng thái");

            foreach (var u in stats.Users)
            {
                csv.AppendLine(FormattableString.Invariant(
                    $"\"{EscapeCsv(u.Name)}\",\"{EscapeCsv(u.Phone)}\",\"{EscapeCsv(u.RoleText)}\",{u.CreatedAt:dd/MM/yyyy},{u.Points},{u.PaidOrderCount},{u.TotalSpent},\"{EscapeCsv(u.StatusText)}\""));
            }

            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            _view.ShowInfoMessage("Đã xuất thống kê người dùng ra CSV thành công!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("UserStats export failed: {0}", ex);
            _view.ShowErrorMessage("Không thể lưu tệp CSV. Vui lòng đóng tệp nếu đang mở.");
        }
    }

    private static string EscapeCsv(string value)
    {
        string text = value ?? string.Empty;
        if (text.TrimStart() is [char first, ..] && first is ('=' or '+' or '-' or '@'))
            text = "'" + text;
        return text.Replace("\"", "\"\"");
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.ExportRequested -= OnExportRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
