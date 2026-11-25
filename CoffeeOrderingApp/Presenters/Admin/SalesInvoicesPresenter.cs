using System.Globalization;
using System.Text;
using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters;

public sealed class SalesInvoicesPresenter : IDisposable
{
    private const int PageSize = 20;
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private readonly ISalesInvoicesView _view;
    private readonly ISalesInvoicesService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly Func<DateTime> _clock;
    private SalesInvoicesReportDto? _report;
    private SalesInvoicePeriod _period;
    private IReadOnlyList<SalesInvoiceRowDto> _filtered = Array.Empty<SalesInvoiceRowDto>();
    private bool _isLoading, _openingDetail, _disposed;

    public SalesInvoicesPresenter(ISalesInvoicesView view, ISalesInvoicesService service, Func<DateTime>? clock = null)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _clock = clock ?? (() => DateTime.Now);
        _view.LoadRequested += OnLoadRequested;
        _view.FilterChanged += OnFilterChanged;
        _view.PageRequested += OnPageRequested;
        _view.DetailRequested += OnDetailRequested;
        _view.ExportRequested += OnExportRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private async void OnLoadRequested(object? sender, EventArgs e) => await LoadAsync();
    private async void OnFilterChanged(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading) return;
        if (_report == null || _period != _view.Filter.Period) await LoadAsync();
        else ShowPage(1);
    }

    public async Task LoadAsync()
    {
        if (_disposed || _isLoading) return;
        _isLoading = true;
        _report = null;
        _filtered = Array.Empty<SalesInvoiceRowDto>();
        try
        {
            _period = _view.Filter.Period;
            _view.ShowLoading();
            var report = await _service.LoadAsync(_period, _clock(), _lifetime.Token);
            if (_disposed) return;
            _report = report;
            ShowPage(1);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Sales invoices load failed: {0}", ex);
            if (!_disposed) _view.ShowLoadError("Không thể tải hóa đơn. Hãy kiểm tra database và nhấn Làm mới để thử lại.");
        }
        finally { _isLoading = false; }
    }

    private void OnPageRequested(object? sender, int page)
    {
        if (!_disposed && !_isLoading) ShowPage(page);
    }

    private void ShowPage(int requestedPage)
    {
        if (_report == null) return;
        var filter = _view.Filter;
        string search = filter.Search.Trim();
        _filtered = _report.Items.Where(i => (!filter.Payment.HasValue || i.Payment == filter.Payment)
            && (!filter.Status.HasValue || i.Status == filter.Status)
            && (search.Length == 0 || new[] { i.Code, i.Customer, i.Channel, i.Cashier }
                .Any(s => s.Contains(search, StringComparison.CurrentCultureIgnoreCase))))
            .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.OrderId).ToList();
        int pageCount = Math.Max(1, (_filtered.Count + PageSize - 1) / PageSize);
        int page = Math.Clamp(requestedPage, 1, pageCount);
        var paid = _filtered.Where(i => i.Status == AppEnum.OrderStatus.Paid).ToList();
        decimal revenue = paid.Sum(i => i.Total);
        _view.ShowInvoices(new SalesInvoicesPageDto(_filtered.Skip((page - 1) * PageSize).Take(PageSize).ToList(),
            _filtered.Count, page, pageCount, revenue, paid.Count, paid.Count == 0 ? 0 : revenue / paid.Count,
            _filtered.Count(i => i.Status == AppEnum.OrderStatus.Cancelled), _report.UpdatedAt, PageSize));
    }

    private async void OnDetailRequested(object? sender, int orderId)
    {
        if (_disposed || _isLoading || _openingDetail || !_filtered.Any(i => i.OrderId == orderId)) return;
        _openingDetail = true;
        try
        {
            var detail = await _service.LoadDetailAsync(orderId, _lifetime.Token);
            if (_disposed) return;
            if (detail == null) _view.ShowErrorMessage("Đơn không còn tồn tại hoặc không còn ở trạng thái có thể tra cứu. Hãy làm mới danh sách.");
            else _view.ShowInvoiceDetail(detail.Invoice.Code, FormatDetail(detail));
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Sales invoice detail failed: {0}", ex);
            if (!_disposed) _view.ShowErrorMessage("Không thể tải chi tiết hóa đơn. Vui lòng thử lại.");
        }
        finally { _openingDetail = false; }
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";
    private static string FormatDetail(SalesInvoiceDetailDto detail)
    {
        var row = detail.Invoice;
        var text = new StringBuilder();
        text.AppendLine(row.Code);
        text.AppendLine($"Ngày tạo: {row.CreatedAt:dd/MM/yyyy HH:mm}");
        text.AppendLine($"{row.Customer} · {row.Channel} · {detail.GuestCount} khách");
        text.AppendLine($"Thu ngân: {row.Cashier}");
        text.AppendLine($"{row.PaymentText} · {row.StatusText}");
        text.AppendLine();
        foreach (var line in detail.Lines)
        {
            text.AppendLine($"{line.Product} ×{line.Quantity} · Đơn giá: {Money(line.UnitPrice)} · Thành tiền: {Money(line.Total)}");
            if (line.Options.Length > 0) text.AppendLine("  " + line.Options);
        }
        text.AppendLine();
        text.AppendLine("Tạm tính: " + Money(detail.Subtotal));
        text.AppendLine("Giảm giá: " + Money(detail.Discount));
        text.AppendLine("Tổng tiền: " + Money(row.Total));
        if (!string.IsNullOrWhiteSpace(detail.Note)) text.AppendLine("Ghi chú: " + detail.Note);
        text.AppendLine();
        text.AppendLine("Bản tra cứu từ đơn hàng; không phải hóa đơn thuế. Ngày hiển thị là ngày tạo đơn.");
        if (row.Status == AppEnum.OrderStatus.Cancelled) text.AppendLine("Đơn đã hủy không được tính vào doanh thu; không có dữ liệu hoàn tiền.");
        return text.ToString();
    }

    private void OnExportRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading || _report == null || _filtered.Count == 0) return;
        try
        {
            var report = _report;
            var items = _filtered.ToArray();
            string? path = _view.SelectExportPath($"HoaDon_{report.Start:yyyyMMdd}_{report.EndExclusive.AddDays(-1):yyyyMMdd}.csv");
            if (path == null || _disposed) return;
            // Xuất tất cả kết quả lọc, không chỉ trang hiện tại; không cập nhật DB.
            File.WriteAllText(path, BuildCsv(items), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Sales invoices export failed: {0}", ex);
            if (!_disposed) _view.ShowErrorMessage("Không thể xuất danh sách. Hãy kiểm tra đường dẫn hoặc đóng tệp nếu đang mở.");
        }
    }

    public static string BuildCsv(IEnumerable<SalesInvoiceRowDto> items)
    {
        static string Cell(string text)
        {
            if (text.TrimStart() is [char first, ..] && (first is '=' or '+' or '-' or '@' || char.IsControl(first))) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        var csv = new StringBuilder("Mã tra cứu,Ngày tạo,Khách hàng,Kênh bán,Thu ngân,Thanh toán,Tổng tiền (VND),Trạng thái\r\n");
        foreach (var i in items)
            csv.AppendLine(string.Join(",", Cell(i.Code), Cell(i.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                Cell(i.Customer), Cell(i.Channel), Cell(i.Cashier), Cell(i.PaymentText),
                i.Total.ToString(CultureInfo.InvariantCulture), Cell(i.StatusText)));
        return csv.ToString();
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.FilterChanged -= OnFilterChanged;
        _view.PageRequested -= OnPageRequested;
        _view.DetailRequested -= OnDetailRequested;
        _view.ExportRequested -= OnExportRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
