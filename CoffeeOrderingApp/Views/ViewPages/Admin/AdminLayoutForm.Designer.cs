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
    private CategoriesPage categoriesPage = null!;
    private InventoryPage inventoryPage = null!;
    private InvoicesPage invoicesPage = null!;
    private ReportsPage reportsPage = null!;
    private UserStatsPage userStatsPage = null!;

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
        categoriesPage = new CategoriesPage();
        inventoryPage = new InventoryPage();
        invoicesPage = new InvoicesPage();
        reportsPage = new ReportsPage();
        userStatsPage = new UserStatsPage();
        SuspendLayout(); contentPanel.SuspendLayout();

        adminNavigation.Name = "adminNavigation"; adminNavigation.Dock = DockStyle.Left;
        adminNavigation.Width = 270;
        adminNavigation.OverviewRequested += AdminNavigation_OverviewRequested;
        adminNavigation.CategoriesRequested += AdminNavigation_CategoriesRequested;
        adminNavigation.InventoryRequested += AdminNavigation_InventoryRequested;
        adminNavigation.InvoicesRequested += AdminNavigation_InvoicesRequested;
        adminNavigation.ReportsRequested += AdminNavigation_ReportsRequested;
        adminNavigation.UsersRequested += AdminNavigation_UsersRequested;
        accountBar.Name = "accountBar"; accountBar.Dock = DockStyle.Top; accountBar.Height = 76;
        accountBar.LogoutRequested += AccountBar_LogoutRequested;

        contentPanel.Name = "contentPanel"; contentPanel.Dock = DockStyle.Fill;
        contentPanel.BackColor = AppTheme.Colors.CreamBg; contentPanel.Margin = Padding.Empty;
        dashboardPage.Name = "dashboardPage"; dashboardPage.Dock = DockStyle.Fill;
        dashboardPage.Margin = Padding.Empty; dashboardPage.TabIndex = 0;
        categoriesPage.Name = "categoriesPage"; categoriesPage.Dock = DockStyle.Fill;
        categoriesPage.Margin = Padding.Empty; categoriesPage.TabIndex = 1; categoriesPage.Visible = false;
        inventoryPage.Name = "inventoryPage"; inventoryPage.Dock = DockStyle.Fill;
        inventoryPage.Margin = Padding.Empty; inventoryPage.TabIndex = 1; inventoryPage.Visible = false;
        invoicesPage.Name = "invoicesPage"; invoicesPage.Dock = DockStyle.Fill;
        invoicesPage.Margin = Padding.Empty; invoicesPage.TabIndex = 2; invoicesPage.Visible = false;
        reportsPage.Name = "reportsPage"; reportsPage.Dock = DockStyle.Fill;
        reportsPage.Margin = Padding.Empty; reportsPage.TabIndex = 3; reportsPage.Visible = false;
        userStatsPage.Name = "userStatsPage"; userStatsPage.Dock = DockStyle.Fill;
        userStatsPage.Margin = Padding.Empty; userStatsPage.TabIndex = 4; userStatsPage.Visible = false;

        contentPanel.Controls.Add(dashboardPage);
        contentPanel.Controls.Add(categoriesPage);
        contentPanel.Controls.Add(inventoryPage);
        contentPanel.Controls.Add(invoicesPage);
        contentPanel.Controls.Add(reportsPage);
        contentPanel.Controls.Add(userStatsPage);

        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1450, 970);
        Font = AppTheme.Typography.Regular(10F); ForeColor = AppTheme.Colors.TextPrimary;
        BackColor = AppTheme.Colors.CreamBg; Name = "AdminLayoutForm"; Text = "Quản trị - CoffeeOrderingApp";
        ControlBox = false; FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen; WindowState = FormWindowState.Maximized;
        Controls.Add(contentPanel); Controls.Add(accountBar); Controls.Add(adminNavigation);
        contentPanel.ResumeLayout(false); ResumeLayout(false);
    }
}
