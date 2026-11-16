using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOpenTableView
{
    
    int TableId { get; }
    int GuestCount { get; }
    string Note { get; }
    
    event EventHandler? BackClicked;
    event EventHandler? ConfirmClicked;

    event EventHandler<int>? GuestCountChanged;
    
    void SetTable(TableDto table);
    void SetGuestCount(int count);
    void ShowMessage(string message);
}
