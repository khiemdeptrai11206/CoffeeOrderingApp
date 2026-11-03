using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Controllers;

public class AuthController
{
    private readonly LoginModel _model;

    private readonly LoginPage _view;

    public AuthController()
    {
        _model = new LoginModel();

        _view = new LoginPage(_model);

        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        _view.RoleChanged += OnRoleChanged;
    }

    private void OnRoleChanged(string role)
    {
        _model.SelectedRole = role;
    }

    public void Run()
    {
        Application.Run(_view);
    }
}