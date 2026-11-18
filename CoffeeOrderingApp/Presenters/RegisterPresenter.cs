using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public class RegisterPresenter
{
    private readonly IRegisterView _view;
    private readonly AuthService _service;

    public RegisterPresenter(IRegisterView view, AuthService service)
    {
        _view = view;
        _service = service;
        _view.RegisterClicked += OnRegisterClicked;
    }

    private void OnRegisterClicked(object? sender, EventArgs e)
    {
        string fullName = _view.FullName?.Trim() ?? string.Empty;
        string phone = _view.Phone?.Trim() ?? string.Empty;
        string password = _view.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            _view.ShowErrorMessage("Vui lòng nhập họ và tên.");
            return;
        }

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

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            _view.ShowErrorMessage("Mật khẩu phải có ít nhất 8 ký tự.");
            return;
        }

        var (success, message) = _service.Register(fullName, phone, password);
        if (!success)
        {
            _view.ShowErrorMessage(message);
            return;
        }

        _view.ShowSuccessMessage(message);
        _view.CloseView();
    }
}
