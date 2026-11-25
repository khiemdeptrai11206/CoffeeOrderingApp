#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage
{
    private const int SevenDayCount = 7;

    private IContainer? components;
    private Panel rootPanel = null!;
    private Panel revenueCard = null!, ordersCard = null!, alertsCard = null!;
    private Panel dailyCard = null!, topProductsCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, metricsLayout = null!, bodyLayout = null!;
    private TableLayoutPanel dailyLayout = null!, dailyHeaderLayout = null!, dailyRowsLayout = null!, topLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label revenueTitle = null!, revenueValue = null!;
    private Label ordersTitle = null!, ordersValue = null!;
    private Label alertsTitle = null!, alertsValue = null!;
    private Label dailyTitle = null!, dailySummaryLabel = null!, topTitle = null!;
    private Button refreshButton = null!;
    private Label[] _dayDateLabels = null!;
    private ProgressBar[] _dayProgressBars = null!;
    private Label[] _dayValueLabels = null!;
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
        dailyCard = new Panel(); topProductsCard = new Panel();
        dailyLayout = new TableLayoutPanel();
        dailyHeaderLayout = new TableLayoutPanel();
        dailyRowsLayout = new TableLayoutPanel();
        topLayout = new TableLayoutPanel();
        titleLabel = new Label(); subtitleLabel = new Label();
        revenueTitle = new Label(); revenueValue = new Label();
        ordersTitle = new Label(); ordersValue = new Label();
        alertsTitle = new Label(); alertsValue = new Label();
        dailyTitle = new Label(); dailySummaryLabel = new Label(); topTitle = new Label();
        refreshButton = new Button();
        _dayDateLabels = new Label[SevenDayCount];
        _dayProgressBars = new ProgressBar[SevenDayCount];
        _dayValueLabels = new Label[SevenDayCount];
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
        dailyCard.SuspendLayout();
        dailyLayout.SuspendLayout();
        dailyHeaderLayout.SuspendLayout();
        dailyRowsLayout.SuspendLayout();
        topProductsCard.SuspendLayout();
        topLayout.SuspendLayout();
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

        titleLabel.Text = "Tổng quan kinh doanh";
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
        BuildSimpleCard(alertsCard, alertsTitle, alertsValue, "Lợi nhuận hôm nay", AppTheme.Colors.Success, new Padding(8, 0, 0, 0));

        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Margin = Padding.Empty;
        bodyLayout.ColumnCount = 2;
        bodyLayout.RowCount = 1;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(dailyCard, 0, 0);
        bodyLayout.Controls.Add(topProductsCard, 1, 0);

        // Khung bên trái: Báo cáo Doanh thu 7 ngày gần nhất bằng Label + ProgressBar chuẩn WinForms
        dailyCard.Dock = DockStyle.Fill;
        dailyCard.Margin = new Padding(0, 0, 8, 0);
        dailyCard.Padding = new Padding(20, 16, 20, 16);
        dailyCard.BackColor = Color.White;
        dailyCard.Controls.Add(dailyLayout);

        dailyLayout.Dock = DockStyle.Fill;
        dailyLayout.ColumnCount = 1;
        dailyLayout.RowCount = 2;
        dailyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dailyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        dailyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        dailyHeaderLayout.Dock = DockStyle.Fill;
        dailyHeaderLayout.Margin = Padding.Empty;
        dailyHeaderLayout.ColumnCount = 2;
        dailyHeaderLayout.RowCount = 1;
        dailyHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        dailyHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        dailyHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        dailyTitle.Text = "Doanh thu 7 ngày gần nhất";
        dailyTitle.Dock = DockStyle.Fill;
        dailyTitle.Font = AppTheme.Typography.SemiBoldFace(12F);
        dailyTitle.TextAlign = ContentAlignment.MiddleLeft;

        dailySummaryLabel.Text = "Tổng 7 ngày: —";
        dailySummaryLabel.Dock = DockStyle.Fill;
        dailySummaryLabel.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        dailySummaryLabel.ForeColor = AppTheme.Colors.TealPrimary;
        dailySummaryLabel.TextAlign = ContentAlignment.MiddleRight;

        dailyHeaderLayout.Controls.Add(dailyTitle, 0, 0);
        dailyHeaderLayout.Controls.Add(dailySummaryLabel, 1, 0);

        dailyRowsLayout.Dock = DockStyle.Fill;
        dailyRowsLayout.Margin = new Padding(0, 6, 0, 0);
        dailyRowsLayout.ColumnCount = 3;
        dailyRowsLayout.RowCount = SevenDayCount;
        dailyRowsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        dailyRowsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dailyRowsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));

        float rowPercent = 100F / SevenDayCount;
        for (int i = 0; i < SevenDayCount; i++)
        {
            dailyRowsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, rowPercent));

            var dateLbl = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty,
                Font = AppTheme.Typography.Regular(9.5F),
                ForeColor = AppTheme.Colors.TextPrimary
            };

            var bar = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Height = 18,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(8, 0, 12, 0),
                Style = ProgressBarStyle.Continuous
            };

            var valLbl = new Label
            {
                Text = "0đ (0 đơn)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = Padding.Empty,
                Font = AppTheme.Typography.Regular(9.5F),
                ForeColor = AppTheme.Colors.TextMuted
            };

            _dayDateLabels[i] = dateLbl;
            _dayProgressBars[i] = bar;
            _dayValueLabels[i] = valLbl;

            dailyRowsLayout.Controls.Add(dateLbl, 0, i);
            dailyRowsLayout.Controls.Add(bar, 1, i);
            dailyRowsLayout.Controls.Add(valLbl, 2, i);
        }

        dailyLayout.Controls.Add(dailyHeaderLayout, 0, 0);
        dailyLayout.Controls.Add(dailyRowsLayout, 0, 1);

        // Khung bên phải: Top món bán chạy hôm nay
        topProductsCard.Dock = DockStyle.Fill;
        topProductsCard.Margin = new Padding(8, 0, 0, 0);
        topProductsCard.Padding = new Padding(20, 16, 20, 16);
        topProductsCard.BackColor = Color.White;
        topProductsCard.Controls.Add(topLayout);

        topLayout.Dock = DockStyle.Fill;
        topLayout.ColumnCount = 1;
        topLayout.RowCount = 2;
        topLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        topLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        topTitle.Text = "Món bán chạy hôm nay";
        topTitle.Dock = DockStyle.Fill;
        topTitle.TextAlign = ContentAlignment.MiddleLeft;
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

        ((ISupportInitialize)topProductsGrid).EndInit();
        topLayout.ResumeLayout(false);
        dailyRowsLayout.ResumeLayout(false);
        dailyHeaderLayout.ResumeLayout(false);
        dailyLayout.ResumeLayout(false);
        topProductsCard.ResumeLayout(false);
        dailyCard.ResumeLayout(false);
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
