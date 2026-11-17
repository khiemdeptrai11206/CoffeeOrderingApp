namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface ILoginView
{
    string Phone { get; }
    string Password { get; }

    event EventHandler LoginClicked;
    event EventHandler ForgotPasswordClicked;
    event EventHandler RegisterClicked;

    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void SetLoading(bool isLoading);
    void NavigateToMain();
    void OpenForgotPasswordPage();
    void OpenRegisterPage();
}
