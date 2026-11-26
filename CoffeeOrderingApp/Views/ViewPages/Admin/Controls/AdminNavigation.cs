using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

public enum AdminSection { Overview, Categories, Inventory, Invoices, Reports, Users }

public partial class AdminNavigation : UserControl
{
    private AdminSection _section;
    public event EventHandler? OverviewRequested;
    public event EventHandler? CategoriesRequested;
    public event EventHandler? InventoryRequested;
    public event EventHandler? InvoicesRequested;
    public event EventHandler? ReportsRequested;
    public event EventHandler? UsersRequested;

    public AdminNavigation()
    {
        InitializeComponent();
        SelectInventory(false);
    }

    [System.ComponentModel.DefaultValue(false)]
    public bool InventorySelected
    {
        get => _section == AdminSection.Inventory;
        set => SelectInventory(value);
    }

    [System.ComponentModel.DefaultValue(AdminSection.Overview)]
    public AdminSection Section
    {
        get => _section;
        set
        {
            _section = value;
            SetSelected(overviewButton, value == AdminSection.Overview);
            SetSelected(categoriesButton, value == AdminSection.Categories);
            SetSelected(inventoryButton, value == AdminSection.Inventory);
            SetSelected(invoicesButton, value == AdminSection.Invoices);
            SetSelected(reportsButton, value == AdminSection.Reports);
            SetSelected(usersButton, value == AdminSection.Users);
        }
    }

    public void SelectInventory(bool selected) => Section = selected ? AdminSection.Inventory : AdminSection.Overview;

    private void SetSelected(Button button, bool selected)
    {
        button.BackColor = selected ? Color.White : BackColor;
        button.ForeColor = selected ? BackColor : Color.White;
        button.TabStop = !selected;
        button.FlatAppearance.MouseOverBackColor = selected ? AppTheme.Colors.TealLightBg : AppTheme.Colors.TealHover;
        button.FlatAppearance.MouseDownBackColor = button.FlatAppearance.MouseOverBackColor;
    }

    private void OverviewButton_Click(object? sender, EventArgs e) => OverviewRequested?.Invoke(this, e);
    private void CategoriesButton_Click(object? sender, EventArgs e) => CategoriesRequested?.Invoke(this, e);
    private void InventoryButton_Click(object? sender, EventArgs e) => InventoryRequested?.Invoke(this, e);
    private void InvoicesButton_Click(object? sender, EventArgs e) => InvoicesRequested?.Invoke(this, e);
    private void ReportsButton_Click(object? sender, EventArgs e) => ReportsRequested?.Invoke(this, e);
    private void UsersButton_Click(object? sender, EventArgs e) => UsersRequested?.Invoke(this, e);
}
