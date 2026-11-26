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
        _view.ForgotPasswordClicked += OnForgotPasswordClicked;
        _view.RegisterClicked += OnRegisterClicked;
    }

    public void OnLoginClicked(object? sender, EventArgs e)
    {
        string phone = _view.Phone?.Trim() ?? string.Empty;
        string password = _view.Password?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
        {
            _view.ShowErrorMessage("Tài khoản hoặc mật khẩu không chính xác");
            return;
        }
        if (phone.Length < 9 || !phone.All(char.IsDigit) || password.Length < 8)
        {
            _view.ShowErrorMessage("Tài khoản hoặc mật khẩu không chính xác");
            return;
        }
        _view.SetLoading(true);

        try
        {
            var (success, message, user) = _authService.Authenticate(phone, password);

            if (!success || user == null)
            {
                _view.ShowErrorMessage(message);
                return;
            }

            UserSession.login(user);

            _view.NavigateToMain();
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
        _view.OpenForgotPasswordPage();
    }

    private void OnRegisterClicked(object? sender, EventArgs e)
    {
        _view.OpenRegisterPage();
    }
}
