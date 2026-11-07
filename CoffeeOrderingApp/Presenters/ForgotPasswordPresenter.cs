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
}
