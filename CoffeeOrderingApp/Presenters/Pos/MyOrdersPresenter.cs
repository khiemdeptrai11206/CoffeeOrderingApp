using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Presenters.POS;

public sealed class MyOrdersPresenter : IDisposable
{
    private readonly IMyOrdersView _view;
    private readonly MyOrdersService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private MyOrdersDto? _data;
    private int? _currentActiveOrderId;
    private bool _isLoading;
    private bool _disposed;

    public event EventHandler? OrderCheckedOut;

    public MyOrdersPresenter(IMyOrdersView view, MyOrdersService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.FilterRequested += OnLoadRequested;
        _view.ActiveOrderSelected += OnActiveOrderSelected;
        _view.CheckoutRequested += OnCheckoutRequested;
        _view.ViewClosed += OnViewClosed;
    }

    private async void OnLoadRequested(object? sender, EventArgs e) => await LoadAsync();

    public async Task LoadAsync()
    {
        if (_disposed || _isLoading) return;
        _isLoading = true;
        try
        {
            var user = UserSession.CurrentUser;
            if (user == null)
            {
                _data = null;
                _view.ShowLoadError("Vui lòng đăng nhập để xem đơn hàng của bạn.");
                return;
            }
            int? selectedId = _view.SelectedActiveOrderId;
            _view.ShowUserName(user.Name);
            _view.SetLoading(true);
            var data = await _service.LoadAsync(user.Id, user.Role,
                _view.SelectedPeriod, _view.SearchText, DateTime.Now, _lifetime.Token);
            if (_disposed) return;
            // Nếu người dùng đã đăng xuất trong lúc tải, không hiển thị dữ liệu cũ.
            if (UserSession.CurrentUser?.Id != user.Id)
            {
                _data = null;
                _view.ShowLoadError("Phiên đăng nhập đã thay đổi. Vui lòng mở lại trang.");
                return;
            }
            _data = data;
            _view.ShowOrders(data);
            var activeToDisplay = data.ActiveOrders.FirstOrDefault(o => o.Header.Id == selectedId)
                ?? data.ActiveOrders.FirstOrDefault();
            _currentActiveOrderId = activeToDisplay?.Header.Id;
            _view.ShowActiveOrder(activeToDisplay);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("My orders load failed: {0}", ex);
            _data = null;
            if (!_disposed)
                _view.ShowLoadError("Không thể tải đơn hàng. Vui lòng kiểm tra database và thử lại.");
        }
        finally
        {
            _isLoading = false;
            if (!_disposed) _view.SetLoading(false);
        }
    }

    private void OnActiveOrderSelected(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading || _data == null) return;
        var selected = _data.ActiveOrders.FirstOrDefault(o => o.Header.Id == _view.SelectedActiveOrderId);
        _currentActiveOrderId = selected?.Header.Id;
        _view.ShowActiveOrder(selected);
    }

    private async void OnCheckoutRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading) return;

        int? orderId = _view.SelectedActiveOrderId ?? _currentActiveOrderId;
        if (!orderId.HasValue) return;

        try
        {
            _view.SetLoading(true);
            var (success, message) = await _service.CheckoutOrderAsync(orderId.Value, _lifetime.Token);
            if (_disposed) return;

            if (!success)
            {
                _view.ShowLoadError(message);
                return;
            }

            _view.ShowMessage(message);
            await LoadAsync();
            OrderCheckedOut?.Invoke(this, EventArgs.Empty);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            if (!_disposed)
                _view.ShowLoadError($"Lỗi khi thanh toán: {ex.Message}");
        }
        finally
        {
            if (!_disposed) _view.SetLoading(false);
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.FilterRequested -= OnLoadRequested;
        _view.ActiveOrderSelected -= OnActiveOrderSelected;
        _view.CheckoutRequested -= OnCheckoutRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
