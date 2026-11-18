using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters.POS;

public sealed class MergeTablesPresenter : IDisposable
{
    private readonly IMergeTablesView _view;
    private readonly MergeTablesService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private IReadOnlyList<MergeTableDto> _tables = Array.Empty<MergeTableDto>();
    private bool _loading;
    private bool _disposed;

    public MergeTablesPresenter(IMergeTablesView view, MergeTablesService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.RefreshRequested += OnLoadRequested;
        _view.SelectionChanged += OnSelectionChanged;
        _view.ViewClosed += OnViewClosed;
    }

    private async void OnLoadRequested(object? sender, EventArgs e) => await LoadAsync();

    public async Task LoadAsync()
    {
        if (_disposed || _loading) return;
        _loading = true;
        try
        {
            _view.SetLoading(true);
            var user = UserSession.CurrentUser;
            if (user == null || user.Role is not (AppEnum.UserRole.Staff or AppEnum.UserRole.Manager))
            {
                ClearData();
                _view.ShowLoadError("Vui lòng đăng nhập bằng tài khoản nhân viên hoặc quản lý để xem bàn đang phục vụ.");
                return;
            }
            var selectedIds = _view.SelectedTableIds;
            var tables = await _service.LoadServingTablesAsync(_lifetime.Token);
            if (_disposed) return;
            if (UserSession.CurrentUser?.Id != user.Id || UserSession.CurrentUser?.Role != user.Role)
            {
                ClearData();
                _view.ShowLoadError("Phiên đăng nhập đã thay đổi. Vui lòng mở lại trang.");
                return;
            }
            _tables = tables;
            _view.ShowTables(tables, selectedIds);
            _view.ShowStatus(tables.Count == 0 ? "Không có bàn đang phục vụ."
                : $"{tables.Count} bàn đang phục vụ · {tables.SelectMany(t => t.Orders).Select(o => o.OrderId).Distinct().Count()} đơn chưa thanh toán");
            UpdatePreview();
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Merge tables load failed: {0}", ex);
            if (!_disposed)
            {
                ClearData();
                _view.ShowLoadError("Không tải được danh sách bàn. Vui lòng kiểm tra database rồi nhấn Làm mới.");
            }
        }
        finally
        {
            _loading = false;
            if (!_disposed) _view.SetLoading(false);
        }
    }

    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        if (!_disposed && !_loading) UpdatePreview();
    }

    private void UpdatePreview()
    {
        var ids = _view.SelectedTableIds.ToHashSet();
        // Bàn chính theo thứ tự hiển thị, không theo thứ tự bấm checkbox.
        var selected = _tables.Where(t => ids.Contains(t.TableId)).ToList();
        var orderLinks = selected.SelectMany(t => t.Orders).ToList();
        var orders = orderLinks.GroupBy(o => o.OrderId).Select(g => g.First()).ToList();
        _view.ShowPreview(new MergePreviewDto(selected.Select(t => t.Code).ToList(),
            selected.FirstOrDefault()?.Code ?? "—", orders.Sum(o => o.Guests), orders.Sum(o => o.Items),
            orders.Sum(o => o.Amount), orders.Count < orderLinks.Count));
    }

    private void ClearData()
    {
        _tables = Array.Empty<MergeTableDto>();
        _view.ShowTables(_tables, Array.Empty<int>());
        UpdatePreview();
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.RefreshRequested -= OnLoadRequested;
        _view.SelectionChanged -= OnSelectionChanged;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
