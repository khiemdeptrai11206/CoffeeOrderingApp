using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IReportsView
{
    event EventHandler? LoadRequested;
    event EventHandler? ExportRequested;
    event EventHandler? ViewClosed;

    DateTime ReportDate { get; }
    DashboardPeriod ReportPeriod { get; }
    string? SelectExportPath(string fileName);

    void ShowReport(SalesReportDto data);
    void ShowErrorMessage(string message);
    void ShowInfoMessage(string message);
}
