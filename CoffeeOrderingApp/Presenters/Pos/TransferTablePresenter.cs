using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public sealed class TransferTablePresenter : IDisposable
{
    private readonly ITransferTableView _view;
    private readonly TransferTableService _service;
    private IReadOnlyList<ServingTableDto> _sourceTables = Array.Empty<ServingTableDto>();
    private IReadOnlyList<FreeTableDto> _freeTables = Array.Empty<FreeTableDto>();
    private bool _loading;
    private bool _disposed;

    public event EventHandler? TransferCompleted;

    public TransferTablePresenter(ITransferTableView view, TransferTableService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.RefreshRequested += OnLoadRequested;
        _view.SelectionChanged += OnSelectionChanged;
        _view.ConfirmRequested += OnConfirmRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private void OnLoadRequested(object? sender, EventArgs e) => Load();

    public void Load()
    {
        if (_disposed || _loading) return;
        _loading = true;
        try
        {
            _view.SetLoading(true);
            var user = UserSession.CurrentUser;
            if (user == null)
            {
                ClearData();
                _view.ShowLoadError("Vui lòng đăng nhập để chuyển bàn.");
                return;
            }

            int? prevSourceId = _view.SelectedSourceTableId;
            int? prevDestId = _view.SelectedDestinationTableId;

            var sources = _service.LoadServingTablesForUser(user.Id, user.Role);
            var frees = _service.LoadFreeTables();
            if (_disposed) return;

            _sourceTables = sources;
            _freeTables = frees;

            int? selectedSourceId = sources.Any(s => s.TableId == prevSourceId)
                ? prevSourceId
                : sources.FirstOrDefault()?.TableId;

            int? selectedDestId = frees.Any(f => f.TableId == prevDestId)
                ? prevDestId
                : frees.FirstOrDefault()?.TableId;

            _view.ShowTables(sources, selectedSourceId, frees, selectedDestId);

            if (sources.Count == 0)
            {
                _view.ShowStatus("Bạn hiện không có bàn nào đang được phục vụ.");
            }
            else if (frees.Count == 0)
            {
                _view.ShowStatus("Hiện không còn bàn trống nào để chuyển sang.");
            }
            else
            {
                _view.ShowStatus($"Bạn có {sources.Count} bàn đang phục vụ · Quán còn {frees.Count} bàn trống.");
            }

            UpdateSummary();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Transfer tables load failed: {0}", ex);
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
        if (!_disposed && !_loading)
            UpdateSummary();
    }

    private void UpdateSummary()
    {
        var src = _sourceTables.FirstOrDefault(s => s.TableId == _view.SelectedSourceTableId);
        var dst = _freeTables.FirstOrDefault(f => f.TableId == _view.SelectedDestinationTableId);
        _view.ShowSummary(src, dst);
    }

    private void OnConfirmRequested(object? sender, EventArgs e)
    {
        if (_disposed || _loading) return;

        var user = UserSession.CurrentUser;
        if (user == null)
        {
            _view.ShowMessage("Vui lòng đăng nhập để chuyển bàn.", isError: true);
            return;
        }

        int? fromId = _view.SelectedSourceTableId;
        int? toId = _view.SelectedDestinationTableId;

        if (!fromId.HasValue)
        {
            _view.ShowMessage("Vui lòng chọn bàn đang phục vụ của bạn cần chuyển.", isError: true);
            return;
        }

        if (!toId.HasValue)
        {
            _view.ShowMessage("Vui lòng chọn bàn trống mới muốn chuyển đến.", isError: true);
            return;
        }

        try
        {
            _view.SetLoading(true);
            var (ok, message) = _service.TransferTable(user.Id, user.Role, fromId.Value, toId.Value);
            if (_disposed) return;

            if (!ok)
            {
                _view.ShowMessage(message, isError: true);
                _view.SetLoading(false);
                Load();
                return;
            }

            _view.ShowMessage(message, isError: false);
            TransferCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Transfer table failed: {0}", ex);
            if (!_disposed)
                _view.ShowMessage($"Không thể chuyển bàn: {ex.Message}", isError: true);
        }
        finally
        {
            if (!_disposed) _view.SetLoading(false);
        }
    }

    private void ClearData()
    {
        _sourceTables = Array.Empty<ServingTableDto>();
        _freeTables = Array.Empty<FreeTableDto>();
        _view.ShowTables(_sourceTables, null, _freeTables, null);
        _view.ShowSummary(null, null);
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.RefreshRequested -= OnLoadRequested;
        _view.SelectionChanged -= OnSelectionChanged;
        _view.ConfirmRequested -= OnConfirmRequested;
        _view.ViewClosed -= OnViewClosed;
    }
}
