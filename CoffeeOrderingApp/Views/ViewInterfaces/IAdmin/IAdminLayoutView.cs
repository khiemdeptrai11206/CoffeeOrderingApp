namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IAdminLayoutView
{
    event EventHandler? LogoutRequested;
    event EventHandler? ViewClosed;
    void ShowUserProfile(string name, string role);
    void ShowErrorMessage(string message);
    void CompleteLogout();
}
