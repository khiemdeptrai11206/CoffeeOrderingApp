using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IUserStatsView
{
    event EventHandler? LoadRequested;
    event EventHandler? ExportRequested;
    event EventHandler? ViewClosed;

    string? SelectExportPath(string fileName);

    void ShowLoading();
    void ShowUserStats(UserStatsDto data);
    void ShowLoadError(string message);
    void ShowErrorMessage(string message);
    void ShowInfoMessage(string message);
}
