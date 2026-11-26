using AppQuanLyQuanCaPhe.Service;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Views.Admin.Controls;

namespace CoffeeOrderingApp.Views.Admin;

public partial class AdminLayoutForm : Form, IAdminLayoutView
{
    private readonly DashboardPresenter _dashboardPresenter;
    private readonly CategoriesPresenter _categoriesPresenter;
    private readonly InventoryPresenter _inventoryPresenter;
    private readonly InvoicesPresenter _invoicesPresenter;
    private readonly ReportsPresenter _reportsPresenter;
    private readonly UserStatsPresenter _userStatsPresenter;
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
        _categoriesPresenter = new CategoriesPresenter(categoriesPage, new CategoryAdminService());
        _inventoryPresenter = new InventoryPresenter(inventoryPage, inventoryService);
        _invoicesPresenter = new InvoicesPresenter(invoicesPage, new AdminInvoiceService());
        _reportsPresenter = new ReportsPresenter(reportsPage, dashboardService);
        _userStatsPresenter = new UserStatsPresenter(userStatsPage, new UserStatsService());
        _layoutPresenter = new AdminLayoutPresenter(this, new AuthService());
        _layoutPresenter.LoadProfile();

        // Đồng bộ dữ liệu tự động giữa các trang Admin khi có thay đổi danh mục, hàng hóa hoặc đơn hàng.
        _categoriesPresenter.CategoriesChanged += (_, _) =>
        {
            if (!_viewClosed)
            {
                inventoryPage.Reload();
                reportsPage.Reload();
            }
        };
        _inventoryPresenter.InventoryChanged += (_, _) =>
        {
            if (!_viewClosed)
            {
                categoriesPage.Reload();
                dashboardPage.Reload();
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
        dashboardPage.Reload();
    }

    private void ShowCategoriesPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(categoriesPage);
        adminNavigation.Section = AdminSection.Categories;
        categoriesPage.Reload();
    }

    private void ShowInventoryPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(inventoryPage);
        adminNavigation.Section = AdminSection.Inventory;
        inventoryPage.Reload();
    }

    private void ShowInvoicesPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(invoicesPage);
        adminNavigation.Section = AdminSection.Invoices;
        invoicesPage.Reload();
    }

    private void ShowReportsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(reportsPage);
        adminNavigation.Section = AdminSection.Reports;
        reportsPage.Reload();
    }

    private void ShowUserStatsPage()
    {
        if (_isLoggingOut || _viewClosed) return;
        NavigateTo(userStatsPage);
        adminNavigation.Section = AdminSection.Users;
        userStatsPage.Reload();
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
            categoriesPage.Visible = page == categoriesPage;
            inventoryPage.Visible = page == inventoryPage;
            invoicesPage.Visible = page == invoicesPage;
            reportsPage.Visible = page == reportsPage;
            userStatsPage.Visible = page == userStatsPage;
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
        _categoriesPresenter.Dispose();
        _inventoryPresenter.Dispose();
        _invoicesPresenter.Dispose();
        _reportsPresenter.Dispose();
        _userStatsPresenter.Dispose();
        _layoutPresenter.Dispose();
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    private void AdminNavigation_OverviewRequested(object? sender, EventArgs e) => ShowDashboardPage();
    private void AdminNavigation_CategoriesRequested(object? sender, EventArgs e) => ShowCategoriesPage();
    private void AdminNavigation_InventoryRequested(object? sender, EventArgs e) => ShowInventoryPage();
    private void AdminNavigation_InvoicesRequested(object? sender, EventArgs e) => ShowInvoicesPage();
    private void AdminNavigation_ReportsRequested(object? sender, EventArgs e) => ShowReportsPage();
    private void AdminNavigation_UsersRequested(object? sender, EventArgs e) => ShowUserStatsPage();
    private void AccountBar_LogoutRequested(object? sender, EventArgs e)
    {
        if (!_isLoggingOut && !_viewClosed) LogoutRequested?.Invoke(this, e);
    }
}
