using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : UserControl, IDashboardView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _activated, _viewClosed, _loading, _updatingLayout;
    private readonly Font _compactMetricFont = AppTheme.Typography.SemiBoldFace(18F);
    private readonly Font _compactStockFont = AppTheme.Typography.Regular(13F);
    private Font? _fullMetricFont, _fullStockFont;
    private bool _showingStockAlerts;

    public event EventHandler? LoadRequested;
    public event EventHandler? ExportRequested;
    public event EventHandler? StockAlertsRequested;

    public DateTime ReportDate => reportDatePicker.Value.Date;
    public DashboardPeriod ReportPeriod { get; private set; }
    public event EventHandler? ViewClosed;

    public DashboardPage()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ResetDashboard();
        refreshButton.Click += (_, _) =>
        {
            if (!_loading) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        reportDatePicker.MaxDate = DateTime.Today;
        dayButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Day);
        monthButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Month);
        yearButton.Click += (_, _) => ChangePeriod(DashboardPeriod.Year);
        reportDatePicker.ValueChanged += (_, _) =>
        {
            if (_activated && !_loading && !_viewClosed) LoadRequested?.Invoke(this, EventArgs.Empty);
        };
        exportButton.Click += (_, _) => ExportRequested?.Invoke(this, EventArgs.Empty);
        UpdatePeriodButtons();
        Disposed += NotifyViewClosed;
        Disposed += (_, _) => { _compactMetricFont.Dispose(); _compactStockFont.Dispose(); };
    }

    private void ChangePeriod(DashboardPeriod period)
    {
        if (ReportPeriod == period) return;
        ReportPeriod = period;
        UpdatePeriodButtons();
        if (_activated && !_loading && !_viewClosed) LoadRequested?.Invoke(this, EventArgs.Empty);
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

    public void EnsureLoaded()
    {
        if (_activated || IsDisposed || DesignMode) return;
        _activated = true;
        LoadRequested?.Invoke(this, EventArgs.Empty);
    }

    private void NotifyViewClosed(object? sender, EventArgs e)
    {
        if (_viewClosed) return;
        _viewClosed = true;
        ViewClosed?.Invoke(this, EventArgs.Empty);
    }

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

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
        refreshButton.Enabled = true;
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

    public void ShowReportSection(bool overview)
    {
        titleLabel.Text = overview ? "Tổng quan bán hàng" : "Báo cáo & thống kê";
        ShowAdminSection(showStockAlerts: false);
    }

    public void RequestStockAlerts()
    {
        if (!_viewClosed) StockAlertsRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ShowAdminSection(bool showStockAlerts)
    {
        if (_showingStockAlerts == showStockAlerts) return;
        _showingStockAlerts = showStockAlerts;
        scrollContent.SuspendLayout();
        scrollContent.AutoScrollPosition = Point.Empty;
        contentLayout.Visible = !showStockAlerts;
        stockAlertsLayout.Visible = showStockAlerts;
        scrollContent.ResumeLayout(true);

    }

    private void ScrollContent_Layout(object? sender, LayoutEventArgs e)
    {
        if (_updatingLayout) return;
        _updatingLayout = true;
        contentLayout.SuspendLayout();
        detailsLayout.SuspendLayout();
        try
        {
            float scale = DeviceDpi / 96f;
            bool compact = scrollContent.ClientSize.Width - 48 * scale < 1000 * scale
                || scrollContent.ClientSize.Height < 740 * scale;
            scrollContent.Padding = new Padding((int)((compact ? 18 : 24) * scale));
            revenueCard.Padding = ordersCard.Padding = profitCard.Padding = new Padding((int)((compact ? 12 : 20) * scale));
            _fullMetricFont ??= revenueValue.Font;
            _fullStockFont ??= profitValue.Font;
            revenueValue.Font = ordersValue.Font = compact ? _compactMetricFont : _fullMetricFont;
            profitValue.Font = compact ? _compactStockFont : _fullStockFont;
            revenueHint.Visible = ordersHint.Visible = profitHint.Visible = !compact;
            contentLayout.RowStyles[2].Height = (compact ? 112 : 144) * scale;

            if (detailsLayout.RowCount != (compact ? 2 : 1))
            {
                detailsLayout.SetCellPosition(inventoryCard, new TableLayoutPanelCellPosition(compact ? 0 : 1, compact ? 1 : 0));
                detailsLayout.ColumnCount = compact ? 1 : 2;
                detailsLayout.RowCount = compact ? 2 : 1;
                detailsLayout.ColumnStyles.Clear();
                detailsLayout.RowStyles.Clear();
                detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, compact ? 100F : 55F));
                if (!compact) detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
                detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, compact ? 70F : 100F));
                if (compact) detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
                bestSellersCard.Margin = compact ? new Padding(0, 0, 0, (int)(12 * scale)) : new Padding(0, 0, (int)(8 * scale), 0);
                inventoryCard.Margin = compact ? Padding.Empty : new Padding((int)(8 * scale), 0, 0, 0);
            }
            contentLayout.MinimumSize = new Size((int)((compact ? 620 : 680) * scale), (int)((compact ? 898 : 710) * scale));
            stockAlertsLayout.MinimumSize = new Size((int)((compact ? 620 : 680) * scale), (int)(440 * scale));
            var activeLayout = _showingStockAlerts ? stockAlertsLayout : contentLayout;
            activeLayout.Height = Math.Max(activeLayout.MinimumSize.Height,
                scrollContent.ClientSize.Height - scrollContent.Padding.Vertical);
            var minimum = new Size(0, activeLayout.MinimumSize.Height + scrollContent.Padding.Vertical);
            if (scrollContent.AutoScrollMinSize != minimum) scrollContent.AutoScrollMinSize = minimum;
        }
        finally
        {
            detailsLayout.ResumeLayout(true);
            contentLayout.ResumeLayout(true);
            _updatingLayout = false;
        }
    }
}
