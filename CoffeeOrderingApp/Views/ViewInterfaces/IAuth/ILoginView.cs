namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface ILoginView
{
    string Phone { get; }
    string Password { get; }
    string SelectedRole { get; set; }
    bool RememberMe { get; }

    event EventHandler LoginClicked;
    event Action<string>? RoleChanged;
    event EventHandler ForgotPasswordClicked;
    event EventHandler RegisterClicked;

    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void SetLoading(bool isLoading);
    void NavigateToMain(string userRole);
    void OpenForgotPasswordPage();
    void OpenRegisterPage();
}
