using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

/// <summary>
/// Host UserControl ghép TablesPage + TablesPresenter vào MainLayoutForm.
/// Chịu trách nhiệm điều hướng mở bàn → gọi món.
/// </summary>
public class TablesPageHost : UserControl, ITablesView
{
    // ITablesView
    public event EventHandler<TableDto>? TableSelected;
    public event EventHandler? LogoutClicked;

    private readonly MainLayoutForm _shell;
    private readonly TablesPage _tablesPage;

    public TablesPageHost(MainLayoutForm shell)
    {
        _shell = shell ?? throw new ArgumentNullException(nameof(shell));
        Dock = DockStyle.Fill;

        _tablesPage = new TablesPage { Dock = DockStyle.Fill };
        Controls.Add(_tablesPage);

        // Forward events từ TablesPage ra ngoài
        _tablesPage.TableSelected += (s, t) => TableSelected?.Invoke(this, t);
        _tablesPage.LogoutClicked += (s, e) => LogoutClicked?.Invoke(this, e);
    }

    // ITablesView
    public void DisplayTables(List<TableDto> tables) => _tablesPage.DisplayTables(tables);
    public void ShowTableOccupied(string message) => _tablesPage.ShowTableOccupied(message);
}
