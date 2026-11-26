using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewInterfaces;

namespace CoffeeOrderingApp.Views.POS;

public partial class TablesPage : UserControl, ITablesView
{
    private bool _isUpdatingFloors;

    public event EventHandler<int>? FloorSelected;
    public event EventHandler<TableDto>? TableSelected;
    public event EventHandler? TransferRequested;
    public event EventHandler? MergeRequested;

    public TablesPage()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ApplyFonts();

        floorPanel.TableClicked += (s, data) => TableSelected?.Invoke(this, data);
        btnTransfer.Click += (_, _) => TransferRequested?.Invoke(this, EventArgs.Empty);
        btnMerge.Click += (_, _) => MergeRequested?.Invoke(this, EventArgs.Empty);

        btnFloor1.CheckedChanged += OnFloorChecked;
        btnFloor2.CheckedChanged += OnFloorChecked;
        btnFloor3.CheckedChanged += OnFloorChecked;

        UpdateFloorButtonsStyle();
    }

    private void ApplyFonts()
    {
        lblTitle.Font = AppTheme.Typography.Display(24F);
        lblSubtitle.Font = AppTheme.Typography.Regular(10.5F);
    }

    private void OnFloorChecked(object? sender, EventArgs e)
    {
        UpdateFloorButtonsStyle();

        if (_isUpdatingFloors) return;

        if (sender is RadioButton { Checked: true, Tag: int floorId })
        {
            FloorSelected?.Invoke(this, floorId);
        }
    }

    private void UpdateFloorButtonsStyle()
    {
        foreach (var b in new[] { btnFloor1, btnFloor2, btnFloor3 })
        {
            Color bg = b.Checked ? AppTheme.Colors.TealPrimary : AppTheme.Colors.TabTrack;
            b.BackColor = bg;
            b.ForeColor = b.Checked ? Color.White : AppTheme.Colors.InkBorder;
            b.FlatAppearance.CheckedBackColor = AppTheme.Colors.TealPrimary;
            b.FlatAppearance.MouseOverBackColor = bg;
            b.FlatAppearance.MouseDownBackColor = bg;
            b.Cursor = Cursors.Hand;
        }
    }

    public void DisplayFloors(List<FloorDto> floors, int selectedFloorId)
    {
        _isUpdatingFloors = true;
        try
        {
            var buttons = new[] { btnFloor1, btnFloor2, btnFloor3 };
            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i];
                if (i < floors.Count)
                {
                    var floor = floors[i];
                    btn.Visible = true;
                    btn.Tag = floor.Id;
                    btn.Text = $"{floor.Name} · {floor.TableCount} bàn";
                    btn.Checked = floor.Id == selectedFloorId;
                }
                else
                {
                    btn.Visible = false;
                    btn.Tag = null;
                    btn.Checked = false;
                }
            }

            UpdateFloorButtonsStyle();
        }
        finally
        {
            _isUpdatingFloors = false;
        }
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
