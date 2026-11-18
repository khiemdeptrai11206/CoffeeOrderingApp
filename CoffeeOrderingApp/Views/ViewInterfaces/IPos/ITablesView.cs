using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface ITablesView
{
    event EventHandler<int>? FloorSelected;
    event EventHandler<TableDto>? TableSelected;

    void DisplayFloors(List<FloorDto> floors, int selectedFloorId);
    void DisplayTables(List<TableDto> tables);
    void ShowTableOccupied(string message);
}
