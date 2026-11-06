using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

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
