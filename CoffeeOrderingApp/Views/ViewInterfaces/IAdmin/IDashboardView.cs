using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IDashboardView
{
    event EventHandler? LoadRequested;
    event EventHandler? LogoutRequested;
    event EventHandler? ViewClosed;

    void ShowUserProfile(string name, string role);
    void ShowLoading();
    void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent);
    void ShowLoadError(string message);
    void ShowErrorMessage(string message);
    void CompleteLogout();
}
