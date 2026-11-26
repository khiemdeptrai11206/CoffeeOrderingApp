using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IUserStatsView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;

    void ShowLoading();
    void ShowUserStats(UserStatsDto data);
    void ShowLoadError(string message);
}
