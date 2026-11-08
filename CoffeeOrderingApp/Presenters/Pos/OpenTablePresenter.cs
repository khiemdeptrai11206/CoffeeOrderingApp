using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class OpenTablePresenter
{
    private readonly IOpenTableView _view;
    private readonly TableModel _table;

    public event EventHandler? BackRequested;
    public event EventHandler<TableModel>? TableOpened;

    public OpenTablePresenter(IOpenTableView view, TableModel table)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _table = table ?? throw new ArgumentNullException(nameof(table));

        _view.BackClicked += OnBackClicked;
        _view.ConfirmClicked += OnConfirmClicked;
        _view.GuestCountChanged += OnGuestCountChanged;

        _view.SetTable(_table);
    }

    private void OnGuestCountChanged(object? sender, int newCount)
    {
        if (newCount >= 1)
        {
            _view.SetGuestCount(newCount);
        }
    }

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        _table.Status = TableStatus.Occupied;
        _table.GuestCount = _view.GuestCount;
        _table.OccupiedAt = DateTime.Now;

        _view.ShowMessage($"Mở bàn {_table.Id} thành công cho {_view.GuestCount} khách!");
        TableOpened?.Invoke(this, _table);
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}
