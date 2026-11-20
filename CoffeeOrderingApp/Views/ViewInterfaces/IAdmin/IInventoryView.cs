using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IInventoryView
{
    event EventHandler? LoadRequested;
    event EventHandler? ViewClosed;
    void ShowLoading();
    void ShowInventory(InventoryDto data);
    void ShowLoadError(string message);
}
