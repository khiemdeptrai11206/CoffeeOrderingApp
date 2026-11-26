using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public class ForgotPasswordPresenter
{
    private readonly IForgotPasswordView _view;
    private readonly AuthService _authService;

    public ForgotPasswordPresenter(IForgotPasswordView view, AuthService authService)
    {
        _view = view;
        _authService = authService;
        _view.CheckAccountClicked += OnCheckAccountClicked;
        _view.VerifyOtpClicked += OnVerifyOtpClicked;
        _view.ResetPasswordClicked += OnResetPasswordClicked;
    }

    private void OnCheckAccountClicked(object? sender, EventArgs e)
    {
        string phone = _view.Phone?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(phone))
        {
            _view.ShowErrorMessage("Vui lòng nhập số điện thoại.");
            return;
        }

        if (phone.Length < 9 || !phone.All(char.IsDigit))
        {
            _view.ShowErrorMessage("Số điện thoại không hợp lệ. Vui lòng chỉ nhập số.");
            return;
        }

        _view.SetLoading(true);
        try
        {
            var (success, message) = _authService.SendOTP(phone);
            if (success)
            {
                _view.ShowSuccessMessage(message);
                _view.ShowStep(2);
            }
            else
            {
                _view.ShowErrorMessage(message);
            }
        }
        catch (Exception)
        {
            _view.ShowErrorMessage("Không thể đọc dữ liệu tài khoản. Vui lòng thử lại.");
        }
        finally
        {
            _view.SetLoading(false);
        }
    }

    private void OnVerifyOtpClicked(object? sender, EventArgs e)
    {
        var (success, message) = _authService.SendPassword(_view.Otp);
        if (!success)
        {
            _view.ShowErrorMessage(message);
            return;
        }

        _view.ShowStep(3);
    }

    private void OnResetPasswordClicked(object? sender, EventArgs e)
    {
        string password = _view.NewPassword ?? string.Empty;
        string confirmation = _view.ConfirmPassword ?? string.Empty;

        if (string.IsNullOrEmpty(password))
        {
            _view.ShowErrorMessage("Vui lòng nhập mật khẩu mới.");
            return;
        }

        if (password.Length < 8)
        {
            _view.ShowErrorMessage("Mật khẩu phải có ít nhất 8 ký tự.");
            return;
        }

        if (!string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            _view.ShowErrorMessage("Mật khẩu xác nhận không khớp.");
            return;
        }

        _view.SetLoading(true);
        try
        {
            var (success, message) = _authService.resetPassword(_view.Phone, password);
            if (!success)
            {
                _view.ShowErrorMessage(message);
                return;
            }

            _view.ShowSuccessMessage(message);
            _view.CloseView();
        }
        catch (Exception ex)
        {
            _view.ShowErrorMessage($"Lỗi đặt lại mật khẩu: {ex.Message}");
        }
        finally
        {
            _view.SetLoading(false);
        }
    }
}
