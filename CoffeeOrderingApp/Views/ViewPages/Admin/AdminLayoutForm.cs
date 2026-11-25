using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Views.Admin.Controls;

namespace CoffeeOrderingApp.Views.Admin;

public partial class AdminLayoutForm : Form, IAdminLayoutView
{
    private readonly DashboardPresenter _dashboardPresenter;
    private readonly InventoryPresenter _inventoryPresenter;
    private readonly StockAlertsPresenter _stockAlertsPresenter;
    private readonly InvoicesPresenter _invoicesPresenter;
    private readonly ReportsPresenter _reportsPresenter;
    private readonly AdminLayoutPresenter _layoutPresenter;
    private bool _isLoggingOut, _viewClosed;

    public event EventHandler? LoggedOut;
    public event EventHandler? LogoutRequested;
    public event EventHandler? ViewClosed;

    public AdminLayoutForm()
    {
        InitializeComponent();
        DoubleBuffered = true;

        var dashboardService = new DashboardService();
        var inventoryService = new InventoryService();
        _dashboardPresenter = new DashboardPresenter(dashboardPage, dashboardService);
        _inventoryPresenter = new InventoryPresenter(inventoryPage, inventoryService);
        _stockAlertsPresenter = new StockAlertsPresenter(stockAlertsPage, inventoryService);
        _invoicesPresenter = new InvoicesPresenter(invoicesPage, new AdminInvoiceService());
        _reportsPresenter = new ReportsPresenter(reportsPage, dashboardService);
        _layoutPresenter = new AdminLayoutPresenter(this, new AuthService());
        _layoutPresenter.LoadProfile();

        // Đồng bộ dữ liệu tự động giữa các trang Admin khi có thay đổi tồn kho hoặc đơn hàng.
        _inventoryPresenter.InventoryChanged += (_, _) =>
        {
            if (!_viewClosed)
            {
                dashboardPage.Reload();
                stockAlertsPage.Reload();
                reportsPage.Reload();
            }
        };
        _stockAlertsPresenter.StockUpdated += (_, _) =>
        {
            if (!_viewClosed)
            {
                inventoryPage.Reload();
                dashboardPage.Reload();
            }
        };
        _invoicesPresenter.OrdersChanged += (_, _) =>
        {
            if (!_viewClosed)
            {
                dashboardPage.Reload();
                inventoryPage.Reload();
                stockAlertsPage.Reload();
                reportsPage.Reload();
            }
        };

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
        adminNavigation.Section = AdminSection.Overview;
        dashboardPage.EnsureLoaded();
    }

    private void ShowInventoryPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(inventoryPage);
        adminNavigation.Section = AdminSection.Inventory;
        inventoryPage.EnsureLoaded();
    }

    private void ShowStockAlertsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(stockAlertsPage);
        adminNavigation.Section = AdminSection.StockAlerts;
        stockAlertsPage.EnsureLoaded();
    }

    private void ShowInvoicesPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(invoicesPage);
        adminNavigation.Section = AdminSection.Invoices;
        invoicesPage.EnsureLoaded();
    }

    private void ShowReportsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(reportsPage);
        adminNavigation.Section = AdminSection.Reports;
        reportsPage.EnsureLoaded();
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
            stockAlertsPage.Visible = page == stockAlertsPage;
            invoicesPage.Visible = page == invoicesPage;
            reportsPage.Visible = page == reportsPage;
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
        _stockAlertsPresenter.Dispose();
        _invoicesPresenter.Dispose();
        _reportsPresenter.Dispose();
        _layoutPresenter.Dispose();
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    private void AdminNavigation_OverviewRequested(object? sender, EventArgs e) => ShowDashboardPage();
    private void AdminNavigation_InventoryRequested(object? sender, EventArgs e) => ShowInventoryPage();
    private void AdminNavigation_StockAlertsRequested(object? sender, EventArgs e) => ShowStockAlertsPage();
    private void AdminNavigation_InvoicesRequested(object? sender, EventArgs e) => ShowInvoicesPage();
    private void AdminNavigation_ReportsRequested(object? sender, EventArgs e) => ShowReportsPage();
    private void AccountBar_LogoutRequested(object? sender, EventArgs e)
    {
        if (!_isLoggingOut && !_viewClosed) LogoutRequested?.Invoke(this, e);
    }
}
