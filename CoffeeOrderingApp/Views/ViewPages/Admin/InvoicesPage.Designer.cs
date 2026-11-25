#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class InvoicesPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, cardLayout = null!, filtersLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Button refreshButton = null!;
    private TextBox searchTextBox = null!;
    private ComboBox statusComboBox = null!;
    private DataGridView invoicesGrid = null!;
    private DataGridViewTextBoxColumn codeColumn = null!, timeColumn = null!, tableColumn = null!;
    private DataGridViewTextBoxColumn totalPriceColumn = null!, statusColumn = null!;
    private DataGridViewButtonColumn detailColumn = null!;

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
        cardLayout = new TableLayoutPanel();
        filtersLayout = new TableLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        refreshButton = new Button();
        searchTextBox = new TextBox();
        statusComboBox = new ComboBox();
        invoicesGrid = new DataGridView();
        codeColumn = new DataGridViewTextBoxColumn();
        timeColumn = new DataGridViewTextBoxColumn();
        tableColumn = new DataGridViewTextBoxColumn();
        totalPriceColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        detailColumn = new DataGridViewButtonColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        tableCard.SuspendLayout();
        cardLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((ISupportInitialize)invoicesGrid).BeginInit();

        rootPanel.Dock = DockStyle.Fill;
        rootPanel.BackColor = AppTheme.Colors.CreamBg;
        rootPanel.Padding = new Padding(28, 20, 28, 24);
        rootPanel.Controls.Add(mainLayout);

        mainLayout.Dock = DockStyle.Fill;
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(tableCard, 0, 1);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 2;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.SetColumnSpan(subtitleLabel, 2);

        titleLabel.Text = "Hóa đơn bán hàng";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang tải danh sách hóa đơn…";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        refreshButton.Text = "Làm mới";
        refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 6, 0, 6);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.BackColor = AppTheme.Colors.TealPrimary;
        refreshButton.ForeColor = Color.White;
        refreshButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        refreshButton.Cursor = Cursors.Hand;

        tableCard.Dock = DockStyle.Fill;
        tableCard.Margin = Padding.Empty;
        tableCard.Padding = new Padding(20, 16, 20, 16);
        tableCard.BackColor = Color.White;
        tableCard.Controls.Add(cardLayout);

        cardLayout.Dock = DockStyle.Fill;
        cardLayout.ColumnCount = 1;
        cardLayout.RowCount = 2;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(filtersLayout, 0, 0);
        cardLayout.Controls.Add(invoicesGrid, 0, 1);

        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = Padding.Empty;
        filtersLayout.ColumnCount = 2;
        filtersLayout.RowCount = 1;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.Controls.Add(searchTextBox, 0, 0);
        filtersLayout.Controls.Add(statusComboBox, 1, 0);

        searchTextBox.PlaceholderText = "Tìm theo mã #HD hoặc bàn...";
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Margin = new Padding(0, 4, 12, 0);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.Font = AppTheme.Typography.Regular(10F);

        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Dock = DockStyle.Top;
        statusComboBox.Margin = new Padding(0, 4, 0, 0);
        statusComboBox.Font = AppTheme.Typography.Regular(10F);
        statusComboBox.Items.AddRange(new object[]
        {
            "Tất cả trạng thái",
            "Chưa thanh toán",
            "Đã thanh toán",
            "Đã hủy"
        });
        statusComboBox.SelectedIndex = 0;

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
        var codeStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };
        var moneyStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Format = "#,##0'đ'",
            FormatProvider = CultureInfo.GetCultureInfo("vi-VN"),
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };
        var centerStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        var buttonStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Font = AppTheme.Typography.SemiBoldFace(9.5F),
            Padding = new Padding(8, 10, 8, 10)
        };

        invoicesGrid.Dock = DockStyle.Fill;
        invoicesGrid.BackgroundColor = Color.White;
        invoicesGrid.BorderStyle = BorderStyle.None;
        invoicesGrid.ReadOnly = true;
        invoicesGrid.AllowUserToAddRows = false;
        invoicesGrid.AllowUserToDeleteRows = false;
        invoicesGrid.AllowUserToResizeRows = false;
        invoicesGrid.AutoGenerateColumns = false;
        invoicesGrid.RowHeadersVisible = false;
        invoicesGrid.MultiSelect = false;
        invoicesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        invoicesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        invoicesGrid.EnableHeadersVisualStyles = false;
        invoicesGrid.ColumnHeadersHeight = 44;
        invoicesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        invoicesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        invoicesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        invoicesGrid.GridColor = Color.FromArgb(237, 240, 238);
        invoicesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        invoicesGrid.DefaultCellStyle = bodyStyle;
        invoicesGrid.RowTemplate.Height = 52;

        codeColumn.HeaderText = "Mã HĐ";
        codeColumn.FillWeight = 15F;
        codeColumn.MinimumWidth = 90;
        codeColumn.DefaultCellStyle = codeStyle;

        timeColumn.HeaderText = "Thời gian";
        timeColumn.FillWeight = 22F;
        timeColumn.MinimumWidth = 130;

        tableColumn.HeaderText = "Bàn / Loại đơn";
        tableColumn.FillWeight = 22F;
        tableColumn.MinimumWidth = 120;

        totalPriceColumn.HeaderText = "Tổng tiền";
        totalPriceColumn.FillWeight = 17F;
        totalPriceColumn.MinimumWidth = 105;
        totalPriceColumn.DefaultCellStyle = moneyStyle;

        statusColumn.HeaderText = "Trạng thái";
        statusColumn.FillWeight = 14F;
        statusColumn.MinimumWidth = 105;
        statusColumn.DefaultCellStyle = centerStyle;

        detailColumn.HeaderText = "Chi tiết";
        detailColumn.Text = "Xem";
        detailColumn.UseColumnTextForButtonValue = true;
        detailColumn.FillWeight = 10F;
        detailColumn.MinimumWidth = 80;
        detailColumn.FlatStyle = FlatStyle.Flat;
        detailColumn.DefaultCellStyle = buttonStyle;

        invoicesGrid.Columns.AddRange(
            codeColumn, timeColumn, tableColumn, totalPriceColumn, statusColumn, detailColumn);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "InvoicesPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)invoicesGrid).EndInit();
        filtersLayout.ResumeLayout(false);
        filtersLayout.PerformLayout();
        cardLayout.ResumeLayout(false);
        tableCard.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        rootPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
