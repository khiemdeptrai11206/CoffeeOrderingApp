using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

public partial class AdminNavigation : UserControl
{
    private bool _inventorySelected;
    public event EventHandler? OverviewRequested;
    public event EventHandler? InventoryRequested;

    public AdminNavigation()
    {
        InitializeComponent();
        SelectInventory(false);
    }

    [System.ComponentModel.DefaultValue(false)]
    public bool InventorySelected
    {
        get => _inventorySelected;
        set => SelectInventory(value);
    }

    public void SelectInventory(bool selected)
    {
        _inventorySelected = selected;
        overviewButton.BackColor = selected ? BackColor : Color.White;
        overviewButton.ForeColor = selected ? Color.White : BackColor;
        inventoryButton.BackColor = selected ? Color.White : BackColor;
        inventoryButton.ForeColor = selected ? BackColor : Color.White;
        overviewButton.TabStop = selected;
        inventoryButton.TabStop = !selected;
        overviewButton.FlatAppearance.MouseOverBackColor = selected ? AppTheme.Colors.TealHover : AppTheme.Colors.TealLightBg;
        inventoryButton.FlatAppearance.MouseOverBackColor = selected ? AppTheme.Colors.TealLightBg : AppTheme.Colors.TealHover;
        overviewButton.FlatAppearance.MouseDownBackColor = overviewButton.FlatAppearance.MouseOverBackColor;
        inventoryButton.FlatAppearance.MouseDownBackColor = inventoryButton.FlatAppearance.MouseOverBackColor;
    }

    private void OverviewButton_Click(object? sender, EventArgs e) => OverviewRequested?.Invoke(this, e);
    private void InventoryButton_Click(object? sender, EventArgs e) => InventoryRequested?.Invoke(this, e);
}
