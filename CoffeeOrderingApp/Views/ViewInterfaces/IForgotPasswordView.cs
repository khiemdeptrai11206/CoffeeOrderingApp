namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IForgotPasswordView
{
    string Phone { get; }
    event EventHandler CheckAccountClicked;
    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void SetLoading(bool isLoading);
    void ShowStep(int step);
}
