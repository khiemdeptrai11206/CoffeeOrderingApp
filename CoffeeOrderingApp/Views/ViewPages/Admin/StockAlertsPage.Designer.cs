#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class StockAlertsPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!, emptyStateLabel = null!;
    private Button refreshButton = null!;
    private DataGridView alertsGrid = null!;
    private DataGridViewTextBoxColumn nameColumn = null!, stockColumn = null!, minStockColumn = null!, statusColumn = null!;
    private DataGridViewButtonColumn restockColumn = null!;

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
        titleLabel = new Label();
        subtitleLabel = new Label();
        emptyStateLabel = new Label();
        refreshButton = new Button();
        alertsGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        stockColumn = new DataGridViewTextBoxColumn();
        minStockColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        restockColumn = new DataGridViewButtonColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        tableCard.SuspendLayout();
        ((ISupportInitialize)alertsGrid).BeginInit();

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

        titleLabel.Text = "Cảnh báo tồn kho";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang kiểm tra tồn kho…";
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
        tableCard.Controls.Add(emptyStateLabel);
        tableCard.Controls.Add(alertsGrid);

        emptyStateLabel.Text = "✓ Tất cả hàng hóa hiện đều đủ định mức tồn kho.";
        emptyStateLabel.Dock = DockStyle.Fill;
        emptyStateLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyStateLabel.ForeColor = AppTheme.Colors.Success;
        emptyStateLabel.Font = AppTheme.Typography.SemiBoldFace(12F);
        emptyStateLabel.Visible = false;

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
        var buttonStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Font = AppTheme.Typography.SemiBoldFace(9.5F),
            Padding = new Padding(8, 10, 8, 10)
        };

        alertsGrid.Dock = DockStyle.Fill;
        alertsGrid.BackgroundColor = Color.White;
        alertsGrid.BorderStyle = BorderStyle.None;
        alertsGrid.ReadOnly = true;
        alertsGrid.AllowUserToAddRows = false;
        alertsGrid.AllowUserToDeleteRows = false;
        alertsGrid.AllowUserToResizeRows = false;
        alertsGrid.AutoGenerateColumns = false;
        alertsGrid.RowHeadersVisible = false;
        alertsGrid.MultiSelect = false;
        alertsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        alertsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        alertsGrid.EnableHeadersVisualStyles = false;
        alertsGrid.ColumnHeadersHeight = 44;
        alertsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        alertsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        alertsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        alertsGrid.GridColor = Color.FromArgb(237, 240, 238);
        alertsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        alertsGrid.DefaultCellStyle = bodyStyle;
        alertsGrid.RowTemplate.Height = 52;

        nameColumn.HeaderText = "Mặt hàng";
        nameColumn.FillWeight = 38F;
        nameColumn.MinimumWidth = 160;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        stockColumn.HeaderText = "Tồn hiện tại";
        stockColumn.FillWeight = 16F;
        stockColumn.MinimumWidth = 100;
        stockColumn.DefaultCellStyle = centerStyle;

        minStockColumn.HeaderText = "Tối thiểu";
        minStockColumn.FillWeight = 16F;
        minStockColumn.MinimumWidth = 95;
        minStockColumn.DefaultCellStyle = centerStyle;

        statusColumn.HeaderText = "Trạng thái";
        statusColumn.FillWeight = 15F;
        statusColumn.MinimumWidth = 95;
        statusColumn.DefaultCellStyle = centerStyle;

        restockColumn.HeaderText = "Nhập kho";
        restockColumn.Text = "+ Nhập thêm";
        restockColumn.UseColumnTextForButtonValue = true;
        restockColumn.FillWeight = 15F;
        restockColumn.MinimumWidth = 110;
        restockColumn.FlatStyle = FlatStyle.Flat;
        restockColumn.DefaultCellStyle = buttonStyle;

        alertsGrid.Columns.AddRange(nameColumn, stockColumn, minStockColumn, statusColumn, restockColumn);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "StockAlertsPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)alertsGrid).EndInit();
        tableCard.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        rootPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
