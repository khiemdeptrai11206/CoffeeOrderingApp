using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : UserControl, ITablesView
{
    public event EventHandler<TableDto>? TableSelected;

    public TablesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ApplyFonts();

        floorPanel.TableClicked += (s, data) => TableSelected?.Invoke(this, data);

        btnFloor1.CheckedChanged += OnFloorChecked;
        btnFloor2.CheckedChanged += OnFloorChecked;
        btnFloor3.CheckedChanged += OnFloorChecked;
    }

    private void ApplyFonts()
    {
        lblTitle.Font = AppTheme.Typography.Display(24F);
        lblSubtitle.Font = AppTheme.Typography.Regular(10.5F);
    }

    private void OnFloorChecked(object? sender, EventArgs e)
    {
        foreach (var b in new[] { btnFloor1, btnFloor2, btnFloor3 })
            b.ForeColor = b.Checked ? Color.White : AppTheme.Colors.InkBorder;
    }

    public void DisplayTables(List<TableDto> tables)
    {
        floorPanel.SetTables(tables);

        int occupied = tables.Count(t => t.IsOccupied);

        lblFreeCount.Text = (tables.Count - occupied).ToString();
        lblBusyCount.Text = occupied.ToString();
    }

    public void ShowTableOccupied(string message)
    {
        MessageBox.Show(this, message, "Chi tiết bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
