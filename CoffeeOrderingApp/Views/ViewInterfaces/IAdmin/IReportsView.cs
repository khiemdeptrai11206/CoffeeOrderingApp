using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IReportsView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;

    void ShowReport(SalesReportDto data);
    void ShowErrorMessage(string message);
}
