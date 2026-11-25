using CoffeeOrderingApp.Models.DTO;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IInvoicesView
{
    event EventHandler? LoadRequested;
    event EventHandler<(int OrderId, AppEnum.PaymentMethod Method)>? MarkPaidRequested;
    event EventHandler<int>? CancelOrderRequested;
    event EventHandler? ViewClosed;

    void ShowLoading();
    void ShowInvoices(AdminInvoicesDto data);
    void ShowLoadError(string message);
    void ShowFeedbackMessage(string message, bool isError = false);
}
