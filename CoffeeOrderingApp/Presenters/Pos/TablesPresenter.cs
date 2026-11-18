using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class TablesPresenter
{
    private const string BarShape = "pha chế"; // quầy pha chế được canvas tự vẽ, không phải bàn

    private readonly ITablesView _view;
    private readonly TableService _tableService;

    private List<FloorDto> _floors = new();
    private int _selectedFloorId = 1;

    public event EventHandler<TableDto>? OpenTableRequested;

    public TablesPresenter(ITablesView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _tableService = new TableService();

        _view.FloorSelected += OnFloorSelected;
        _view.TableSelected += OnTableSelected;

        InitData();
    }

    private void InitData()
    {
        try
        {
            _floors = _tableService.GetAllFloors();
            if (_floors.Count > 0 && !_floors.Any(f => f.Id == _selectedFloorId))
            {
                _selectedFloorId = _floors[0].Id;
            }

            _view.DisplayFloors(_floors, _selectedFloorId);
            RefreshTables();
        }
        catch (Exception ex)
        {
            _view.ShowTableOccupied($"Không tải được dữ liệu tầng: {ex.Message}");
        }
    }

    public void RefreshTables()
    {
        try
        {
            _floors = _tableService.GetAllFloors();
            if (_floors.Count > 0)
            {
                if (!_floors.Any(f => f.Id == _selectedFloorId))
                {
                    _selectedFloorId = _floors[0].Id;
                }
                _view.DisplayFloors(_floors, _selectedFloorId);
            }

            var tables = _tableService.GetTableByFLoor(_selectedFloorId)
                .Where(t => t.Shape != BarShape)
                .ToList();

            _view.DisplayTables(tables);
        }
        catch (Exception ex)
        {
            _view.ShowTableOccupied($"Không tải được danh sách bàn: {ex.Message}");
        }
    }

    private void OnFloorSelected(object? sender, int floorId)
    {
        if (_selectedFloorId == floorId) return;

        _selectedFloorId = floorId;
        RefreshTables();
    }

    private void OnTableSelected(object? sender, TableDto table)
    {
        if (table.IsOccupied)
        {
            _view.ShowTableOccupied($"{table.Name} đang có khách ({table.MinutesOccupied} phút).");
            return;
        }

        OpenTableRequested?.Invoke(this, table);
    }
}
