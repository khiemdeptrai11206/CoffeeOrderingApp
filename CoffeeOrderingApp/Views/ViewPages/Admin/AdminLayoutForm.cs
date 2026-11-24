using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Views.Admin.Controls;

namespace CoffeeOrderingApp.Views.Admin;

public partial class AdminLayoutForm : Form, IAdminLayoutView
{
    private readonly DashboardPresenter _dashboardPresenter;
    private readonly InventoryPresenter _inventoryPresenter;
    private readonly SalesInvoicesPresenter _salesInvoicesPresenter;
    private readonly AdminLayoutPresenter _layoutPresenter;
    private bool _isLoggingOut, _viewClosed;

    public event EventHandler? LoggedOut;
    public event EventHandler? LogoutRequested;
    public event EventHandler? ViewClosed;

    public AdminLayoutForm()
    {
        InitializeComponent();
        DoubleBuffered = true;
        _dashboardPresenter = new DashboardPresenter(dashboardPage, new DashboardService());
        _inventoryPresenter = new InventoryPresenter(inventoryPage, new InventoryService());
        _salesInvoicesPresenter = new SalesInvoicesPresenter(salesInvoicesPage, new SalesInvoicesService());
        _layoutPresenter = new AdminLayoutPresenter(this, new AuthService());
        _layoutPresenter.LoadProfile();

        // Không tải DB trong constructor để các trang vẫn mở được bằng Designer.
        Shown += (_, _) => ShowDashboardPage();
        FormClosed += (_, _) =>
        {
            NotifyViewClosed();
            if (!_isLoggingOut) Application.Exit();
        };
        Disposed += (_, _) => NotifyViewClosed();
    }

    private void ShowDashboardPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(dashboardPage);
        adminNavigation.InventorySelected = false;
        dashboardPage.ShowReportSection(overview: true);
        dashboardPage.EnsureLoaded();
    }

    private void ShowInventoryPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(inventoryPage);
        adminNavigation.InventorySelected = true;
        inventoryPage.EnsureLoaded();
    }

    private void ShowReportsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(dashboardPage);
        adminNavigation.Section = AdminSection.Reports;
        dashboardPage.ShowReportSection(overview: false);
        dashboardPage.EnsureLoaded();
    }

    private void ShowStockAlertsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(dashboardPage);
        adminNavigation.Section = AdminSection.StockAlerts;
        dashboardPage.EnsureLoaded();
        dashboardPage.RequestStockAlerts();
    }

    private void NavigateTo(UserControl page)
    {
        // Chỉ đổi nội dung ở giữa; các trang không bị tạo lại hoặc gỡ khỏi Form.
        contentPanel.SuspendLayout();
        try
        {
            page.Visible = true;
            page.BringToFront();
            dashboardPage.Visible = page == dashboardPage;
            inventoryPage.Visible = page == inventoryPage;
            salesInvoicesPage.Visible = page == salesInvoicesPage;
        }
        finally
        {
            contentPanel.ResumeLayout(true);
        }
    }

    public void ShowUserProfile(string name, string role) => accountBar.ShowUserProfile(name, role);

    public void ShowErrorMessage(string message) => MessageBox.Show(this, message,
        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void CompleteLogout()
    {
        if (_isLoggingOut || _viewClosed) return;
        _isLoggingOut = true;
        NotifyViewClosed();
        LoggedOut?.Invoke(this, EventArgs.Empty);
        Close();
    }

    private void NotifyViewClosed()
    {
        if (_viewClosed) return;
        _viewClosed = true;
        _dashboardPresenter.Dispose();
        _inventoryPresenter.Dispose();
        _salesInvoicesPresenter.Dispose();
        _layoutPresenter.Dispose();
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    private void AdminNavigation_OverviewRequested(object? sender, EventArgs e) => ShowDashboardPage();
    private void AdminNavigation_InventoryRequested(object? sender, EventArgs e) => ShowInventoryPage();
    private void AdminNavigation_ReportsRequested(object? sender, EventArgs e) => ShowReportsPage();
    private void AdminNavigation_StockAlertsRequested(object? sender, EventArgs e) => ShowStockAlertsPage();
    private void AdminNavigation_SalesInvoicesRequested(object? sender, EventArgs e)
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(salesInvoicesPage);
        adminNavigation.Section = AdminSection.SalesInvoices;
        salesInvoicesPage.EnsureLoaded();
    }
    private void AccountBar_LogoutRequested(object? sender, EventArgs e)
    {
        if (!_isLoggingOut && !_viewClosed) LogoutRequested?.Invoke(this, e);
    }
}
