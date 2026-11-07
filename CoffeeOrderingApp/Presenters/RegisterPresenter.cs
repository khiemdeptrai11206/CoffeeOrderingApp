using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters;

public class RegisterPresenter
{
    private readonly IRegisterView _view;
    private readonly RegisterService _service;

    public RegisterPresenter(IRegisterView view, RegisterService service)
    {
        _view = view;
        _service = service;
        _view.RegisterClicked += OnRegisterClicked;
    }

    private void OnRegisterClicked(object? sender, EventArgs e)
    {
        var (_, message) = _service.Validate(
            _view.FullName.Trim(), _view.Phone.Trim(), _view.Password);
        _view.ShowMessage(message);
    }
}
