#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.Admin.Controls;

namespace CoffeeOrderingApp.Views.Admin;

partial class AdminLayoutForm
{
    private IContainer? components;
    private AdminNavigation adminNavigation = null!;
    private AdminAccountBar accountBar = null!;
    private Panel contentPanel = null!;
    private DashboardPage dashboardPage = null!;
    private InventoryPage inventoryPage = null!;
    private StockAlertsPage stockAlertsPage = null!;
    private InvoicesPage invoicesPage = null!;
    private ReportsPage reportsPage = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        adminNavigation = new AdminNavigation(); accountBar = new AdminAccountBar();
        contentPanel = new Panel();
        dashboardPage = new DashboardPage();
        inventoryPage = new InventoryPage();
        stockAlertsPage = new StockAlertsPage();
        invoicesPage = new InvoicesPage();
        reportsPage = new ReportsPage();
        SuspendLayout(); contentPanel.SuspendLayout();

        adminNavigation.Name = "adminNavigation"; adminNavigation.Dock = DockStyle.Left;
        adminNavigation.Width = 270;
        adminNavigation.OverviewRequested += AdminNavigation_OverviewRequested;
        adminNavigation.InventoryRequested += AdminNavigation_InventoryRequested;
        adminNavigation.InvoicesRequested += AdminNavigation_InvoicesRequested;
        adminNavigation.ReportsRequested += AdminNavigation_ReportsRequested;
        adminNavigation.StockAlertsRequested += AdminNavigation_StockAlertsRequested;
        accountBar.Name = "accountBar"; accountBar.Dock = DockStyle.Top; accountBar.Height = 78;
        accountBar.LogoutRequested += AccountBar_LogoutRequested;

        contentPanel.Name = "contentPanel"; contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = AppTheme.Colors.CreamBg; contentPanel.Margin = Padding.Empty;
        dashboardPage.Name = "dashboardPage"; dashboardPage.Dock = DockStyle.Fill;
        dashboardPage.Margin = Padding.Empty; dashboardPage.TabIndex = 0;
        inventoryPage.Name = "inventoryPage"; inventoryPage.Dock = DockStyle.Fill;
        inventoryPage.Margin = Padding.Empty; inventoryPage.TabIndex = 1; inventoryPage.Visible = false;
        stockAlertsPage.Name = "stockAlertsPage"; stockAlertsPage.Dock = DockStyle.Fill;
        stockAlertsPage.Margin = Padding.Empty; stockAlertsPage.TabIndex = 2; stockAlertsPage.Visible = false;
        invoicesPage.Name = "invoicesPage"; invoicesPage.Dock = DockStyle.Fill;
        invoicesPage.Margin = Padding.Empty; invoicesPage.TabIndex = 3; invoicesPage.Visible = false;
        reportsPage.Name = "reportsPage"; reportsPage.Dock = DockStyle.Fill;
        reportsPage.Margin = Padding.Empty; reportsPage.TabIndex = 4; reportsPage.Visible = false;

        contentPanel.Controls.Add(dashboardPage);
        contentPanel.Controls.Add(inventoryPage);
        contentPanel.Controls.Add(stockAlertsPage);
        contentPanel.Controls.Add(invoicesPage);
        contentPanel.Controls.Add(reportsPage);

        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1450, 970); MinimumSize = new Size(1000, 680);
        Font = AppTheme.Typography.Regular(10F); ForeColor = AppTheme.Colors.TextPrimary;
        BackColor = AppTheme.Colors.CreamBg; Name = "AdminLayoutForm"; Text = "Quản trị - CoffeeOrderingApp";
        StartPosition = FormStartPosition.CenterScreen; WindowState = FormWindowState.Maximized;
        Controls.Add(contentPanel); Controls.Add(accountBar); Controls.Add(adminNavigation);
        contentPanel.ResumeLayout(false); ResumeLayout(false);
    }
}
