using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOpenTableView
{
    event EventHandler? BackClicked;
    event EventHandler? ConfirmClicked;

    event EventHandler<int>? GuestCountChanged;

    int TableId { get; }
    int GuestCount { get; }
    string Note { get; }

    void SetTable(TableDto table);
    void SetGuestCount(int count);
    void ShowMessage(string message);
}
