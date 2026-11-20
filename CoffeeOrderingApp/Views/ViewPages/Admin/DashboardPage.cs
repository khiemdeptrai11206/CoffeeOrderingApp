using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Presenters;
using AppQuanLyQuanCaPhe.Service;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : Form, IDashboardView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _isLoggingOut, _viewClosed, _loading;
    private bool _showingStockAlerts;
    private InventoryPage? _inventoryPage;

    public event EventHandler? LoggedOut;
    public event EventHandler? LoadRequested;
    public event EventHandler? ExportRequested;
    public event EventHandler? StockAlertsRequested;
    public event EventHandler? LogoutRequested;

    public DateTime ReportDate => reportDatePicker.Value.Date;
    public DashboardPeriod ReportPeriod { get; private set; }
    public event EventHandler? ViewClosed;

    public DashboardPage()
    {
        InitializeComponent();
        ShowUserProfile("…", "—");
        ResetDashboard();
        refreshButton.Click += (_, _) =>
        {
            if (!_loading && !_isLoggingOut) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        reportDatePicker.MaxDate = DateTime.Today;
        dayButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Day);
        monthButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Month);
        yearButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Year);
        reportDatePicker.ValueChanged += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        exportButton.Click += (_, _) => ExportRequested?.Invoke(this, EventArgs.Empty);
        UpdatePeriodButtons();
        warningButton.Click += (_, _) => StockAlertsRequested?.Invoke(this, EventArgs.Empty);
        reportsButton.Click += (_, _) => ShowAdminSection(showStockAlerts: false);
        ShowAdminSection(showStockAlerts: false);
        Shown += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        Disposed += NotifyViewClosed;
        Disposed += (_, _) => _inventoryPage?.Dispose();
        FormClosed += (_, _) =>
        {
            NotifyViewClosed(this, EventArgs.Empty);
            if (!_isLoggingOut) Application.Exit();
        };
    }

    private void ChangePeriod(DashboardPeriod period)
    {
        if (ReportPeriod == period) return;
        ReportPeriod = period;
        UpdatePeriodButtons();
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private void UpdatePeriodButtons()
    {
        dayButton.BackColor = ReportPeriod == DashboardPeriod.Day ? Color.White : AppTheme.Colors.TealLightBg;
        monthButton.BackColor = ReportPeriod == DashboardPeriod.Month ? Color.White : AppTheme.Colors.TealLightBg;
        yearButton.BackColor = ReportPeriod == DashboardPeriod.Year ? Color.White : AppTheme.Colors.TealLightBg;
        dayButton.Enabled = ReportPeriod != DashboardPeriod.Day;
        monthButton.Enabled = ReportPeriod != DashboardPeriod.Month;
        yearButton.Enabled = ReportPeriod != DashboardPeriod.Year;
    }

    public string? SelectExportPath(string fileName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất báo cáo",
            FileName = fileName,
            Filter = "Tệp CSV (*.csv)|*.csv",
            DefaultExt = "csv"
        };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    private void LogoutButton_Click(object? sender, EventArgs e)
    {
        if (!_isLoggingOut) LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    public void CompleteLogout()
    {
        _isLoggingOut = true;
        LoggedOut?.Invoke(this, EventArgs.Empty);
        Close();
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    public void ShowUserProfile(string name, string role)
    {
        accountBar.ShowUserProfile(name, role);
        _inventoryPage?.ShowUserProfile(name, role);
    }

    private void Sidebar_InventoryRequested(object? sender, EventArgs e)
    {
        if (_isLoggingOut) return;
        if (_inventoryPage is { IsDisposed: false })
        {
            _inventoryPage.Activate();
            return;
        }

        var page = new InventoryPage();
        var presenter = new InventoryPresenter(page, new InventoryService());
        page.Disposed += (_, _) => presenter.Dispose();
        page.ShowUserProfile(accountBar.ProfileName, accountBar.ProfileRole);
        page.OverviewRequested += (_, _) => page.Close();
        page.LogoutRequested += LogoutButton_Click;
        page.FormClosed += (_, _) =>
        {
            _inventoryPage = null;
            if (!_isLoggingOut && !_viewClosed && !IsDisposed)
            {
                Show();
                Activate();
            }
        };
        _inventoryPage = page;
        page.Show();
        Hide();
    }

    private void ResetDashboard()
    {
        subtitleLabel.Text = "Theo dõi doanh thu và sản phẩm bán chạy";
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Đang tải dữ liệu…";
        revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        bestSubtitle.Text = "Đang tải dữ liệu…";
        productsGrid.Rows.Clear();
    }

    public void ShowLoading()
    {
        _loading = true;
        exportButton.Enabled = false;
        refreshButton.Enabled = false;
        refreshButton.Text = "Đang tải…";
        ResetDashboard();
    }

    private void FinishLoading()
    {
        _loading = false;
        refreshButton.Enabled = !_isLoggingOut;
        refreshButton.Text = "Làm mới";
    }

    public void ShowLoadError(string message)
    {
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Không tải được dữ liệu";
        bestSubtitle.Text = "Không tải được dữ liệu · Nhấn Làm mới để thử lại";
        productsGrid.Rows.Clear();
        FinishLoading();
        ShowErrorMessage(message);
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(this, message,
        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent)
    {
        subtitleLabel.Text = ReportPeriod switch
        {
            DashboardPeriod.Month => $"Tháng {data.StartDate:MM/yyyy}",
            DashboardPeriod.Year => $"Năm {data.StartDate:yyyy}",
            _ => $"Ngày {data.StartDate:dd/MM/yyyy}"
        };
        revenueValue.Text = Money(data.Revenue);
        ordersValue.Text = data.OrderCount.ToString("N0", Vietnamese);
        ordersHint.Text = "Trung bình " + Money(averageOrderValue) + " / đơn";
        if (!revenueGrowthPercent.HasValue)
        {
            revenueHint.Text = "Kỳ trước không có doanh thu";
            revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        }
        else
        {
            decimal growth = revenueGrowthPercent.Value;
            revenueHint.Text = $"{(growth >= 0 ? "Tăng" : "Giảm")} {Math.Abs(growth).ToString("N1", Vietnamese)}% so với kỳ trước";
            revenueHint.ForeColor = growth >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        }
        bestSubtitle.Text = data.BestSellers.Count == 0 ? "Chưa có sản phẩm bán trong kỳ" : "Top 4 theo doanh thu";
        productsGrid.Rows.Clear();
        int rank = 1;
        foreach (var product in data.BestSellers.Take(4))
            productsGrid.Rows.Add(rank++, product.Name, product.Quantity, product.Revenue);
        productsGrid.ClearSelection();
        exportButton.Enabled = true;
        FinishLoading();
    }

    public void ShowStockAlertsUnavailable(string reason)
    {
        stockAlertHint.Text = reason;
        ShowAdminSection(showStockAlerts: true);
    }

    private void ShowAdminSection(bool showStockAlerts)
    {
        _showingStockAlerts = showStockAlerts;
        scrollContent.SuspendLayout();
        scrollContent.AutoScrollPosition = Point.Empty;
        contentLayout.Visible = !showStockAlerts;
        stockAlertsLayout.Visible = showStockAlerts;
        scrollContent.ResumeLayout(true);

        warningButton.BackColor = showStockAlerts ? Color.White : sidebar.BackColor;
        warningButton.ForeColor = showStockAlerts ? sidebar.BackColor : Color.White;
        reportsButton.BackColor = showStockAlerts ? sidebar.BackColor : Color.White;
        reportsButton.ForeColor = showStockAlerts ? Color.White : sidebar.BackColor;
        Text = (showStockAlerts ? warningButton.Text : reportsButton.Text) + " - CoffeeOrderingApp";
    }

    private void ScrollContent_Layout(object? sender, LayoutEventArgs e)
    {
        var activeLayout = _showingStockAlerts ? stockAlertsLayout : contentLayout;
        var minimum = new Size(activeLayout.MinimumSize.Width + scrollContent.Padding.Horizontal,
            activeLayout.MinimumSize.Height + scrollContent.Padding.Vertical);
        if (scrollContent.AutoScrollMinSize != minimum) scrollContent.AutoScrollMinSize = minimum;
    }
}
