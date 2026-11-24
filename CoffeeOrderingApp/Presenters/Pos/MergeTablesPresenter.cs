using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters.POS;

// Gộp bàn cho nhóm đông: chọn các bàn trống, nhập số khách, rồi chuyển sang gọi món với 1 đơn chung.
public sealed class MergeTablesPresenter : IDisposable
{
    private readonly IMergeTablesView _view;
    private readonly MergeTablesService _service;
    private IReadOnlyList<MergeTableDto> _tables = Array.Empty<MergeTableDto>();
    private bool _loading;
    private bool _disposed;

    // Đơn gộp đã sẵn sàng: host chuyển sang trang gọi món. Bàn chính = Id, tất cả bàn trong GroupTableIds.
    public event EventHandler<TableDto>? TableMerged;

    public MergeTablesPresenter(IMergeTablesView view, MergeTablesService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.RefreshRequested += OnLoadRequested;
        _view.SelectionChanged += OnSelectionChanged;
        _view.MergeRequested += OnMergeRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    private static bool CanUse() =>
        UserSession.CurrentUser is { Role: AppEnum.UserRole.Customer or AppEnum.UserRole.Admin };

    public void Load()
    {
        if (_disposed || _loading) return;
        _loading = true;
        try
        {
            _view.SetLoading(true);
            var user = UserSession.CurrentUser;
            if (user == null || user.Role is not (AppEnum.UserRole.Customer or AppEnum.UserRole.Admin))
            {
                ClearData();
                _view.ShowLoadError("Vui lòng đăng nhập để ghép bàn.");
                return;
            }
            var selectedIds = _view.SelectedTableIds;
            var tables = _service.LoadFreeTables();
            if (_disposed) return;
            if (UserSession.CurrentUser?.Id != user.Id || UserSession.CurrentUser?.Role != user.Role)
            {
                ClearData();
                _view.ShowLoadError("Phiên đăng nhập đã thay đổi. Vui lòng mở lại trang.");
                return;
            }
            _tables = tables;
            _view.ShowTables(tables, selectedIds);
            _view.ShowStatus(tables.Count < 2
                ? "Cần ít nhất 2 bàn trống để gộp."
                : $"{tables.Count} bàn trống · chọn từ 2 bàn để gộp cho nhóm đông.");
            UpdatePreview();
        }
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

    private List<MergeTableDto> SelectedTables()
    {
        var ids = _view.SelectedTableIds.ToHashSet();
        // Bàn chính theo thứ tự hiển thị, không theo thứ tự bấm.
        return _tables.Where(t => ids.Contains(t.TableId)).ToList();
    }

    private void UpdatePreview()
    {
        var selected = SelectedTables();
        _view.ShowPreview(new MergePreviewDto(selected.Select(t => t.Code).ToList(),
            selected.FirstOrDefault()?.Code ?? "—", selected.Sum(t => t.Capacity)));
    }

    private void OnMergeRequested(object? sender, EventArgs e)
    {
        if (_disposed || _loading) return;
        try
        {
            if (!CanUse())
            {
                _view.ShowMessage("Vui lòng đăng nhập để ghép bàn.", true);
                return;
            }
            var selected = SelectedTables();
            if (selected.Count < 2)
            {
                _view.ShowMessage("Chọn ít nhất 2 bàn để gộp.", true);
                return;
            }
            if (_view.GuestCount < 1)
            {
                _view.ShowMessage("Số khách phải từ 1 trở lên.", true);
                return;
            }
            var (ok, message) = _service.CheckTablesFree(selected.Select(t => t.TableId).ToList());
            if (!ok)
            {
                _view.ShowMessage(message, true);
                Load();
                return;
            }
            var main = selected[0];
            var note = string.IsNullOrWhiteSpace(_view.Note) ? null : _view.Note!.Trim();
            TableMerged?.Invoke(this, new TableDto
            {
                Id = main.TableId,
                Name = string.Join(" + ", selected.Select(t => t.Code)),
                FloorId = main.FloorId,
                Capacity = selected.Sum(t => t.Capacity),
                GuestCount = _view.GuestCount,
                Note = note,
                GroupTableIds = selected.Select(t => t.TableId).ToList()
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Merge tables failed: {0}", ex);
            _view.ShowMessage("Không thể gộp bàn. Vui lòng thử lại.", true);
        }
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
        _view.MergeRequested -= OnMergeRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
