using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Presenters;

public class LoginPresenter
{
    private readonly ILoginView _view;
    private readonly AuthService _authService;

    public LoginPresenter(ILoginView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _authService = new AuthService();
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        _view.LoginClicked += OnLoginClicked;
        _view.RoleChanged += OnRoleChanged;
        _view.ForgotPasswordClicked += OnForgotPasswordClicked;
        _view.RegisterClicked += OnRegisterClicked;
    }

    private void OnRoleChanged(string role)
    {
        // Có thể áp dụng validation riêng hoặc cấu hình theo role
    }

    private void OnLoginClicked(object? sender, EventArgs e)
    {
        string phone = _view.Phone?.Trim() ?? string.Empty;
        string password = _view.Password?.Trim() ?? string.Empty;

        // Nếu để trống (nhấn ĐĂNG NHẬP trực tiếp), tự động chuyển nhanh vào TablesPage
        if (string.IsNullOrWhiteSpace(phone) && string.IsNullOrWhiteSpace(password))
        {
            _view.NavigateToMain(_view.SelectedRole);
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
        if (string.IsNullOrWhiteSpace(password))
        {
            _view.ShowErrorMessage("Vui lòng nhập mật khẩu.");
            return;
        }
        if (password.Length < 8)
        {
            _view.ShowErrorMessage("Mật khẩu phải có ít nhất 8 ký tự.");
            return;
        }
        _view.SetLoading(true);

        try
        {
            var (success, message, user) = _authService.Authenticate(phone, password, _view.SelectedRole);

            if (!success || user == null)
            {
                _view.ShowErrorMessage(message);
                return;
            }

            UserSession.login(user);

            _view.NavigateToMain(_view.SelectedRole);
        }
        catch (Exception ex)
        {
            _view.ShowErrorMessage(ex.Message);
        }
        finally
        {
            _view.SetLoading(false);
        }
    }

    private void OnForgotPasswordClicked(object? sender, EventArgs e)
    {
        _view.ShowSuccessMessage("Vui lòng liên hệ quản trị viên quầy để được cấp lại mật khẩu.");
    }

    private void OnRegisterClicked(object? sender, EventArgs e)
    {
        _view.ShowSuccessMessage("Chức năng đăng ký tài khoản mới đang được phát triển.");
    }
}
