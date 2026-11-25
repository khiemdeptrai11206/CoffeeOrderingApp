using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Presenters;

public sealed class InvoicesPresenter : IDisposable
{
    private readonly IInvoicesView _view;
    private readonly AdminInvoiceService _service;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _isLoading, _isMutating, _disposed;

    public event EventHandler? OrdersChanged;

    public InvoicesPresenter(IInvoicesView view, AdminInvoiceService service)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _view.LoadRequested += OnLoadRequested;
        _view.MarkPaidRequested += OnMarkPaidRequested;
        _view.CancelOrderRequested += OnCancelOrderRequested;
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
            var data = await _service.LoadAsync(cancellationToken: _lifetime.Token);
            if (!_disposed) _view.ShowInvoices(data);
        }
        catch (OperationCanceledException) when (_disposed) { }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Invoices load failed: {0}", ex);
            if (!_disposed)
                _view.ShowLoadError("Không thể tải danh sách hóa đơn. Nhấn Làm mới để thử lại.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void OnMarkPaidRequested(object? sender, (int OrderId, AppEnum.PaymentMethod Method) args)
    {
        if (_disposed || _isLoading || _isMutating) return;
        _isMutating = true;
        try
        {
            var (success, message) = await _service.MarkPaidAsync(args.OrderId, args.Method, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            OrdersChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Mark paid failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể xác nhận thanh toán.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private async void OnCancelOrderRequested(object? sender, int orderId)
    {
        if (_disposed || _isLoading || _isMutating) return;
        _isMutating = true;
        try
        {
            var (success, message) = await _service.CancelOrderAsync(orderId, _lifetime.Token);
            if (_disposed) return;
            if (!success)
            {
                _view.ShowFeedbackMessage(message, isError: true);
                return;
            }
            await LoadAsync();
            OrdersChanged?.Invoke(this, EventArgs.Empty);
            _view.ShowFeedbackMessage(message, isError: false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Cancel order failed: {0}", ex);
            if (!_disposed)
                _view.ShowFeedbackMessage("Không thể hủy hóa đơn.", isError: true);
        }
        finally
        {
            _isMutating = false;
        }
    }

    private void OnViewClosed(object? sender, EventArgs e) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.LoadRequested -= OnLoadRequested;
        _view.MarkPaidRequested -= OnMarkPaidRequested;
        _view.CancelOrderRequested -= OnCancelOrderRequested;
        _view.ViewClosed -= OnViewClosed;
        _lifetime.Cancel();
        _lifetime.Dispose();
    }
}
