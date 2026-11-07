using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public class ForgotPasswordPresenter
{
    private readonly IForgotPasswordView _view;
    private readonly ForgotPasswordService _service;

    public ForgotPasswordPresenter(IForgotPasswordView view, ForgotPasswordService service)
    {
        _view = view;
        _service = service;
        _view.CheckAccountClicked += OnCheckAccountClicked;
        _view.PasswordChanged += OnPasswordChanged;
        _view.ResetPasswordClicked += OnResetPasswordClicked;
    }

    private void OnCheckAccountClicked(object? sender, EventArgs e)
    {
        _view.SetLoading(true);
        try
        {
            var (success, message) = _service.CheckAccount(_view.Phone);
            if (success)
                _view.ShowStep(2);
            else
                _view.ShowErrorMessage(message);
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

    private void OnPasswordChanged(object? sender, EventArgs e)
    {
        var rules = _service.CheckNewPassword(_view.NewPassword, _view.ConfirmPassword);
        _view.UpdatePasswordRequirements(rules.MinLength, rules.Uppercase,
            rules.Digit, rules.ConfirmationMatches);
    }

    private void OnResetPasswordClicked(object? sender, EventArgs e)
    {
        var rules = _service.CheckNewPassword(_view.NewPassword, _view.ConfirmPassword);
        if (!rules.MinLength || !rules.Uppercase || !rules.Digit || !rules.ConfirmationMatches)
        {
            _view.ShowErrorMessage("Mật khẩu chưa đủ điều kiện hoặc ô xác nhận chưa khớp.");
            return;
        }

        _view.ShowErrorMessage("Chức năng xác minh mã và lưu mật khẩu mới chưa được kết nối.");
    }
}
