using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage : UserControl, IDashboardView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private bool _activated, _viewClosed, _loading, _updatingLayout;
    // AppTheme dùng cache Font chung; View chỉ mượn, không Dispose các Font này.
    private readonly Font _compactMetricFont = AppTheme.Typography.SemiBoldFace(18F);
    private readonly Font _fullMetricFont = AppTheme.Typography.SemiBoldFace(24F);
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
        SetPeriodButton(dayButton, ReportPeriod == DashboardPeriod.Day);
        SetPeriodButton(monthButton, ReportPeriod == DashboardPeriod.Month);
        SetPeriodButton(yearButton, ReportPeriod == DashboardPeriod.Year);
    }

    private void SetPeriodButton(Button button, bool selected)
    {
        button.BackColor = selected ? AppTheme.Colors.TealPrimary : AppTheme.Colors.SurfacePaper;
        button.ForeColor = selected ? Color.White : AppTheme.Colors.TextMuted;
        button.Enabled = !_loading;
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
        revenueValue.Text = ordersValue.Text = averageValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Đang tải dữ liệu…";
        revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        bestSubtitle.Text = "Đang tải dữ liệu…";
        productsGrid.Rows.Clear();
        ShowChartMessage("Đang tải dữ liệu…");
    }

    public void ShowLoading()
    {
        _loading = true;
        exportButton.Enabled = false;
        refreshButton.Enabled = false;
        refreshButton.Text = "Đang tải…";
        reportDatePicker.Enabled = false;
        UpdatePeriodButtons();
        ResetDashboard();
    }

    private void FinishLoading()
    {
        _loading = false;
        refreshButton.Enabled = true;
        refreshButton.Text = "Làm mới";
        reportDatePicker.Enabled = true;
        UpdatePeriodButtons();
    }

    public void ShowLoadError(string message)
    {
        revenueValue.Text = ordersValue.Text = averageValue.Text = "—";
        revenueHint.Text = ordersHint.Text = "Không tải được dữ liệu";
        bestSubtitle.Text = "Không tải được dữ liệu · Nhấn Làm mới để thử lại";
        productsGrid.Rows.Clear();
        ShowChartMessage("Không tải được biểu đồ · Nhấn Làm mới để thử lại");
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
        ordersHint.Text = "Hóa đơn đã thanh toán trong kỳ";
        averageValue.Text = Money(averageOrderValue);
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
        revenueValue.AccessibleDescription = revenueHint.Text;
        ShowRevenueChart(data);
        exportButton.Enabled = true;
        FinishLoading();
    }

    private void ShowChartMessage(string message)
    {
        revenueChart.Series["Revenue"].Points.Clear();
        chartSubtitle.Text = message;
        revenueChart.Visible = false;
        chartMessage.Text = message;
        chartMessage.Visible = true;
    }

    private void ShowRevenueChart(DashboardDto data)
    {
        var points = data.RevenuePoints;
        var series = revenueChart.Series["Revenue"];
        series.Points.Clear();
        decimal maximum = points.Count == 0 ? 0 : points.Max(p => Math.Abs(p.Revenue));
        decimal unit = maximum >= 1_000_000_000m ? 1_000_000_000m : maximum >= 1_000_000m ? 1_000_000m : 1000m;
        var area = revenueChart.ChartAreas["RevenueArea"];
        area.AxisY.Title = unit == 1_000_000_000m ? "Tỷ đồng" : unit == 1_000_000m ? "Triệu đồng" : "Nghìn đồng";
        area.AxisY.Minimum = points.Any(p => p.Revenue < 0) ? double.NaN : 0;
        area.AxisY.Maximum = maximum == 0 ? 1 : double.NaN;
        area.AxisY.Interval = double.NaN;
        area.AxisX.Minimum = 0.5;
        area.AxisX.Maximum = Math.Max(1, points.Count) + 0.5;
        area.AxisX.Interval = ReportPeriod switch
        {
            DashboardPeriod.Month => 5,
            DashboardPeriod.Year => 2,
            _ => 3
        };
        area.AxisX.IntervalOffset = 0;
        area.AxisX.CustomLabels.Clear();
        area.AxisX.Title = ReportPeriod switch
        {
            DashboardPeriod.Month => "Ngày trong tháng",
            DashboardPeriod.Year => "Tháng trong năm",
            _ => "Giờ trong ngày"
        };
        chartTitle.Text = ReportPeriod switch
        {
            DashboardPeriod.Month => "Doanh thu theo ngày",
            DashboardPeriod.Year => "Doanh thu theo tháng",
            _ => "Doanh thu theo giờ"
        };
        string labelFormat = ReportPeriod switch
        {
            DashboardPeriod.Month => "dd",
            DashboardPeriod.Year => "MM",
            _ => "HH:mm"
        };
        for (int i = 0; i < points.Count; i++)
        {
            var point = points[i];
            // Chỉ chuyển sang double ở lớp View; tiền trong Service/DTO vẫn là decimal.
            int index = series.Points.AddXY(i + 1, (double)(point.Revenue / unit));
            series.Points[index].AxisLabel = point.Time.ToString(labelFormat, Vietnamese);
            if (i % (int)area.AxisX.Interval == 0)
                area.AxisX.CustomLabels.Add(i + 1 - area.AxisX.Interval / 2,
                    i + 1 + area.AxisX.Interval / 2, point.Time.ToString(labelFormat, Vietnamese));
            string time = ReportPeriod == DashboardPeriod.Year ? point.Time.ToString("MM/yyyy", Vietnamese)
                : ReportPeriod == DashboardPeriod.Month ? point.Time.ToString("dd/MM/yyyy", Vietnamese)
                : point.Time.ToString("dd/MM/yyyy HH:mm", Vietnamese);
            series.Points[index].ToolTip = time + "\nDoanh thu: " + Money(point.Revenue);
        }
        bool hasRevenue = maximum > 0;
        chartSubtitle.Text = ReportPeriod switch
        {
            DashboardPeriod.Month => $"{points.Count} ngày trong tháng {data.StartDate:MM/yyyy}",
            DashboardPeriod.Year => $"12 tháng trong năm {data.StartDate:yyyy}",
            _ => $"24 giờ trong ngày {data.StartDate:dd/MM/yyyy}"
        };
        revenueChart.AccessibleDescription = string.Join("; ", points.Select(p => $"{p.Time:dd/MM/yyyy HH:mm}: {Money(p.Revenue)}"));
        chartMessage.Text = "Chưa có doanh thu trong kỳ đã chọn";
        chartMessage.Visible = !hasRevenue;
        revenueChart.Visible = hasRevenue;
        area.RecalculateAxesScale();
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
        if (_updatingLayout || IsDisposed || Disposing) return;
        _updatingLayout = true;
        contentLayout.SuspendLayout();
        detailsLayout.SuspendLayout();
        try
        {
            float scale = DeviceDpi / 96f;
            int availableWidth = scrollContent.ClientSize.Width - (int)(56 * scale)
                - SystemInformation.VerticalScrollBarWidth;
            bool compact = availableWidth < 1000 * scale || scrollContent.ClientSize.Height < 740 * scale;
            // Chỉ xếp dọc khi thực sự hẹp, tránh kéo dài cả trang ở kích thước thông thường.
            bool stackDetails = availableWidth < 800 * scale;
            scrollContent.Padding = compact ? new Padding((int)(18 * scale), (int)(12 * scale), (int)(18 * scale), (int)(12 * scale))
                : new Padding((int)(28 * scale), (int)(20 * scale), (int)(28 * scale), (int)(20 * scale));
            revenueCard.Padding = ordersCard.Padding = averageCard.Padding = compact
                ? new Padding((int)(12 * scale), (int)(10 * scale), (int)(12 * scale), (int)(10 * scale))
                : new Padding((int)(22 * scale), (int)(14 * scale), (int)(22 * scale), (int)(14 * scale));
            revenueValue.Font = ordersValue.Font = averageValue.Font = compact ? _compactMetricFont : _fullMetricFont;
            revenueHint.Visible = ordersHint.Visible = averageHint.Visible = !compact;
            metricsLayout.Margin = new Padding(0, 0, 0, (int)((compact ? 12 : 16) * scale));
            contentLayout.RowStyles[0].Height = (compact ? 84 : 108) * scale;
            contentLayout.RowStyles[1].Height = (compact ? 68 : 72) * scale;
            contentLayout.RowStyles[2].Height = (compact ? 104 : 144) * scale;
            headingLayout.RowStyles[0].Height = (compact ? 52 : 60) * scale;
            chartCard.Padding = bestSellersCard.Padding = new Padding((int)((compact ? 16 : 24) * scale));

            if (detailsLayout.RowCount != (stackDetails ? 2 : 1))
            {
                detailsLayout.SetCellPosition(bestSellersCard, new TableLayoutPanelCellPosition(stackDetails ? 0 : 1, 0));
                detailsLayout.SetCellPosition(chartCard, new TableLayoutPanelCellPosition(0, stackDetails ? 1 : 0));
                detailsLayout.ColumnCount = stackDetails ? 1 : 2;
                detailsLayout.RowCount = stackDetails ? 2 : 1;
                detailsLayout.ColumnStyles.Clear();
                detailsLayout.RowStyles.Clear();
                detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, stackDetails ? 100F : 55F));
                if (!stackDetails) detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
                detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, stackDetails ? 55F : 100F));
                if (stackDetails) detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
                bestSellersCard.Margin = stackDetails ? new Padding(0, 0, 0, (int)(12 * scale)) : new Padding((int)(8 * scale), 0, 0, 0);
                chartCard.Margin = stackDetails ? Padding.Empty : new Padding(0, 0, (int)(8 * scale), 0);
            }
            // Như InventoryPage: co theo viewport, chỉ cuộn ngoài khi nhỏ hơn chiều cao tối thiểu.
            contentLayout.MinimumSize = new Size((int)(620 * scale), (int)((stackDetails ? 1044 : compact ? 680 : 880) * scale));
            stockAlertsLayout.MinimumSize = new Size((int)((compact ? 620 : 680) * scale), (int)(440 * scale));
            var activeLayout = _showingStockAlerts ? stockAlertsLayout : contentLayout;
            activeLayout.Height = Math.Max(activeLayout.MinimumSize.Height,
                scrollContent.ClientSize.Height - scrollContent.Padding.Vertical);
            var minimum = new Size(activeLayout.MinimumSize.Width + scrollContent.Padding.Horizontal,
                activeLayout.MinimumSize.Height + scrollContent.Padding.Vertical);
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
