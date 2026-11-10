using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class TablesPresenter
{
    private const int DefaultFloorId = 1;
    private const string BarShape = "pha chế"; // quầy pha chế được canvas tự vẽ, không phải bàn

    private readonly ITablesView _view;
    private readonly TableService _tableService;
    private readonly AuthService _authService;

    public event EventHandler<TableDto>? OpenTableRequested;
    public event EventHandler? LogoutRequested;

    public TablesPresenter(ITablesView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _tableService = new TableService();
        _authService = new AuthService();

        _view.TableSelected += OnTableSelected;
        _view.LogoutClicked += OnLogoutClicked;

        RefreshTables();
    }

    // Đọc lại danh sách bàn từ DB rồi vẽ lại sơ đồ
    public void RefreshTables()
    {
        try
        {
            var tables = _tableService.GetTableByFLoor(DefaultFloorId)
                .Where(t => t.Shape != BarShape)
                .ToList();

            _view.DisplayTables(tables);
        }
        catch (Exception ex)
        {
            _view.ShowTableOccupied($"Không tải được danh sách bàn: {ex.Message}");
        }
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

    private void OnLogoutClicked(object? sender, EventArgs e)
    {
        var(success, message) = _authService.logout();
        if (!success)
        {
            _view.ShowTableOccupied(message);
            return;
        }
        LogoutRequested?.Invoke(this, e);
    }
}
