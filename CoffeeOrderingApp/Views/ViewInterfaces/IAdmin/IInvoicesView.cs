using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IInvoicesView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;

    void ShowLoading();
    void ShowInvoices(AdminInvoicesDto data);
    void ShowLoadError(string message);
}
