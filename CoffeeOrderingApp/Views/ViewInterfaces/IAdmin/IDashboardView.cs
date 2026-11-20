using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IDashboardView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;

    void ShowLoading();
    void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent);
    void ShowLoadError(string message);
}
