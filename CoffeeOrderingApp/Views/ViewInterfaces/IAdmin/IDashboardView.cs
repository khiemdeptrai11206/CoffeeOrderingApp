using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IDashboardView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;

    void ShowOverview(DashboardOverviewDto data);
    void ShowErrorMessage(string message);
}
