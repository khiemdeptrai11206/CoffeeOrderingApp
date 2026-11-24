using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Presenters.POS;

public sealed class CheckoutPresenter : IDisposable
{
    private readonly ICheckoutView _view;
    private readonly MyOrdersService _service;
    private readonly MyActiveOrderDto _checkout;
    private readonly int _userId;
    private CheckoutMemberDto? _checkoutMember;
    private string? _appliedPhone;
    private bool _isLoading;
    private bool _disposed;

    public event EventHandler? BackRequested;
    public event EventHandler? OrderCheckedOut;

    public CheckoutPresenter(ICheckoutView view, MyOrdersService service, MyActiveOrderDto order, int userId)
    {
        _view = view;
        _service = service;
        _checkout = order;
        _userId = userId;
        _view.ShowCheckout(order);
        _view.CheckoutBackRequested += OnBackRequested;
        _view.MemberRequested += OnMemberRequested;
        _view.PaymentRequested += OnPaymentRequested;
    }

    private void OnBackRequested(object? sender, EventArgs e)
    {
        if (!_disposed && !_isLoading)
            BackRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnMemberRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading) return;

        _checkoutMember = null;
        _appliedPhone = null;
        string phone = _view.MemberPhone;
        if (phone.Length == 0)
        {
            _view.ShowCheckoutMember("");
            return;
        }

        try
        {
            _checkoutMember = _service.FindCheckoutMember(phone);
            _appliedPhone = _checkoutMember == null ? null : phone;
            _view.ShowCheckoutMember(_checkoutMember == null
                ? "Không tìm thấy thành viên đang hoạt động."
                : $"Thành viên: {_checkoutMember.Name}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Checkout member lookup failed: {0}", ex);
            _view.ShowPaymentError("Không thể tra cứu thành viên. Vui lòng thử lại.");
        }
    }

    private void OnPaymentRequested(object? sender, EventArgs e)
    {
        if (_disposed || _isLoading) return;

        if (UserSession.CurrentUser?.Id is not int userId || userId != _userId)
        {
            _view.ShowPaymentError("Phiên đăng nhập đã thay đổi.");
            return;
        }

        string phone = _view.MemberPhone;
        if (phone.Length > 0 && phone != _appliedPhone)
        {
            _view.ShowPaymentError("Bấm Áp dụng để xác nhận số điện thoại thành viên.");
            return;
        }

        var header = _checkout.Header;
        var request = new CheckoutRequestDto(header.Id, header.Total, _view.SelectedPaymentMethod,
            _view.CashReceived, phone.Length == 0 ? null : _checkoutMember?.Id);
        _isLoading = true;
        try
        {
            var (success, message) = _service.CheckoutOrder(userId, request);
            if (!success)
            {
                _view.ShowPaymentError(message);
                return;
            }

            OrderCheckedOut?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.TraceError("Checkout failed: {0}", ex);
            if (!_disposed)
                _view.ShowPaymentError("Không thể hoàn tất thanh toán. Vui lòng kiểm tra lại đơn hàng.");
        }
        finally
        {
            _isLoading = false;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.CheckoutBackRequested -= OnBackRequested;
        _view.MemberRequested -= OnMemberRequested;
        _view.PaymentRequested -= OnPaymentRequested;
    }
}
