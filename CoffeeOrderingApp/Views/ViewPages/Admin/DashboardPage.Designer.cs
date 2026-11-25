#nullable enable
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage
{
    private IContainer? components;
    private Panel rootPanel = null!;
    private Panel revenueCard = null!, ordersCard = null!, alertsCard = null!;
    private Panel chartCard = null!, chartHost = null!, topProductsCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, metricsLayout = null!, bodyLayout = null!;
    private TableLayoutPanel chartLayout = null!, topLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label revenueTitle = null!, revenueValue = null!;
    private Label ordersTitle = null!, ordersValue = null!;
    private Label alertsTitle = null!, alertsValue = null!;
    private Label chartTitle = null!, chartEmptyLabel = null!, topTitle = null!;
    private Button refreshButton = null!;
    private Chart revenueChart = null!;
    private DataGridView topProductsGrid = null!;
    private DataGridViewTextBoxColumn nameColumn = null!, qtyColumn = null!, amountColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        rootPanel = new Panel();
        mainLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        metricsLayout = new TableLayoutPanel();
        bodyLayout = new TableLayoutPanel();
        revenueCard = new Panel(); ordersCard = new Panel(); alertsCard = new Panel();
        chartCard = new Panel(); chartHost = new Panel(); topProductsCard = new Panel();
        chartLayout = new TableLayoutPanel(); topLayout = new TableLayoutPanel();
        titleLabel = new Label(); subtitleLabel = new Label();
        revenueTitle = new Label(); revenueValue = new Label();
        ordersTitle = new Label(); ordersValue = new Label();
        alertsTitle = new Label(); alertsValue = new Label();
        chartTitle = new Label(); chartEmptyLabel = new Label(); topTitle = new Label();
        refreshButton = new Button();
        revenueChart = new Chart();
        var revenueArea = new ChartArea("RevenueArea");
        var revenueSeries = new Series("Revenue");
        topProductsGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        qtyColumn = new DataGridViewTextBoxColumn();
        amountColumn = new DataGridViewTextBoxColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        metricsLayout.SuspendLayout();
        bodyLayout.SuspendLayout();
        chartCard.SuspendLayout();
        chartHost.SuspendLayout();
        topProductsCard.SuspendLayout();
        chartLayout.SuspendLayout();
        topLayout.SuspendLayout();
        ((ISupportInitialize)revenueChart).BeginInit();
        ((ISupportInitialize)topProductsGrid).BeginInit();

        rootPanel.Dock = DockStyle.Fill;
        rootPanel.BackColor = AppTheme.Colors.CreamBg;
        rootPanel.Padding = new Padding(28, 20, 28, 24);
        rootPanel.Controls.Add(mainLayout);

        mainLayout.Dock = DockStyle.Fill;
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 3;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(metricsLayout, 0, 1);
        mainLayout.Controls.Add(bodyLayout, 0, 2);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 2;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.SetColumnSpan(subtitleLabel, 2);

        titleLabel.Text = "Tổng quan hôm nay";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = $"Ngày {DateTime.Today:dd/MM/yyyy}";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        refreshButton.Text = "Làm mới";
        refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 6, 0, 4);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.BackColor = AppTheme.Colors.TealPrimary;
        refreshButton.ForeColor = Color.White;
        refreshButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        refreshButton.Cursor = Cursors.Hand;

        metricsLayout.Dock = DockStyle.Fill;
        metricsLayout.Margin = new Padding(0, 0, 0, 16);
        metricsLayout.ColumnCount = 3;
        metricsLayout.RowCount = 1;
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        metricsLayout.Controls.Add(revenueCard, 0, 0);
        metricsLayout.Controls.Add(ordersCard, 1, 0);
        metricsLayout.Controls.Add(alertsCard, 2, 0);

        BuildSimpleCard(revenueCard, revenueTitle, revenueValue, "Doanh thu hôm nay", AppTheme.Colors.TealPrimary, new Padding(0, 0, 8, 0));
        BuildSimpleCard(ordersCard, ordersTitle, ordersValue, "Hóa đơn hôm nay", AppTheme.Colors.TextPrimary, new Padding(8, 0, 8, 0));
        BuildSimpleCard(alertsCard, alertsTitle, alertsValue, "Mặt hàng sắp hết", AppTheme.Colors.TextPrimary, new Padding(8, 0, 0, 0));

        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Margin = Padding.Empty;
        bodyLayout.ColumnCount = 2;
        bodyLayout.RowCount = 1;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(chartCard, 0, 0);
        bodyLayout.Controls.Add(topProductsCard, 1, 0);

        chartCard.Dock = DockStyle.Fill;
        chartCard.Margin = new Padding(0, 0, 8, 0);
        chartCard.Padding = new Padding(20, 16, 20, 16);
        chartCard.BackColor = Color.White;
        chartCard.Controls.Add(chartLayout);

        chartLayout.Dock = DockStyle.Fill;
        chartLayout.ColumnCount = 1;
        chartLayout.RowCount = 2;
        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chartTitle.Text = "Doanh thu theo giờ (Hôm nay)";
        chartTitle.Dock = DockStyle.Fill;
        chartTitle.Font = AppTheme.Typography.SemiBoldFace(12F);

        chartHost.Dock = DockStyle.Fill;
        chartHost.BackColor = Color.White;
        chartEmptyLabel.Text = "Chưa có doanh thu hôm nay";
        chartEmptyLabel.Dock = DockStyle.Fill;
        chartEmptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        chartEmptyLabel.ForeColor = AppTheme.Colors.TextMuted;
        chartEmptyLabel.Visible = false;

        // Control Chart chuẩn của WinForms.DataVisualization (không dùng OnPaint tự vẽ).
        revenueChart.Dock = DockStyle.Fill;
        revenueChart.BackColor = Color.White;
        revenueChart.BorderlineDashStyle = ChartDashStyle.NotSet;
        revenueChart.TabStop = false;
        revenueArea.BackColor = Color.White;
        revenueArea.AxisX.LineColor = Color.FromArgb(220, 228, 223);
        revenueArea.AxisX.MajorGrid.Enabled = false;
        revenueArea.AxisX.MajorTickMark.Enabled = false;
        revenueArea.AxisX.Interval = 3;
        revenueArea.AxisX.LabelStyle.Font = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisX.LabelStyle.ForeColor = AppTheme.Colors.TextMuted;
        revenueArea.AxisY.Minimum = 0;
        revenueArea.AxisY.Title = "Nghìn đồng";
        revenueArea.AxisY.TitleFont = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisY.TitleForeColor = AppTheme.Colors.TextMuted;
        revenueArea.AxisY.LineColor = Color.Transparent;
        revenueArea.AxisY.MajorTickMark.Enabled = false;
        revenueArea.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 238, 234);
        revenueArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
        revenueArea.AxisY.LabelStyle.Font = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisY.LabelStyle.ForeColor = AppTheme.Colors.TextMuted;
        revenueChart.ChartAreas.Add(revenueArea);

        revenueSeries.ChartArea = "RevenueArea";
        revenueSeries.ChartType = SeriesChartType.Column;
        revenueSeries.Color = AppTheme.Colors.TealPrimary;
        revenueSeries.IsVisibleInLegend = false;
        revenueSeries.CustomProperties = "PointWidth=0.6, MaxPixelPointWidth=28";
        revenueChart.Series.Add(revenueSeries);

        chartHost.Controls.Add(chartEmptyLabel);
        chartHost.Controls.Add(revenueChart);

        chartLayout.Controls.Add(chartTitle, 0, 0);
        chartLayout.Controls.Add(chartHost, 0, 1);

        topProductsCard.Dock = DockStyle.Fill;
        topProductsCard.Margin = new Padding(8, 0, 0, 0);
        topProductsCard.Padding = new Padding(20, 16, 20, 16);
        topProductsCard.BackColor = Color.White;
        topProductsCard.Controls.Add(topLayout);

        topLayout.Dock = DockStyle.Fill;
        topLayout.ColumnCount = 1;
        topLayout.RowCount = 2;
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        topTitle.Text = "Món bán chạy hôm nay";
        topTitle.Dock = DockStyle.Fill;
        topTitle.Font = AppTheme.Typography.SemiBoldFace(12F);
        topLayout.Controls.Add(topTitle, 0, 0);
        topLayout.Controls.Add(topProductsGrid, 0, 1);

        var headerStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(246, 248, 247),
            ForeColor = AppTheme.Colors.TextSecondary,
            Font = AppTheme.Typography.SemiBoldFace(9.5F),
            Padding = new Padding(8, 0, 8, 0),
            SelectionBackColor = Color.FromArgb(246, 248, 247),
            SelectionForeColor = AppTheme.Colors.TextSecondary
        };
        var bodyStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = AppTheme.Colors.TextPrimary,
            Font = AppTheme.Typography.Regular(10F),
            Padding = new Padding(8, 0, 8, 0),
            SelectionBackColor = AppTheme.Colors.TealLightBg,
            SelectionForeColor = AppTheme.Colors.TextPrimary
        };
        var centerStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        var moneyStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Format = "#,##0'đ'",
            FormatProvider = CultureInfo.GetCultureInfo("vi-VN"),
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };

        topProductsGrid.Dock = DockStyle.Fill;
        topProductsGrid.BackgroundColor = Color.White;
        topProductsGrid.BorderStyle = BorderStyle.None;
        topProductsGrid.ReadOnly = true;
        topProductsGrid.AllowUserToAddRows = false;
        topProductsGrid.AllowUserToDeleteRows = false;
        topProductsGrid.AllowUserToResizeRows = false;
        topProductsGrid.AutoGenerateColumns = false;
        topProductsGrid.RowHeadersVisible = false;
        topProductsGrid.MultiSelect = false;
        topProductsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        topProductsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        topProductsGrid.EnableHeadersVisualStyles = false;
        topProductsGrid.ColumnHeadersHeight = 42;
        topProductsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        topProductsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        topProductsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        topProductsGrid.GridColor = Color.FromArgb(237, 240, 238);
        topProductsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        topProductsGrid.DefaultCellStyle = bodyStyle;
        topProductsGrid.RowTemplate.Height = 48;

        nameColumn.HeaderText = "Món";
        nameColumn.FillWeight = 52F;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        qtyColumn.HeaderText = "SL";
        qtyColumn.FillWeight = 16F;
        qtyColumn.DefaultCellStyle = centerStyle;

        amountColumn.HeaderText = "Doanh thu";
        amountColumn.FillWeight = 32F;
        amountColumn.DefaultCellStyle = moneyStyle;

        topProductsGrid.Columns.AddRange(nameColumn, qtyColumn, amountColumn);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "DashboardPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)revenueChart).EndInit();
        ((ISupportInitialize)topProductsGrid).EndInit();
        topLayout.ResumeLayout(false);
        chartHost.ResumeLayout(false);
        chartLayout.ResumeLayout(false);
        topProductsCard.ResumeLayout(false);
        chartCard.ResumeLayout(false);
        bodyLayout.ResumeLayout(false);
        metricsLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        rootPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void BuildSimpleCard(Panel card, Label title, Label value, string titleText, Color valueColor, Padding margin)
    {
        card.Dock = DockStyle.Fill;
        card.Margin = margin;
        card.Padding = new Padding(20, 14, 20, 14);
        card.BackColor = Color.White;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        title.Text = titleText;
        title.Dock = DockStyle.Fill;
        title.ForeColor = AppTheme.Colors.TextMuted;
        title.Font = AppTheme.Typography.Regular(9.5F);

        value.Text = "—";
        value.Dock = DockStyle.Fill;
        value.ForeColor = valueColor;
        value.Font = AppTheme.Typography.SemiBoldFace(22F);
        value.AutoEllipsis = true;

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(value, 0, 1);
        card.Controls.Add(layout);
    }
}
