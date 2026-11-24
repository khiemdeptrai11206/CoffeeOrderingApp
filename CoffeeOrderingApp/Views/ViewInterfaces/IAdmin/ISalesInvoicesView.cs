using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface ISalesInvoicesView
{
    SalesInvoicesFilter Filter { get; }
    event EventHandler? LoadRequested;
    event EventHandler? FilterChanged;
    event EventHandler<int>? PageRequested;
    event EventHandler<int>? DetailRequested;
    event EventHandler? ExportRequested;
    event EventHandler? ViewClosed;
    void ShowLoading();
    void ShowInvoices(SalesInvoicesPageDto data);
    void ShowLoadError(string message);
    void ShowErrorMessage(string message);
    void ShowInvoiceDetail(string title, string text);
    string? SelectExportPath(string fileName);
}
