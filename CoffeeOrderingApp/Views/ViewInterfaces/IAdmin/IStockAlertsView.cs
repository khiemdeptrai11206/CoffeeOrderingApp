using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IStockAlertsView
{
    event EventHandler? LoadRequested;
    event EventHandler<RestockItemRequestDto>? QuickRestockRequested;
    event EventHandler? ViewClosed;

    void ShowAlerts(IReadOnlyList<StockAlertItemDto> items);
    void ShowErrorMessage(string message);
}
