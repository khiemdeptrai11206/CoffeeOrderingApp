namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IForgotPasswordView
{
    string Phone { get; }
    string Otp { get; }
    string NewPassword { get; }
    string ConfirmPassword { get; }

    event EventHandler CheckAccountClicked;
    event EventHandler VerifyOtpClicked;
    event EventHandler PasswordChanged;
    event EventHandler ResetPasswordClicked;

    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void SetLoading(bool isLoading);
    void ShowStep(int step);
    void UpdatePasswordRequirements(bool minLength, bool uppercase, bool digit, bool matches);
    void CloseView();
}
