using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Presenters.POS;

public class OpenTablePresenter
{
    private readonly IOpenTableView _view;
    private readonly TableDto _table;
    private readonly TableService _tableService;

    public event EventHandler? BackRequested;
    public event EventHandler<TableDto>? TableOpened;

    public OpenTablePresenter(IOpenTableView view, TableDto table)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _table = table ?? throw new ArgumentNullException(nameof(table));
        _tableService = new TableService();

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
        if (_view.GuestCount < 1)
        {
            _view.ShowMessage("Số khách phải từ 1 trở lên.");
            return;
        }

        // Chưa lưu xuống Database ở bước này; chỉ lưu tạm vào TableDto để chuyển sang trang chọn món
        _table.GuestCount = _view.GuestCount;
        _table.Note = string.IsNullOrWhiteSpace(_view.Note) ? null : _view.Note.Trim();

        TableOpened?.Invoke(this, _table);
    }

    private void OnBackClicked(object? sender, EventArgs e)
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}
