using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IDashboardView
{
    event EventHandler? LoadRequested;
    event EventHandler? ExportRequested;
    event EventHandler? StockAlertsRequested;
    event EventHandler? LogoutRequested;

    DateTime ReportDate { get; }
    DashboardPeriod ReportPeriod { get; }
    string? SelectExportPath(string fileName);
    event EventHandler? ViewClosed;

    void ShowUserProfile(string name, string role);
    void ShowLoading();
    void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent);
    void ShowStockAlertsUnavailable(string reason);
    void ShowLoadError(string message);
    void ShowErrorMessage(string message);
    void CompleteLogout();
}
