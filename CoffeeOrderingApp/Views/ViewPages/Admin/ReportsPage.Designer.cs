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
    private FlowLayoutPanel filterControls = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label revenueTitle = null!, revenueValue = null!;
    private Label ordersTitle = null!, ordersValue = null!;
    private Label profitTitle = null!, profitValue = null!;
    private ComboBox periodComboBox = null!;
    private DateTimePicker reportDatePicker = null!;
    private Button exportButton = null!, refreshButton = null!;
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
        filterControls = new FlowLayoutPanel();
        revenueCard = new Panel(); ordersCard = new Panel(); profitCard = new Panel();
        titleLabel = new Label(); subtitleLabel = new Label();
        revenueTitle = new Label(); revenueValue = new Label();
        ordersTitle = new Label(); ordersValue = new Label();
        profitTitle = new Label(); profitValue = new Label();
        periodComboBox = new ComboBox();
        reportDatePicker = new DateTimePicker();
        exportButton = new Button();
        refreshButton = new Button();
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
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(metricsLayout, 0, 1);
        mainLayout.Controls.Add(tableCard, 0, 2);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 2;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(filterControls, 1, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.SetColumnSpan(subtitleLabel, 2);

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

        filterControls.Dock = DockStyle.Fill;
        filterControls.FlowDirection = FlowDirection.RightToLeft;
        filterControls.WrapContents = false;
        filterControls.Margin = Padding.Empty;

        refreshButton.Text = "Làm mới";
        refreshButton.Size = new Size(104, 34);
        refreshButton.Margin = new Padding(8, 6, 0, 0);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.BackColor = AppTheme.Colors.TealPrimary;
        refreshButton.ForeColor = Color.White;
        refreshButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        refreshButton.Cursor = Cursors.Hand;

        exportButton.Text = "Xuất CSV";
        exportButton.Size = new Size(104, 34);
        exportButton.Margin = new Padding(8, 6, 0, 0);
        exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        exportButton.BackColor = Color.White;
        exportButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        exportButton.Cursor = Cursors.Hand;

        reportDatePicker.Format = DateTimePickerFormat.Custom;
        reportDatePicker.CustomFormat = "dd/MM/yyyy";
        reportDatePicker.Width = 124;
        reportDatePicker.Margin = new Padding(8, 9, 0, 0);
        reportDatePicker.MaxDate = DateTime.Today;

        periodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        periodComboBox.Width = 128;
        periodComboBox.Margin = new Padding(0, 9, 0, 0);
        periodComboBox.Items.AddRange(new object[] { "Theo ngày", "Theo tháng", "Theo năm" });
        periodComboBox.SelectedIndex = 1; // Mặc định Theo tháng để thấy đầy đủ số liệu

        filterControls.Controls.Add(refreshButton);
        filterControls.Controls.Add(exportButton);
        filterControls.Controls.Add(reportDatePicker);
        filterControls.Controls.Add(periodComboBox);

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
        metricsLayout.Controls.Add(profitCard, 2, 0);

        BuildSimpleCard(revenueCard, revenueTitle, revenueValue, "Tổng doanh thu", AppTheme.Colors.TealPrimary, new Padding(0, 0, 8, 0));
        BuildSimpleCard(ordersCard, ordersTitle, ordersValue, "Số hóa đơn", AppTheme.Colors.TextPrimary, new Padding(8, 0, 8, 0));
        BuildSimpleCard(profitCard, profitTitle, profitValue, "Lợi nhuận ước tính", AppTheme.Colors.Success, new Padding(8, 0, 0, 0));

        tableCard.Dock = DockStyle.Fill;
        tableCard.Margin = Padding.Empty;
        tableCard.Padding = new Padding(20, 16, 20, 16);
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
