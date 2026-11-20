using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IConfirmOrderView
{
    event EventHandler? BackClicked;
    event EventHandler? SaveAndSendClicked;
    event EventHandler<CartItemDto>? ItemDeleteClicked;

    void SetOrderSummary(string tableName, int guestCount, string staffName, string timeText, int totalItemCount, decimal grandTotal);
    void DisplayOrderItems(List<CartItemDto> items, string? note);
    void ShowMessage(string message, bool isError = false);
}
