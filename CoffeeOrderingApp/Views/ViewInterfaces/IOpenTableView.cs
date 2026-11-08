using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOpenTableView
{
    event EventHandler? BackClicked;
    event EventHandler? ConfirmClicked;

    event EventHandler<int>? GuestCountChanged;

    string TableId { get; }
    int GuestCount { get; }
    string Note { get; }

    void SetTable(TableModel table);
    void SetGuestCount(int count);
    void ShowMessage(string message);
}
