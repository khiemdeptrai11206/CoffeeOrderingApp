using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IInventoryView
{
    event EventHandler? LoadRequested;
    event EventHandler? AddRequested;
    event EventHandler<InventoryItemDto>? EditRequested;
    event EventHandler<InventoryItemDto>? DeleteRequested;
    event EventHandler? ViewClosed;

    InventorySaveRequestDto? ShowItemDialog(IReadOnlyList<InventoryCategoryDto> categories, InventoryItemDto? existing);
    bool ConfirmDelete(InventoryItemDto item);

    void ShowLoading();
    void ShowInventory(InventoryDto data);
    void ShowLoadError(string message);
    void ShowFeedbackMessage(string message, bool isError = false);
}
