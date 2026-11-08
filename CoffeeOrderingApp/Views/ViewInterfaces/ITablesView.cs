using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface ITablesView
{
    event EventHandler<TableLayoutData>? TableSelected;
    event EventHandler? LogoutClicked;

    void DisplayTables(List<TableLayoutData> tables);
    void ShowTableOccupied(string message);
}
