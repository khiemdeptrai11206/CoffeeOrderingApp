using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface ITablesView
{
    event EventHandler<TableDto>? TableSelected;
    event EventHandler? LogoutClicked;

    void DisplayTables(List<TableDto> tables);
    void ShowTableOccupied(string message);
}
