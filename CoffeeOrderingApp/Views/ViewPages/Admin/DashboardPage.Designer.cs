#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CoffeeOrderingApp.Utils;


namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage
{
    private IContainer? components;
    private Panel scrollContent = null!;
    private TableLayoutPanel headingLayout = null!;
    private TableLayoutPanel contentLayout = null!, metricsLayout = null!, detailsLayout = null!;
    private TableLayoutPanel revenueLayout = null!, ordersLayout = null!, averageLayout = null!;
    private TableLayoutPanel chartLayout = null!, bestLayout = null!;
    private Panel revenueCard = null!, ordersCard = null!, averageCard = null!;
    private Panel chartCard = null!, chartHost = null!, bestSellersCard = null!;
    private Label titleLabel = null!, subtitleLabel = null!, calculationNote = null!;
    private Label revenueTitle = null!, revenueValue = null!, revenueHint = null!;
    private Label ordersTitle = null!, ordersValue = null!, ordersHint = null!;
    private Label averageTitle = null!, averageValue = null!, averageHint = null!;
    private Label chartTitle = null!, chartSubtitle = null!, chartMessage = null!;
    private Label bestTitle = null!, bestSubtitle = null!, bestNote = null!;
    private Chart revenueChart = null!;
    private Button refreshButton = null!;
    private TableLayoutPanel stockAlertsLayout = null!;
    private Label stockAlertHint = null!;
    private TableLayoutPanel filterLayout = null!;
    private FlowLayoutPanel periodButtons = null!;
    private Button dayButton = null!, monthButton = null!, yearButton = null!, exportButton = null!;
    private DateTimePicker reportDatePicker = null!;
    private DataGridView productsGrid = null!;
    private DataGridViewTextBoxColumn rankColumn = null!, nameColumn = null!, quantityColumn = null!, amountColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        components = new Container();
        scrollContent = new Panel();
        headingLayout = new TableLayoutPanel();
        contentLayout = new TableLayoutPanel(); metricsLayout = new TableLayoutPanel(); detailsLayout = new TableLayoutPanel();
        revenueLayout = new TableLayoutPanel(); ordersLayout = new TableLayoutPanel(); averageLayout = new TableLayoutPanel();
        chartLayout = new TableLayoutPanel(); bestLayout = new TableLayoutPanel();
        revenueCard = new Panel(); ordersCard = new Panel(); averageCard = new Panel();
        chartCard = new Panel(); chartHost = new Panel(); bestSellersCard = new Panel();
        titleLabel = new Label(); subtitleLabel = new Label(); calculationNote = new Label();
        revenueTitle = new Label(); revenueValue = new Label(); revenueHint = new Label();
        ordersTitle = new Label(); ordersValue = new Label(); ordersHint = new Label();
        averageTitle = new Label(); averageValue = new Label(); averageHint = new Label();
        chartTitle = new Label(); chartSubtitle = new Label(); chartMessage = new Label();
        bestTitle = new Label(); bestSubtitle = new Label(); bestNote = new Label();
        revenueChart = new Chart();
        ChartArea revenueArea = new ChartArea();
        Series revenueSeries = new Series();
        refreshButton = new Button();
        filterLayout = new TableLayoutPanel();
        periodButtons = new FlowLayoutPanel();
        dayButton = new Button(); monthButton = new Button(); yearButton = new Button();
        exportButton = new Button(); reportDatePicker = new DateTimePicker();
        productsGrid = new DataGridView();
        rankColumn = new DataGridViewTextBoxColumn(); nameColumn = new DataGridViewTextBoxColumn();
        quantityColumn = new DataGridViewTextBoxColumn(); amountColumn = new DataGridViewTextBoxColumn();
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle bodyStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle centeredStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle quantityStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle moneyStyle = new DataGridViewCellStyle();
        SuspendLayout();
        scrollContent.SuspendLayout(); contentLayout.SuspendLayout(); headingLayout.SuspendLayout();
        metricsLayout.SuspendLayout(); detailsLayout.SuspendLayout(); revenueCard.SuspendLayout(); ordersCard.SuspendLayout();
        averageCard.SuspendLayout(); chartCard.SuspendLayout(); chartHost.SuspendLayout(); bestSellersCard.SuspendLayout();
        revenueLayout.SuspendLayout(); ordersLayout.SuspendLayout(); averageLayout.SuspendLayout();
        chartLayout.SuspendLayout(); bestLayout.SuspendLayout();
        ((ISupportInitialize)productsGrid).BeginInit();
        ((ISupportInitialize)revenueChart).BeginInit();

        // Vùng nội dung có kích thước tối thiểu, cuộn theo DPI khi cửa sổ nhỏ.
        scrollContent.Name = "scrollContent"; scrollContent.Dock = DockStyle.Fill;
        scrollContent.AutoScroll = true; scrollContent.Padding = new Padding(28, 20, 28, 20);
        InitializeStockAlerts();
        scrollContent.Controls.Add(stockAlertsLayout);
        scrollContent.Controls.Add(contentLayout); scrollContent.Layout += ScrollContent_Layout;
        contentLayout.Name = "contentLayout"; contentLayout.Dock = DockStyle.Top; contentLayout.Height = 880;
        contentLayout.MinimumSize = new Size(620, 880); contentLayout.Margin = Padding.Empty;
        contentLayout.ColumnCount = 1; contentLayout.RowCount = 5;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        contentLayout.Controls.Add(headingLayout, 0, 0); contentLayout.Controls.Add(filterLayout, 0, 1);
        contentLayout.Controls.Add(metricsLayout, 0, 2); contentLayout.Controls.Add(detailsLayout, 0, 3); contentLayout.Controls.Add(calculationNote, 0, 4);
        headingLayout.Dock = DockStyle.Fill; headingLayout.Margin = Padding.Empty;
        headingLayout.ColumnCount = 2; headingLayout.RowCount = 2;
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        headingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        headingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headingLayout.Controls.Add(titleLabel, 0, 0); headingLayout.Controls.Add(subtitleLabel, 0, 1);
        headingLayout.SetColumnSpan(subtitleLabel, 2);
        headingLayout.Controls.Add(exportButton, 1, 0);
        titleLabel.Text = "Tổng quan bán hàng"; titleLabel.Dock = DockStyle.Fill; titleLabel.Margin = Padding.Empty;
        titleLabel.UseMnemonic = false; titleLabel.AutoEllipsis = true;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(23F); titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.Dock = DockStyle.Fill; subtitleLabel.Margin = Padding.Empty; subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        refreshButton.Name = "refreshButton"; refreshButton.Text = "Làm mới"; refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 8, 0, 8); refreshButton.BackColor = AppTheme.Colors.TealPrimary;
        refreshButton.ForeColor = Color.White; refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0; refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Font = AppTheme.Typography.SemiBoldFace(10F); refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealHover;
        refreshButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TealPressed;

        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Margin = new Padding(0, 0, 0, 12);
        filterLayout.BackColor = AppTheme.Colors.SurfacePaper; filterLayout.Padding = new Padding(12, 4, 12, 4);
        filterLayout.ColumnCount = 3;
        filterLayout.RowCount = 1;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Controls.Add(periodButtons, 0, 0);
        filterLayout.Controls.Add(refreshButton, 1, 0);
        filterLayout.Controls.Add(reportDatePicker, 2, 0);
        periodButtons.Dock = DockStyle.Fill;
        periodButtons.Margin = new Padding(0, 0, 0, 8);
        periodButtons.WrapContents = false;
        periodButtons.Controls.AddRange(new Control[] { dayButton, monthButton, yearButton });
        dayButton.Name = "dayButton"; dayButton.Text = "Theo ngày";
        monthButton.Name = "monthButton"; monthButton.Text = "Theo tháng";
        yearButton.Name = "yearButton"; yearButton.Text = "Theo năm";
        dayButton.Size = new Size(100, 38);
        dayButton.Margin = new Padding(0, 0, 4, 0);
        dayButton.FlatStyle = FlatStyle.Flat;
        dayButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        dayButton.UseVisualStyleBackColor = false;
        dayButton.FlatAppearance.BorderSize = 0; dayButton.Font = AppTheme.Typography.SemiBoldFace(9F);
        dayButton.Cursor = Cursors.Hand;
        monthButton.Size = new Size(100, 38);
        monthButton.Margin = new Padding(0, 0, 4, 0);
        monthButton.FlatStyle = FlatStyle.Flat;
        monthButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        monthButton.UseVisualStyleBackColor = false;
        monthButton.FlatAppearance.BorderSize = 0; monthButton.Font = AppTheme.Typography.SemiBoldFace(9F);
        monthButton.Cursor = Cursors.Hand;
        yearButton.Size = new Size(100, 38);
        yearButton.Margin = new Padding(0, 0, 4, 0);
        yearButton.FlatStyle = FlatStyle.Flat;
        yearButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        yearButton.UseVisualStyleBackColor = false;
        yearButton.FlatAppearance.BorderSize = 0; yearButton.Font = AppTheme.Typography.SemiBoldFace(9F);
        yearButton.Cursor = Cursors.Hand;
        refreshButton.Margin = new Padding(0, 4, 12, 12);
        reportDatePicker.Name = "reportDatePicker"; reportDatePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        reportDatePicker.Margin = new Padding(0, 0, 0, 8); reportDatePicker.Font = AppTheme.Typography.Regular(10F);
        reportDatePicker.Format = DateTimePickerFormat.Custom;
        reportDatePicker.CustomFormat = "dd/MM/yyyy";
        reportDatePicker.AccessibleName = "Ngày trong kỳ báo cáo";
        exportButton.Name = "exportButton"; exportButton.Text = "Xuất CSV";
        exportButton.Dock = DockStyle.Fill;
        exportButton.Margin = new Padding(0, 6, 0, 10);
        exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        exportButton.BackColor = Color.White;
        exportButton.UseVisualStyleBackColor = false;
        exportButton.Enabled = false;
        exportButton.Font = AppTheme.Typography.SemiBoldFace(10F); exportButton.ForeColor = AppTheme.Colors.TealPrimary;
        exportButton.Cursor = Cursors.Hand;
        exportButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;

        // Các thẻ trắng phân tách bằng khoảng trống thay vì viền đen.
        metricsLayout.Dock = DockStyle.Fill; metricsLayout.Margin = new Padding(0, 0, 0, 16);
        metricsLayout.ColumnCount = 3; metricsLayout.RowCount = 1;
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        metricsLayout.Controls.Add(revenueCard, 0, 0); metricsLayout.Controls.Add(ordersCard, 1, 0); metricsLayout.Controls.Add(averageCard, 2, 0);
        revenueCard.Dock = DockStyle.Fill; revenueCard.Margin = new Padding(0, 0, 8, 0);
        revenueCard.Padding = new Padding(22, 14, 22, 14); revenueCard.BackColor = AppTheme.Colors.TealLightBg;
        revenueCard.BorderStyle = BorderStyle.None; revenueCard.Controls.Add(revenueLayout);
        ordersCard.Dock = DockStyle.Fill; ordersCard.Margin = new Padding(8, 0, 8, 0);
        ordersCard.Padding = new Padding(22, 14, 22, 14); ordersCard.BackColor = Color.White;
        ordersCard.BorderStyle = BorderStyle.None; ordersCard.Controls.Add(ordersLayout);
        averageCard.Dock = DockStyle.Fill; averageCard.Margin = new Padding(8, 0, 0, 0);
        averageCard.Padding = new Padding(22, 14, 22, 14); averageCard.BackColor = AppTheme.Colors.SurfacePaper;
        averageCard.BorderStyle = BorderStyle.None; averageCard.Controls.Add(averageLayout);
        revenueLayout.Dock = DockStyle.Fill; revenueLayout.ColumnCount = 1; revenueLayout.RowCount = 3;
        revenueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        revenueLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        revenueLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        revenueLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        revenueLayout.Controls.Add(revenueTitle, 0, 0); revenueLayout.Controls.Add(revenueValue, 0, 1); revenueLayout.Controls.Add(revenueHint, 0, 2);
        ordersLayout.Dock = DockStyle.Fill; ordersLayout.ColumnCount = 1; ordersLayout.RowCount = 3;
        ordersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        ordersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        ordersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        ordersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ordersLayout.Controls.Add(ordersTitle, 0, 0); ordersLayout.Controls.Add(ordersValue, 0, 1); ordersLayout.Controls.Add(ordersHint, 0, 2);
        averageLayout.Dock = DockStyle.Fill; averageLayout.ColumnCount = 1; averageLayout.RowCount = 3;
        averageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        averageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        averageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        averageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        averageLayout.Controls.Add(averageTitle, 0, 0); averageLayout.Controls.Add(averageValue, 0, 1); averageLayout.Controls.Add(averageHint, 0, 2);
        revenueTitle.Text = "Doanh thu trong kỳ"; revenueTitle.Dock = DockStyle.Fill;
        revenueTitle.Margin = Padding.Empty; revenueTitle.ForeColor = AppTheme.Colors.TealPrimary;
        revenueTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        revenueValue.Text = "—"; revenueValue.Dock = DockStyle.Fill; revenueValue.Margin = Padding.Empty;
        revenueValue.Name = "revenueValue"; revenueValue.Font = AppTheme.Typography.SemiBoldFace(24F); revenueValue.AutoEllipsis = true;
        revenueValue.ForeColor = AppTheme.Colors.TealPrimary;
        revenueHint.Dock = DockStyle.Fill; revenueHint.Margin = Padding.Empty;
        revenueHint.Font = AppTheme.Typography.Regular(9F); revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        ordersTitle.Text = "Đơn đã thanh toán"; ordersTitle.Dock = DockStyle.Fill;
        ordersTitle.Margin = Padding.Empty; ordersTitle.ForeColor = AppTheme.Colors.TextMuted;
        ordersValue.Text = "—"; ordersValue.Dock = DockStyle.Fill; ordersValue.Margin = Padding.Empty;
        ordersTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        ordersValue.Name = "ordersValue"; ordersValue.Font = AppTheme.Typography.SemiBoldFace(24F); ordersValue.AutoEllipsis = true;
        ordersHint.Dock = DockStyle.Fill; ordersHint.Margin = Padding.Empty;
        ordersHint.Font = AppTheme.Typography.Regular(9F); ordersHint.ForeColor = AppTheme.Colors.TextMuted;
        averageTitle.Text = "Giá trị trung bình"; averageTitle.Dock = DockStyle.Fill;
        averageTitle.Margin = Padding.Empty; averageTitle.ForeColor = AppTheme.Colors.TextMuted;
        averageTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        averageValue.Name = "averageValue"; averageValue.Text = "—"; averageValue.Dock = DockStyle.Fill;
        averageValue.Margin = Padding.Empty; averageValue.Font = AppTheme.Typography.SemiBoldFace(24F); averageValue.AutoEllipsis = true;
        averageValue.ForeColor = AppTheme.Colors.TextPrimary;
        averageHint.Text = "Doanh thu trên mỗi hóa đơn"; averageHint.Dock = DockStyle.Fill; averageHint.Margin = Padding.Empty;
        averageHint.Font = AppTheme.Typography.Regular(9F); averageHint.ForeColor = AppTheme.Colors.TextMuted;


        detailsLayout.Dock = DockStyle.Fill; detailsLayout.Margin = Padding.Empty;
        detailsLayout.ColumnCount = 2; detailsLayout.RowCount = 1;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Controls.Add(chartCard, 0, 0); detailsLayout.Controls.Add(bestSellersCard, 1, 0);
        chartCard.Dock = DockStyle.Fill; chartCard.Margin = new Padding(0, 0, 8, 0); chartCard.Padding = new Padding(24);
        chartCard.BackColor = Color.White; chartCard.BorderStyle = BorderStyle.None; chartCard.Controls.Add(chartLayout);
        bestSellersCard.Dock = DockStyle.Fill; bestSellersCard.Margin = new Padding(8, 0, 0, 0); bestSellersCard.Padding = new Padding(24);
        bestSellersCard.BackColor = Color.White; bestSellersCard.BorderStyle = BorderStyle.None; bestSellersCard.Controls.Add(bestLayout);
        chartLayout.Dock = DockStyle.Fill; chartLayout.ColumnCount = 1; chartLayout.RowCount = 3; chartLayout.Margin = Padding.Empty;
        chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chartLayout.Controls.Add(chartTitle, 0, 0); chartLayout.Controls.Add(chartSubtitle, 0, 1);
        chartLayout.Controls.Add(chartHost, 0, 2);
        chartTitle.Name = "chartTitle"; chartTitle.Text = "Doanh thu theo giờ"; chartTitle.Dock = DockStyle.Fill;
        chartTitle.Margin = Padding.Empty; chartTitle.Font = AppTheme.Typography.SemiBoldFace(13F);
        chartSubtitle.Text = "Đơn đã thanh toán trong kỳ"; chartSubtitle.Dock = DockStyle.Fill; chartSubtitle.Margin = Padding.Empty;
        chartSubtitle.ForeColor = AppTheme.Colors.TextMuted; chartSubtitle.Font = AppTheme.Typography.Regular(9F);
        chartHost.Dock = DockStyle.Fill; chartHost.Margin = Padding.Empty; chartHost.BackColor = Color.White;
        chartHost.Controls.Add(chartMessage); chartHost.Controls.Add(revenueChart);
        chartMessage.Name = "chartMessage"; chartMessage.Text = "Chọn kỳ để xem doanh thu";
        chartMessage.Dock = DockStyle.Fill; chartMessage.TextAlign = ContentAlignment.MiddleCenter;
        chartMessage.ForeColor = AppTheme.Colors.TextMuted; chartMessage.BackColor = Color.White;
        chartMessage.Font = AppTheme.Typography.Regular(10F); chartMessage.Visible = false;

        // Control Chart của WinForms.DataVisualization, không dùng Paint/Graphics tùy chỉnh.
        revenueChart.Name = "revenueChart"; revenueChart.Dock = DockStyle.Fill; revenueChart.Margin = Padding.Empty;
        revenueChart.BackColor = Color.White; revenueChart.BorderlineDashStyle = ChartDashStyle.NotSet;
        revenueChart.AccessibleName = "Biểu đồ doanh thu theo kỳ"; revenueChart.TabStop = false;
        revenueArea.Name = "RevenueArea"; revenueArea.BackColor = Color.White;
        revenueArea.AxisX.LineColor = Color.FromArgb(220, 228, 223);
        revenueArea.AxisX.MajorGrid.Enabled = false; revenueArea.AxisX.MajorTickMark.Enabled = false;
        revenueArea.AxisX.LabelStyle.Font = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisX.LabelStyle.ForeColor = AppTheme.Colors.TextMuted;
        revenueArea.AxisX.IsLabelAutoFit = false;
        revenueArea.AxisX.TitleFont = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisX.TitleForeColor = AppTheme.Colors.TextMuted;
        revenueArea.AxisY.Minimum = 0; revenueArea.AxisY.Title = "Nghìn đồng";
        revenueArea.AxisY.TitleFont = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisY.TitleForeColor = AppTheme.Colors.TextMuted;
        revenueArea.AxisY.LineColor = Color.Transparent; revenueArea.AxisY.MajorTickMark.Enabled = false;
        revenueArea.AxisY.MajorGrid.LineColor = Color.FromArgb(232, 238, 234);
        revenueArea.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
        revenueArea.AxisY.LabelStyle.Font = AppTheme.Typography.Regular(8.5F);
        revenueArea.AxisY.LabelStyle.ForeColor = AppTheme.Colors.TextMuted; revenueArea.AxisY.LabelStyle.Format = "0.##";
        revenueChart.ChartAreas.Add(revenueArea);
        revenueSeries.Name = "Revenue"; revenueSeries.ChartArea = "RevenueArea";
        revenueSeries.ChartType = SeriesChartType.Column; revenueSeries.Color = AppTheme.Colors.TealPrimary;
        revenueSeries.XValueType = ChartValueType.Int32; revenueSeries.YValueType = ChartValueType.Double;
        revenueSeries.IsVisibleInLegend = false; revenueSeries.CustomProperties = "PointWidth=0.6, MaxPixelPointWidth=30";
        revenueChart.Series.Add(revenueSeries);
        bestLayout.Dock = DockStyle.Fill; bestLayout.ColumnCount = 1; bestLayout.RowCount = 4;
        bestLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        bestLayout.Controls.Add(bestTitle, 0, 0); bestLayout.Controls.Add(bestSubtitle, 0, 1);
        bestLayout.Controls.Add(productsGrid, 0, 2); bestLayout.Controls.Add(bestNote, 0, 3);
        bestTitle.Text = "Sản phẩm bán chạy"; bestTitle.Dock = DockStyle.Fill;
        bestTitle.Margin = Padding.Empty; bestTitle.Font = AppTheme.Typography.SemiBoldFace(13F);
        bestSubtitle.Dock = DockStyle.Fill; bestSubtitle.Margin = Padding.Empty;
        bestSubtitle.ForeColor = AppTheme.Colors.TextMuted; bestSubtitle.Font = AppTheme.Typography.Regular(9F);
        bestNote.Text = "Doanh số trước giảm giá hóa đơn, không gồm topping.";
        bestNote.Dock = DockStyle.Fill; bestNote.Margin = new Padding(0, 8, 0, 0);
        bestNote.Font = AppTheme.Typography.Regular(9F); bestNote.ForeColor = AppTheme.Colors.TextMuted;
        calculationNote.Text = "Số liệu của đơn đã thanh toán, phân theo ngày tạo đơn (chưa có ngày thanh toán riêng).";
        calculationNote.Dock = DockStyle.Fill; calculationNote.Margin = new Padding(0, 12, 0, 0);
        calculationNote.Font = AppTheme.Typography.Regular(9F); calculationNote.ForeColor = AppTheme.Colors.TextMuted;
        calculationNote.Padding = new Padding(12, 6, 12, 6); calculationNote.BackColor = AppTheme.Colors.SurfacePaper;
        calculationNote.TextAlign = ContentAlignment.MiddleLeft;

        headerStyle.BackColor = Color.FromArgb(246, 248, 247); headerStyle.ForeColor = AppTheme.Colors.TextSecondary;
        headerStyle.Font = AppTheme.Typography.SemiBoldFace(9F); headerStyle.WrapMode = DataGridViewTriState.True;
        headerStyle.Padding = new Padding(8, 0, 8, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(246, 248, 247);
        headerStyle.SelectionForeColor = AppTheme.Colors.TextSecondary;
        bodyStyle.BackColor = Color.White; bodyStyle.ForeColor = AppTheme.Colors.TextPrimary;
        bodyStyle.Font = AppTheme.Typography.Regular(10F); bodyStyle.SelectionBackColor = AppTheme.Colors.TealLightBg;
        bodyStyle.SelectionForeColor = AppTheme.Colors.TextPrimary; bodyStyle.WrapMode = DataGridViewTriState.True;
        bodyStyle.Padding = new Padding(8, 10, 8, 10);
        centeredStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        quantityStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        quantityStyle.Format = "N0"; quantityStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        moneyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        moneyStyle.ForeColor = AppTheme.Colors.TealPrimary;
        moneyStyle.Format = "#,##0'đ'"; moneyStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        productsGrid.Name = "productsGrid"; productsGrid.Dock = DockStyle.Fill; productsGrid.Margin = Padding.Empty;
        productsGrid.ReadOnly = true; productsGrid.AllowUserToAddRows = false; productsGrid.AllowUserToDeleteRows = false;
        productsGrid.AllowUserToResizeRows = false; productsGrid.AllowUserToOrderColumns = false; productsGrid.AutoGenerateColumns = false;
        productsGrid.RowHeadersVisible = false; productsGrid.MultiSelect = false;
        productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; productsGrid.BorderStyle = BorderStyle.None;
        productsGrid.BackgroundColor = Color.White; productsGrid.GridColor = Color.FromArgb(237, 240, 238);
        productsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        productsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; productsGrid.EnableHeadersVisualStyles = false;
        productsGrid.ColumnHeadersDefaultCellStyle = headerStyle; productsGrid.DefaultCellStyle = bodyStyle;
        productsGrid.ColumnHeadersHeight = 44; productsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        productsGrid.ScrollBars = ScrollBars.Both;
        productsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; productsGrid.RowTemplate.MinimumHeight = 46;
        rankColumn.Name = "rankColumn"; rankColumn.HeaderText = "Hạng"; rankColumn.MinimumWidth = 44; rankColumn.FillWeight = 10F;
        rankColumn.DefaultCellStyle = centeredStyle; rankColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        nameColumn.Name = "nameColumn"; nameColumn.HeaderText = "Sản phẩm"; nameColumn.MinimumWidth = 120; nameColumn.FillWeight = 42F;
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        quantityColumn.Name = "quantityColumn"; quantityColumn.HeaderText = "Đã bán"; quantityColumn.MinimumWidth = 60; quantityColumn.FillWeight = 16F;
        quantityColumn.DefaultCellStyle = quantityStyle; quantityColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        amountColumn.Name = "amountColumn"; amountColumn.HeaderText = "Doanh thu"; amountColumn.MinimumWidth = 100; amountColumn.FillWeight = 32F;
        amountColumn.DefaultCellStyle = moneyStyle; amountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        productsGrid.Columns.AddRange(rankColumn, nameColumn, quantityColumn, amountColumn);

        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        Font = AppTheme.Typography.Regular(10F); ForeColor = AppTheme.Colors.TextPrimary; BackColor = AppTheme.Colors.CreamBg;
        Name = "DashboardPage";
        Controls.Add(scrollContent);
        ((ISupportInitialize)productsGrid).EndInit();
        ((ISupportInitialize)revenueChart).EndInit();
        bestLayout.ResumeLayout(false); chartLayout.ResumeLayout(false); chartHost.ResumeLayout(false);
        averageLayout.ResumeLayout(false); ordersLayout.ResumeLayout(false); revenueLayout.ResumeLayout(false);
        bestSellersCard.ResumeLayout(false); chartCard.ResumeLayout(false); averageCard.ResumeLayout(false);
        ordersCard.ResumeLayout(false); revenueCard.ResumeLayout(false); detailsLayout.ResumeLayout(false);
        metricsLayout.ResumeLayout(false); headingLayout.ResumeLayout(false); contentLayout.ResumeLayout(false);
        scrollContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    private void InitializeStockAlerts()
    {
        stockAlertsLayout = new TableLayoutPanel
        {
            Name = "stockAlertsLayout",
            Dock = DockStyle.Top,
            Height = 440,
            MinimumSize = new Size(680, 440),
            Visible = false,
            ColumnCount = 1,
            RowCount = 3
        };
        stockAlertsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        stockAlertsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        stockAlertsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
        stockAlertsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 2, RowCount = 2
        };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        heading.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        heading.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        heading.Controls.Add(new Label
        {
            Text = "Cảnh báo tồn kho", Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.SemiBold(22F), TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        heading.Controls.Add(new Label
        {
            Text = "Các mặt hàng có tồn kho dưới ngưỡng tối thiểu",
            Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = AppTheme.Colors.TextMuted
        }, 0, 1);
        heading.Controls.Add(new Button
        {
            Text = "Xuất danh sách", Enabled = false, Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 2), FlatStyle = FlatStyle.Flat, BackColor = Color.White,
            AccessibleDescription = "Chưa có dữ liệu tồn kho để xuất"
        }, 1, 0);

        var alert = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 16), Padding = new Padding(18, 12, 18, 12),
            BackColor = Color.FromArgb(253, 247, 232), ColumnCount = 2, RowCount = 2
        };
        alert.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        alert.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        alert.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        alert.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        alert.Controls.Add(new Label
        {
            Text = "Chưa có dữ liệu tồn kho", Dock = DockStyle.Fill, Margin = Padding.Empty,
            Font = AppTheme.Typography.SemiBold(11F), TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        stockAlertHint = new Label
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = AppTheme.Colors.TextMuted,
            TextAlign = ContentAlignment.MiddleLeft
        };
        alert.Controls.Add(stockAlertHint, 0, 1);
        var createReceipt = new Button
        {
            Text = "Tạo phiếu nhập", Enabled = false, Dock = DockStyle.Fill, Margin = new Padding(6, 8, 0, 8),
            FlatStyle = FlatStyle.Flat, BackColor = AppTheme.Colors.TealLightBg,
            AccessibleDescription = "Chưa có chức năng lưu phiếu nhập kho"
        };
        alert.Controls.Add(createReceipt, 1, 0);
        alert.SetRowSpan(createReceipt, 2);

        var grid = new DataGridView
        {
            Name = "stockAlertsGrid", Dock = DockStyle.Fill, Margin = Padding.Empty,
            AccessibleName = "Danh sách cảnh báo tồn kho", ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            AutoGenerateColumns = false, RowHeadersVisible = false, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false, ColumnHeadersHeight = 46,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 241, 242);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Colors.TextSecondary;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 4, 0);
        grid.DefaultCellStyle.Padding = new Padding(10, 0, 4, 0);
        grid.RowTemplate.Height = 54;
        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "item", HeaderText = "Mặt hàng", FillWeight = 28F, MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { Name = "currentStock", HeaderText = "Tồn hiện tại", FillWeight = 17F, MinimumWidth = 100 },
            new DataGridViewTextBoxColumn { Name = "minimumStock", HeaderText = "Ngưỡng tối thiểu", FillWeight = 19F, MinimumWidth = 115 },
            new DataGridViewTextBoxColumn { Name = "reorderQuantity", HeaderText = "Cần nhập thêm", FillWeight = 18F, MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { Name = "status", HeaderText = "Trạng thái", FillWeight = 18F, MinimumWidth = 100 });

        stockAlertsLayout.Controls.Add(heading, 0, 0);
        stockAlertsLayout.Controls.Add(alert, 0, 1);
        stockAlertsLayout.Controls.Add(grid, 0, 2);
    }
    #endregion
}
