using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : UserControl, ITablesView
{
    public event EventHandler<TableDto>? TableSelected;
    public event EventHandler? LogoutClicked;

    private readonly List<Font> _ownedFonts = new();

    public TablesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ApplyFonts();
        SetupTabs();

        floorCanvas.TableClicked += (s, data) => TableSelected?.Invoke(this, data);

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

    public void DisplayTables(List<TableDto> tables)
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
