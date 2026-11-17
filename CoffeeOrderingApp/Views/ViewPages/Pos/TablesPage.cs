using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : UserControl, ITablesView
{
    public event EventHandler<TableDto>? TableSelected;
    public event EventHandler? TransferRequested;
    public event EventHandler? MergeRequested;

    private readonly List<Font> _ownedFonts = new();

    public TablesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ApplyFonts();

        floorCanvas.TableClicked += (s, data) => TableSelected?.Invoke(this, data);
        btnTransfer.Click += (_, _) => TransferRequested?.Invoke(this, EventArgs.Empty);
        btnMerge.Click += (_, _) => MergeRequested?.Invoke(this, EventArgs.Empty);

        btnFloor1.CheckedChanged += OnFloorChecked;
        btnFloor2.CheckedChanged += OnFloorChecked;
        btnFloor3.CheckedChanged += OnFloorChecked;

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

    private void OnFloorChecked(object? sender, EventArgs e)
    {
        foreach (var b in new[] { btnFloor1, btnFloor2, btnFloor3 })
            b.ForeColor = b.Checked ? Color.White : Ui.Ink;
    }

    public void DisplayTables(List<TableDto> tables)
    {
        floorCanvas.SetTables(tables);

        int occupied = tables.Count(t => t.IsOccupied);

        lblFreeCount.Text = (tables.Count - occupied).ToString();
        lblBusyCount.Text = occupied.ToString();
    }

    public void ShowTableOccupied(string message)
    {
        MessageBox.Show(this, message, "Chi tiết bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
