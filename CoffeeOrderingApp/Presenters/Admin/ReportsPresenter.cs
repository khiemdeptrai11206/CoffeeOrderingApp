using System.Text;
using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Presenters;

public sealed class ReportsPresenter : IDisposable
{
    private readonly IReportsView _view;
    private readonly DashboardService _service;
    private SalesReportDto? _lastReport;
    private bool _isLoading, _disposed;

    public ReportsPresenter(IReportsView view, DashboardService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.ExportRequested += OnExportRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    public void Load()
    {
        if (_disposed || _isLoading) return;
        _isLoading = true;
        try
        {
            var data = _service.LoadReport(_view.ReportDate, _view.ReportPeriod);
            _lastReport = data;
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

    private void OnExportRequested(object? sender, EventArgs e)
    {
        if (_disposed || _lastReport is not { } report) return;
        try
        {
            string? path = _view.SelectExportPath($"BaoCao_{report.StartDate:yyyyMMdd}_{report.EndDate:yyyyMMdd}.csv");
            if (path is null) return;

            var csv = new StringBuilder();
            csv.AppendLine("Chỉ số,Giá trị");
            csv.AppendLine($"Từ ngày,{report.StartDate:dd/MM/yyyy}");
            csv.AppendLine($"Đến ngày,{report.EndDate:dd/MM/yyyy}");
            csv.AppendLine(FormattableString.Invariant($"Tổng doanh thu (VND),{report.TotalRevenue}"));
            csv.AppendLine(FormattableString.Invariant($"Số hóa đơn,{report.OrderCount}"));
            csv.AppendLine(FormattableString.Invariant($"Lợi nhuận ước tính (VND),{report.EstimatedProfit}"));
            csv.AppendLine();
            csv.AppendLine("Mặt hàng,Danh mục,Đã bán,Doanh thu (VND),Lợi nhuận (VND)");
            foreach (var item in report.Items)
            {
                csv.AppendLine(FormattableString.Invariant(
                    $"\"{EscapeCsv(item.Name)}\",\"{EscapeCsv(item.CategoryName)}\",{item.SoldQuantity},{item.Revenue},{item.Profit}"));
            }

            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            _view.ShowInfoMessage("Đã xuất báo cáo CSV thành công!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Reports export failed: {0}", ex);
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
    }
}
