using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : Form, ITablesView
{
    private ITablesView _tablesViewImplementation;
    public event EventHandler<TableLayoutData>? TableSelected;
    public event EventHandler? LogoutClicked;

    public TablesPage()
    {
        InitializeComponent();

        floorCanvas.TableClicked +=
            (s, data) => TableSelected?.Invoke(this, data);

        topBar.LogoutClicked +=
            (s, e) => LogoutClicked?.Invoke(this, EventArgs.Empty);
    }

    public void DisplayTables(List<TableLayoutData> tables)
    {
        floorCanvas.SetTables(tables);

        int occupied = tables.Count(t => t.IsOccupied);

        legendBox.SetCounts(
            tables.Count - occupied,
            occupied);
    }

    public void DisplayTables(List<Models.TableLayoutData> tables)
    {
        _tablesViewImplementation.DisplayTables(tables);
    }

    public void ShowTableOccupied(string message)
    {
        MessageBox.Show(this, message);
    }
}