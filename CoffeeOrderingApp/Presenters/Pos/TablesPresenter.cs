using System.Drawing;
using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class TablesPresenter
{
    private readonly ITablesView _view;
    private readonly List<TableLayoutData> _tables;

    public event EventHandler<TableModel>? OpenTableRequested;
    public event EventHandler? LogoutRequested;

    public TablesPresenter(ITablesView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));

        _tables = GetTables();

        _view.TableSelected += OnTableSelected;
        _view.LogoutClicked += OnLogoutClicked;

        _view.DisplayTables(_tables);
    }

    private void OnTableSelected(object? sender, TableLayoutData data)
    {
        if (data.IsOccupied)
        {
            _view.ShowTableOccupied($"Bàn {data.Id} đang có khách ({data.MinutesOccupied} phút).");
            return;
        }

        var table = new TableModel(
            data.Id,
            data.Seats,
            TableStatus.Available);

        OpenTableRequested?.Invoke(this, table);
    }

    public void MarkTableOccupied(string tableId, int guestCount)
    {
        var existing = _tables.FirstOrDefault(t => t.Id == tableId);
        if (existing != null)
        {
            int index = _tables.IndexOf(existing);
            _tables[index] = existing with
            {
                IsOccupied = true,
                Guests = guestCount,
                MinutesOccupied = 1
            };
            _view.DisplayTables(_tables);
        }
    }

    private void OnLogoutClicked(object? sender, EventArgs e)
    {
        LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    private List<TableLayoutData> GetTables()
    {
        return new List<TableLayoutData>
        {
            new("B01", 2, "round", false, 0, 0, new PointF(158, 178)),
            new("B02", 4, "rect", true, 15, 2, new PointF(312, 325)),
            new("B03", 4, "rect", false, 0, 0, new PointF(148, 482)),
            new("B04", 6, "long", true, 21, 1, new PointF(567, 201)),
            new("B05", 2, "round", false, 0, 0, new PointF(718, 210)),
            new("B06", 4, "rect", false, 0, 0, new PointF(912, 207)),
            new("B07", 4, "rect", true, 30, 1, new PointF(544, 381)),
            new("B08", 8, "long", false, 0, 0, new PointF(744, 394)),
            new("B09", 2, "round", false, 0, 0, new PointF(909, 385)),
            new("B10", 4, "rect", false, 0, 0, new PointF(1165, 187)),
            new("B11", 6, "long", true, 42, 2, new PointF(1183, 332)),
            new("B12", 4, "rect", false, 0, 0, new PointF(1124, 500))
        };
    }
}
