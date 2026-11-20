namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IRegisterView
{
    string FullName { get; }
    string Phone { get; }
    string Password { get; }
    bool ReceiveOffers { get; }

    event EventHandler RegisterClicked;

    void ShowMessage(string message);
    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void CloseView();
}
