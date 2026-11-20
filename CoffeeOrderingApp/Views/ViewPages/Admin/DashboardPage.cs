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
    private bool _isLoggingOut, _viewClosed, _loading, _updatingLayout;
    private InventoryPage? _inventoryPage;
    private readonly Font _compactMetricFont = AppTheme.Typography.SemiBoldFace(18F);
    private readonly Font _compactStockFont = AppTheme.Typography.Regular(13F);
    private Font? _fullMetricFont, _fullStockFont;

    public event EventHandler? LoggedOut;
    public event EventHandler? LoadRequested;
    public event EventHandler? LogoutRequested;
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
        Shown += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
        Disposed += NotifyViewClosed;
        Disposed += (_, _) => _inventoryPage?.Dispose();
        Disposed += (_, _) => { _compactMetricFont.Dispose(); _compactStockFont.Dispose(); };
        FormClosed += (_, _) =>
        {
            NotifyViewClosed(this, EventArgs.Empty);
            _inventoryPage?.Close();
            if (!_isLoggingOut) Application.Exit();
        };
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
        _inventoryPage?.Close();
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
        subtitleLabel.Text = $"Tình hình kinh doanh hôm nay, {DateTime.Now:dd/MM/yyyy}";
        revenueValue.Text = ordersValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Đang tải dữ liệu…";
        revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        stockValue.Text = "Chưa hỗ trợ";
        stockHint.Text = "Chưa kết nối dữ liệu tồn kho";
        chartSubtitle.Text = bestSubtitle.Text = "Đang tải dữ liệu…";
        productsGrid.Rows.Clear();
        revenueChart.SetMessage("Đang tải dữ liệu…");
    }

    public void ShowLoading()
    {
        _loading = true;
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
        chartSubtitle.Text = bestSubtitle.Text = "Không tải được dữ liệu · Nhấn Làm mới để thử lại";
        productsGrid.Rows.Clear();
        revenueChart.SetMessage("Không tải được dữ liệu");
        FinishLoading();
        ShowErrorMessage(message);
    }

    public void ShowErrorMessage(string message) => MessageBox.Show(this, message,
        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public void ShowDashboard(DashboardDto data, decimal averageOrderValue, decimal? revenueGrowthPercent)
    {
        subtitleLabel.Text = $"Tình hình kinh doanh hôm nay, {data.UpdatedAt:dd/MM/yyyy}";
        revenueValue.Text = Money(data.Revenue);
        ordersValue.Text = data.OrderCount.ToString("N0", Vietnamese) + " đơn";
        ordersHint.Text = "Trung bình " + Money(averageOrderValue) + " / đơn";
        if (!revenueGrowthPercent.HasValue)
        {
            revenueHint.Text = "Chưa có mốc so sánh hôm qua";
            revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        }
        else
        {
            decimal growth = revenueGrowthPercent.Value;
            revenueHint.Text = $"{(growth >= 0 ? "Tăng" : "Giảm")} {Math.Abs(growth).ToString("N1", Vietnamese)}% so với cùng giờ hôm qua";
            revenueHint.ForeColor = growth >= 0 ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        }
        revenueChart.SetRevenue(data.HourlyRevenue);
        chartSubtitle.Text = $"Hôm nay · Cập nhật đến {data.UpdatedAt:HH:mm}";
        bestSubtitle.Text = data.BestSellers.Count == 0 ? "Chưa có món bán hôm nay" : "Top 4 hôm nay";
        productsGrid.Rows.Clear();
        int rank = 1;
        foreach (var product in data.BestSellers.Take(4))
            productsGrid.Rows.Add(rank++, product.Name, product.Quantity, product.Revenue);
        productsGrid.ClearSelection();
        FinishLoading();
    }

    private void ScrollContent_Layout(object? sender, LayoutEventArgs e)
    {
        if (_updatingLayout) return;
        _updatingLayout = true;
        contentLayout.SuspendLayout();
        metricsLayout.SuspendLayout();
        detailsLayout.SuspendLayout();
        try
        {
            float scale = DeviceDpi / 96f;
            int availableWidth = scrollContent.ClientSize.Width - (int)(56 * scale)
                - SystemInformation.VerticalScrollBarWidth;
            bool stackDetails = availableWidth < 1000 * scale;
            bool compact = stackDetails || scrollContent.ClientSize.Height < 740 * scale;
            scrollContent.Padding = compact ? new Padding((int)(18 * scale), (int)(12 * scale), (int)(18 * scale), (int)(12 * scale))
                : new Padding((int)(28 * scale), (int)(20 * scale), (int)(28 * scale), (int)(20 * scale));
            var cardPadding = compact ? new Padding((int)(12 * scale))
                : new Padding((int)(22 * scale), (int)(18 * scale), (int)(22 * scale), (int)(18 * scale));
            revenueCard.Padding = ordersCard.Padding = stockCard.Padding = cardPadding;
            _fullMetricFont ??= revenueValue.Font;
            _fullStockFont ??= stockValue.Font;
            revenueValue.Font = ordersValue.Font = compact ? _compactMetricFont : _fullMetricFont;
            stockValue.Font = compact ? _compactStockFont : _fullStockFont;
            revenueHint.Visible = ordersHint.Visible = stockHint.Visible = !compact;
            metricsLayout.Margin = new Padding(0, 0, 0, (int)((compact ? 12 : 16) * scale));
            contentLayout.RowStyles[0].Height = (compact ? 84 : 108) * scale;
            headingLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            chartCard.Padding = bestSellersCard.Padding = new Padding((int)((compact ? 16 : 24) * scale));

            // Chuyển hàng/cột bằng TableLayoutPanel, không vẽ lại các thẻ.
            if (detailsLayout.RowCount != (stackDetails ? 2 : 1))
            {
                // Ưu tiên danh sách trước biểu đồ trên màn hình hẹp.
                detailsLayout.SetCellPosition(bestSellersCard, new TableLayoutPanelCellPosition(stackDetails ? 0 : 1, 0));
                detailsLayout.SetCellPosition(chartCard, new TableLayoutPanelCellPosition(0, stackDetails ? 1 : 0));
                detailsLayout.ColumnCount = stackDetails ? 1 : 2;
                detailsLayout.RowCount = stackDetails ? 2 : 1;
                detailsLayout.ColumnStyles.Clear();
                detailsLayout.RowStyles.Clear();
                detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, stackDetails ? 100F : 55F));
                if (!stackDetails) detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
                detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, stackDetails ? 60F : 100F));
                if (stackDetails) detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
                chartCard.Margin = stackDetails ? Padding.Empty : new Padding(0, 0, (int)(8 * scale), 0);
                bestSellersCard.Margin = stackDetails ? new Padding(0, 0, 0, (int)(12 * scale)) : new Padding((int)(8 * scale), 0, 0, 0);
            }

            int metricsHeight = compact ? 112 : 172;
            contentLayout.RowStyles[1].Height = metricsHeight * scale;
            int minimumHeight = (int)((stackDetails ? 84 + metricsHeight + 680 + 56 : compact ? 692 : 780) * scale);
            contentLayout.MinimumSize = new Size((int)((compact ? 560 : 620) * scale), minimumHeight);
            contentLayout.Height = Math.Max(minimumHeight, scrollContent.ClientSize.Height - scrollContent.Padding.Vertical);
            // Bảng và biểu đồ tự co theo chiều ngang; không ép thêm bề rộng
            // vùng cuộn, tránh xuất hiện thanh cuộn ngang vì cộng lề hai lần.
            var minimum = new Size(0, minimumHeight + scrollContent.Padding.Vertical);
            if (scrollContent.AutoScrollMinSize != minimum) scrollContent.AutoScrollMinSize = minimum;
        }
        finally
        {
            detailsLayout.ResumeLayout(true);
            metricsLayout.ResumeLayout(true);
            contentLayout.ResumeLayout(true);
            _updatingLayout = false;
        }
    }
}
