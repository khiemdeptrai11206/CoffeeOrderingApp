using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public class LoginPresenter
{
    private readonly ILoginView _view;

    public LoginPresenter(ILoginView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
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
        string password = _view.Password ?? string.Empty;

        // 1. Kiểm tra validation phía client (Presenter)
        if (string.IsNullOrWhiteSpace(phone))
        {
            _view.ShowErrorMessage("Vui lòng nhập số điện thoại.");
            return;
        }

        if (phone.Length < 9 || !phone.All(char.IsDigit))
        {
            _view.ShowErrorMessage("Số điện thoại không hợp lệ. Vui lòng chỉ nhập các chữ số.");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            _view.ShowErrorMessage("Vui lòng nhập mật khẩu.");
            return;
        }

        if (password.Length < 6)
        {
            _view.ShowErrorMessage("Mật khẩu phải có ít nhất 6 ký tự.");
            return;
        }

        // 2. Bắt đầu xử lý đăng nhập
        _view.SetLoading(true);

        try
        {
            // TODO: Kết nối AuthService / Database Repository để kiểm tra thông tin thực tế
            // Tạm thời xác thực mẫu thành công khi đúng chuẩn
            _view.NavigateToMain(_view.SelectedRole);
        }
        catch (Exception ex)
        {
            _view.ShowErrorMessage($"Đã xảy ra lỗi khi đăng nhập: {ex.Message}");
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
