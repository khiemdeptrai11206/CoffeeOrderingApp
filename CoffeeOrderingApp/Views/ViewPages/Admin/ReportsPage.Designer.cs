#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class ReportsPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private Panel revenueCard = null!, ordersCard = null!, profitCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, metricsLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label revenueTitle = null!, revenueValue = null!;
    private Label ordersTitle = null!, ordersValue = null!;
    private Label profitTitle = null!, profitValue = null!;
    private DataGridView reportGrid = null!;
    private DataGridViewTextBoxColumn nameColumn = null!, categoryColumn = null!, soldColumn = null!;
    private DataGridViewTextBoxColumn revenueColumn = null!, profitColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        rootPanel = new Panel();
        tableCard = new Panel();
        mainLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        metricsLayout = new TableLayoutPanel();
        revenueCard = new Panel(); ordersCard = new Panel(); profitCard = new Panel();
        titleLabel = new Label(); subtitleLabel = new Label();
        revenueTitle = new Label(); revenueValue = new Label();
        ordersTitle = new Label(); ordersValue = new Label();
        profitTitle = new Label(); profitValue = new Label();
        reportGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        soldColumn = new DataGridViewTextBoxColumn();
        revenueColumn = new DataGridViewTextBoxColumn();
        profitColumn = new DataGridViewTextBoxColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        metricsLayout.SuspendLayout();
        tableCard.SuspendLayout();
        ((ISupportInitialize)reportGrid).BeginInit();

        rootPanel.Dock = DockStyle.Fill;
        rootPanel.BackColor = AppTheme.Colors.CreamBg;
        rootPanel.Padding = new Padding(28, 20, 28, 24);
        rootPanel.Controls.Add(mainLayout);

        mainLayout.Dock = DockStyle.Fill;
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 3;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, AdminLayoutStyle.HeaderRowHeight));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(metricsLayout, 0, 1);
        mainLayout.Controls.Add(tableCard, 0, 2);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 1;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, AdminLayoutStyle.HeaderTitleRowHeight));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);

        titleLabel.Text = "Báo cáo & thống kê";
        titleLabel.UseMnemonic = false;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang tải báo cáo…";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        metricsLayout.Dock = DockStyle.Fill;
        metricsLayout.Margin = new Padding(0, 0, 0, AdminLayoutStyle.CardGap);

        BuildSimpleCard(revenueCard, revenueTitle, revenueValue, "Tổng doanh thu", AppTheme.Colors.TealPrimary, Padding.Empty);
        BuildSimpleCard(ordersCard, ordersTitle, ordersValue, "Số hóa đơn", AppTheme.Colors.TextPrimary, Padding.Empty);
        BuildSimpleCard(profitCard, profitTitle, profitValue, "Lợi nhuận ước tính", AppTheme.Colors.Success, Padding.Empty);
        AdminLayoutStyle.ConfigureCardRow(metricsLayout, revenueCard, ordersCard, profitCard);

        tableCard.Dock = DockStyle.Fill;
        tableCard.Margin = Padding.Empty;
        tableCard.Padding = AdminLayoutStyle.CardPadding;
        tableCard.BackColor = Color.White;
        tableCard.Controls.Add(reportGrid);

        var headerStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(246, 248, 247),
            ForeColor = AppTheme.Colors.TextSecondary,
            Font = AppTheme.Typography.SemiBoldFace(9.5F),
            Padding = new Padding(10, 0, 10, 0),
            SelectionBackColor = Color.FromArgb(246, 248, 247),
            SelectionForeColor = AppTheme.Colors.TextSecondary
        };
        var bodyStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = AppTheme.Colors.TextPrimary,
            Font = AppTheme.Typography.Regular(10F),
            Padding = new Padding(10, 0, 10, 0),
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
        var profitStyle = new DataGridViewCellStyle(moneyStyle)
        {
            ForeColor = AppTheme.Colors.Success,
            SelectionForeColor = AppTheme.Colors.Success
        };

        reportGrid.Dock = DockStyle.Fill;
        reportGrid.BackgroundColor = Color.White;
        reportGrid.BorderStyle = BorderStyle.None;
        reportGrid.ReadOnly = true;
        reportGrid.AllowUserToAddRows = false;
        reportGrid.AllowUserToDeleteRows = false;
        reportGrid.AllowUserToResizeRows = false;
        reportGrid.AutoGenerateColumns = false;
        reportGrid.RowHeadersVisible = false;
        reportGrid.MultiSelect = false;
        reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        reportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        reportGrid.EnableHeadersVisualStyles = false;
        reportGrid.ColumnHeadersHeight = 44;
        reportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        reportGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        reportGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        reportGrid.GridColor = Color.FromArgb(237, 240, 238);
        reportGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        reportGrid.DefaultCellStyle = bodyStyle;
        reportGrid.RowTemplate.Height = 50;

        nameColumn.HeaderText = "Mặt hàng";
        nameColumn.FillWeight = 34F;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        categoryColumn.HeaderText = "Danh mục";
        categoryColumn.FillWeight = 18F;

        soldColumn.HeaderText = "Đã bán";
        soldColumn.FillWeight = 14F;
        soldColumn.DefaultCellStyle = centerStyle;

        revenueColumn.HeaderText = "Doanh thu";
        revenueColumn.FillWeight = 17F;
        revenueColumn.DefaultCellStyle = moneyStyle;

        profitColumn.HeaderText = "Lợi nhuận";
        profitColumn.FillWeight = 17F;
        profitColumn.DefaultCellStyle = profitStyle;

        reportGrid.Columns.AddRange(nameColumn, categoryColumn, soldColumn, revenueColumn, profitColumn);
        AdminLayoutStyle.AlignGridHeaders(reportGrid);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "ReportsPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)reportGrid).EndInit();
        tableCard.ResumeLayout(false);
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
