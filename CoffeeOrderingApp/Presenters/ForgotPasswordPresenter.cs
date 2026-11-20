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
        _view.PasswordChanged += OnPasswordChanged;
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

    private void OnPasswordChanged(object? sender, EventArgs e)
    {
        var rules = CheckNewPassword(_view.NewPassword, _view.ConfirmPassword);
        _view.UpdatePasswordRequirements(rules.MinLength, rules.Uppercase,
            rules.Digit, rules.ConfirmationMatches);
    }

    private void OnResetPasswordClicked(object? sender, EventArgs e)
    {
        var rules = CheckNewPassword(_view.NewPassword, _view.ConfirmPassword);
        if (!rules.MinLength || !rules.Uppercase || !rules.Digit || !rules.ConfirmationMatches)
        {
            _view.ShowErrorMessage("Mật khẩu chưa đủ điều kiện hoặc ô xác nhận chưa khớp.");
            return;
        }

        _view.SetLoading(true);
        try
        {
            var (success, message) = _authService.resetPassword(_view.Phone, _view.NewPassword);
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

    private static (bool MinLength, bool Uppercase, bool Digit, bool ConfirmationMatches)
        CheckNewPassword(string password, string confirmation)
    {
        bool minLength = password.Length >= 8;
        bool uppercase = password.Any(char.IsUpper);
        bool digit = password.Any(char.IsDigit);
        bool matches = password.Length > 0 &&
                       string.Equals(password, confirmation, StringComparison.Ordinal);
        return (minLength, uppercase, digit, matches);
    }
}
