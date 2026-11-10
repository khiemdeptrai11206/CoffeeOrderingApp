using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : Form, ITablesView
{
    public event EventHandler<TableLayoutData>? TableSelected;
    public event EventHandler? LogoutClicked;

    private readonly List<Font> _ownedFonts = new();

    public TablesPage()
    {
        InitializeComponent();

        Text = "CoffeeOrderingApp - Sơ đồ bàn";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        DoubleBuffered = true;

        ApplyFonts();
        SetupTabs();

        floorCanvas.TableClicked += (s, data) => TableSelected?.Invoke(this, data);
        topBar.LogoutClicked += (s, e) => LogoutClicked?.Invoke(this, EventArgs.Empty);
        topBar.HistoryClicked += (_, _) => MyOrdersPage.ShowFrom(this, topBar);

        Disposed += (_, _) =>
        {
            foreach (var f in _ownedFonts) f.Dispose();
            _ownedFonts.Clear();
        };
    }

    private void ApplyFonts()
    {
        lblTitle.Font = Own(Ui.Display(24F));
        lblSubtitle.Font = Own(Ui.Body(10.5F));
    }

    private Font Own(Font font)
    {
        _ownedFonts.Add(font);
        return font;
    }

    private void SetupTabs()
    {
        floorTabs.SetTabs(new[]
        {
            ("Tầng 1", "12 bàn"),
            ("Tầng 2", "8 bàn"),
            ("Sân thượng", "6 bàn")
        });
    }

    public void DisplayTables(List<TableLayoutData> tables)
    {
        floorCanvas.SetTables(tables);

        int occupied = tables.Count(t => t.IsOccupied);

        legendBox.SetCounts(
            tables.Count - occupied,
            occupied);
    }

    public void ShowTableOccupied(string message)
    {
        MessageBox.Show(this, message, "Chi tiết bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
