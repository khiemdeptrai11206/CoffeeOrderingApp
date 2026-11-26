#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.Admin;

namespace CoffeeOrderingApp.Views.POS;

public partial class MyOrderPage
{
    private IContainer? components;
    private Panel contentPanel = null!, activeOrderPanel = null!, separator = null!, historyCard = null!;
    private TableLayoutPanel pageLayout = null!, activeOrderLayout = null!, orderHeader = null!;
    private TableLayoutPanel orderSummary = null!, orderFooter = null!, actionsLayout = null!;
    private TableLayoutPanel historyCardLayout = null!, filtersLayout = null!, activePickerLayout = null!;
    private Label titleLabel = null!, descriptionLabel = null!, statusLabel = null!;
    private Label activeOrderTitle = null!, activeOrderInfo = null!, activeOrderTotal = null!;
    private Button moveTableButton = null!, checkoutButton = null!;
    private ComboBox periodComboBox = null!, activeOrderPicker = null!;
    private TextBox searchTextBox = null!;
    private DataGridView historyGrid = null!;
    private DataGridView activeItemsGrid = null!;
    private DataGridViewTextBoxColumn itemNameColumn = null!, itemTotalColumn = null!;
    private DataGridViewTextBoxColumn invoiceColumn = null!, dateColumn = null!, tableColumn = null!, totalColumn = null!, paymentColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    private void InitializeComponent()
    {
        components = new Container();
        contentPanel = new Panel();
        pageLayout = new TableLayoutPanel();
        titleLabel = new Label();
        descriptionLabel = new Label();
        activeOrderPanel = new Panel();
        activeOrderLayout = new TableLayoutPanel();
        orderHeader = new TableLayoutPanel();
        orderSummary = new TableLayoutPanel();
        activePickerLayout = new TableLayoutPanel();
        activeOrderPicker = new ComboBox();
        statusLabel = new Label();
        activeOrderTitle = new Label();
        activeOrderInfo = new Label();
        activeOrderTotal = new Label();
        separator = new Panel();
        orderFooter = new TableLayoutPanel();
        activeItemsGrid = new DataGridView();
        itemNameColumn = new DataGridViewTextBoxColumn();
        itemTotalColumn = new DataGridViewTextBoxColumn();
        actionsLayout = new TableLayoutPanel();
        moveTableButton = new Button();
        checkoutButton = new Button();
        historyCard = new Panel();
        historyCardLayout = new TableLayoutPanel();
        filtersLayout = new TableLayoutPanel();
        periodComboBox = new ComboBox();
        searchTextBox = new TextBox();
        historyGrid = new DataGridView();
        invoiceColumn = new DataGridViewTextBoxColumn();
        dateColumn = new DataGridViewTextBoxColumn();
        tableColumn = new DataGridViewTextBoxColumn();
        totalColumn = new DataGridViewTextBoxColumn();
        paymentColumn = new DataGridViewTextBoxColumn();
        SuspendLayout();
        contentPanel.SuspendLayout();
        pageLayout.SuspendLayout();
        activeOrderPanel.SuspendLayout();
        activeOrderLayout.SuspendLayout();
        orderHeader.SuspendLayout();
        orderSummary.SuspendLayout();
        orderFooter.SuspendLayout();
        activePickerLayout.SuspendLayout();
        actionsLayout.SuspendLayout();
        historyCard.SuspendLayout();
        historyCardLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((ISupportInitialize)historyGrid).BeginInit();
        ((ISupportInitialize)activeItemsGrid).BeginInit();

        // Thanh điều hướng do MainLayoutForm quản lý, không thêm bản sao vào trang.
        contentPanel.Name = "contentPanel";
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.AutoScroll = true;
        contentPanel.AutoScrollMinSize = new Size(988, 782);
        contentPanel.Padding = new Padding(44, AppTheme.Spacing.XLarge, 44, AppTheme.Spacing.XLarge);
        contentPanel.BackColor = AppTheme.Colors.CreamBg;
        contentPanel.Controls.Add(pageLayout);

        pageLayout.Name = "pageLayout";
        pageLayout.Dock = DockStyle.Top;
        pageLayout.MinimumSize = new Size(900, 888);
        pageLayout.Size = new Size(1362, 888);
        pageLayout.Margin = Padding.Empty;
        pageLayout.ColumnCount = 1;
        pageLayout.RowCount = 4;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 242F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 560F));
        pageLayout.Controls.Add(titleLabel, 0, 0);
        pageLayout.Controls.Add(descriptionLabel, 0, 1);
        pageLayout.Controls.Add(activeOrderPanel, 0, 2);
        pageLayout.Controls.Add(historyCard, 0, 3);

        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Đơn của tôi";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.Display(26F);
        titleLabel.ForeColor = AppTheme.Colors.TextPrimary;
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Text = "Đơn hàng của bạn";
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Margin = Padding.Empty;
        descriptionLabel.ForeColor = AppTheme.Colors.TextMuted;

        activeOrderPanel.Name = "activeOrderPanel";
        activeOrderPanel.Dock = DockStyle.Fill;
        activeOrderPanel.Margin = new Padding(0, 0, 0, AppTheme.Spacing.XLarge);
        activeOrderPanel.Padding = new Padding(AppTheme.Spacing.Large);
        activeOrderPanel.BackColor = AppTheme.Colors.SurfacePaper;
        activeOrderPanel.BorderStyle = BorderStyle.FixedSingle;
        activeOrderPanel.Controls.Add(activeOrderLayout);
        activeOrderLayout.Dock = DockStyle.Fill;
        activeOrderLayout.Margin = Padding.Empty;
        activeOrderLayout.ColumnCount = 1;
        activeOrderLayout.RowCount = 3;
        activeOrderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        activeOrderLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
        activeOrderLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        activeOrderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        activeOrderLayout.Controls.Add(orderHeader, 0, 0);
        activeOrderLayout.Controls.Add(separator, 0, 1);
        activeOrderLayout.Controls.Add(orderFooter, 0, 2);

        orderHeader.Dock = DockStyle.Fill;
        orderHeader.Margin = Padding.Empty;
        orderHeader.ColumnCount = 2;
        orderHeader.RowCount = 1;
        orderHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        orderHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        orderHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        orderHeader.Controls.Add(orderSummary, 0, 0);
        orderHeader.Controls.Add(activeOrderTotal, 1, 0);
        orderSummary.Dock = DockStyle.Fill;
        orderSummary.Margin = Padding.Empty;
        orderSummary.ColumnCount = 1;
        orderSummary.RowCount = 3;
        orderSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        orderSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        orderSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        orderSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        orderSummary.Controls.Add(activePickerLayout, 0, 0);
        orderSummary.Controls.Add(activeOrderTitle, 0, 1);
        orderSummary.Controls.Add(activeOrderInfo, 0, 2);
        activePickerLayout.Dock = DockStyle.Fill;
        activePickerLayout.Margin = Padding.Empty;
        activePickerLayout.ColumnCount = 2;
        activePickerLayout.RowCount = 1;
        activePickerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        activePickerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        activePickerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        activePickerLayout.Controls.Add(statusLabel, 0, 0);
        activePickerLayout.Controls.Add(activeOrderPicker, 1, 0);
        activeOrderPicker.Name = "activeOrderPicker";
        activeOrderPicker.Dock = DockStyle.Fill;
        activeOrderPicker.Margin = new Padding(0, 0, AppTheme.Spacing.Medium, 0);
        activeOrderPicker.Font = AppTheme.Typography.Regular(9F);
        activeOrderPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        activeOrderPicker.Visible = false;
        activeOrderPicker.SelectedIndexChanged += ActiveOrderPicker_SelectedIndexChanged;
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(125, 24);
        statusLabel.Margin = Padding.Empty;
        statusLabel.BackColor = AppTheme.Colors.TipBackground;
        statusLabel.ForeColor = AppTheme.Colors.TipText;
        statusLabel.Font = AppTheme.Typography.SemiBold(9F);
        statusLabel.TextAlign = ContentAlignment.MiddleCenter;
        activeOrderTitle.Name = "activeOrderTitle";
        activeOrderTitle.Dock = DockStyle.Fill;
        activeOrderTitle.Margin = Padding.Empty;
        activeOrderTitle.Font = AppTheme.Typography.SemiBold(15F);
        activeOrderTitle.TextAlign = ContentAlignment.MiddleLeft;
        activeOrderTitle.AutoEllipsis = true;
        activeOrderInfo.Name = "activeOrderInfo";
        activeOrderInfo.Dock = DockStyle.Fill;
        activeOrderInfo.Margin = Padding.Empty;
        activeOrderInfo.ForeColor = AppTheme.Colors.TextMuted;
        activeOrderTotal.Name = "activeOrderTotal";
        activeOrderTotal.Dock = DockStyle.Fill;
        activeOrderTotal.Margin = Padding.Empty;
        activeOrderTotal.Font = AppTheme.Typography.SemiBold(22F);
        activeOrderTotal.TextAlign = ContentAlignment.MiddleRight;
        separator.Dock = DockStyle.Fill;
        separator.Margin = Padding.Empty;
        separator.BackColor = AppTheme.Colors.Border;

        orderFooter.Dock = DockStyle.Fill;
        orderFooter.Margin = Padding.Empty;
        orderFooter.Padding = new Padding(0, AppTheme.Spacing.Small, 0, 0);
        orderFooter.ColumnCount = 2;
        orderFooter.RowCount = 1;
        orderFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        orderFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        orderFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        orderFooter.Controls.Add(activeItemsGrid, 0, 0);
        orderFooter.Controls.Add(actionsLayout, 1, 0);
        activeItemsGrid.Name = "activeItemsGrid";
        activeItemsGrid.Dock = DockStyle.Fill;
        activeItemsGrid.Margin = new Padding(0, 0, AppTheme.Spacing.XLarge, 0);
        activeItemsGrid.BackgroundColor = AppTheme.Colors.SurfacePaper;
        activeItemsGrid.BorderStyle = BorderStyle.None;
        activeItemsGrid.CellBorderStyle = DataGridViewCellBorderStyle.None;
        activeItemsGrid.ColumnHeadersVisible = false;
        activeItemsGrid.RowHeadersVisible = false;
        activeItemsGrid.ReadOnly = true;
        activeItemsGrid.AllowUserToAddRows = false;
        activeItemsGrid.AllowUserToDeleteRows = false;
        activeItemsGrid.AllowUserToResizeRows = false;
        activeItemsGrid.AllowUserToResizeColumns = false;
        activeItemsGrid.AutoGenerateColumns = false;
        activeItemsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        activeItemsGrid.RowTemplate.Height = 30;
        activeItemsGrid.ScrollBars = ScrollBars.Vertical;
        activeItemsGrid.TabStop = false;
        itemNameColumn.Name = "itemNameColumn";
        itemNameColumn.FillWeight = 75F;
        itemNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        itemTotalColumn.Name = "itemTotalColumn";
        itemTotalColumn.FillWeight = 25F;
        itemTotalColumn.MinimumWidth = 120;
        itemTotalColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        activeItemsGrid.Columns.AddRange(itemNameColumn, itemTotalColumn);
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Margin = Padding.Empty;
        actionsLayout.ColumnCount = 2;
        actionsLayout.RowCount = 1;
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsLayout.Controls.Add(moveTableButton, 0, 0);
        actionsLayout.Controls.Add(checkoutButton, 1, 0);
        moveTableButton.Name = "moveTableButton";
        moveTableButton.Text = "Chuyển bàn";
        moveTableButton.Dock = DockStyle.Fill;
        moveTableButton.Margin = new Padding(0, AppTheme.Spacing.Small, AppTheme.Spacing.Medium, AppTheme.Spacing.Small);
        moveTableButton.FlatStyle = FlatStyle.Flat;
        moveTableButton.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        moveTableButton.BackColor = AppTheme.Colors.SurfacePaper;
        moveTableButton.Font = AppTheme.Typography.SemiBold(10F);
        moveTableButton.Cursor = Cursors.Hand;
        moveTableButton.UseVisualStyleBackColor = false;
        checkoutButton.Name = "checkoutButton";
        checkoutButton.Text = "Thanh toán";
        checkoutButton.Dock = DockStyle.Fill;
        checkoutButton.Margin = new Padding(0, AppTheme.Spacing.Small, 0, AppTheme.Spacing.Small);
        checkoutButton.FlatStyle = FlatStyle.Flat;
        checkoutButton.FlatAppearance.BorderSize = 0;
        checkoutButton.BackColor = AppTheme.Colors.TealPrimary;
        checkoutButton.ForeColor = Color.White;
        checkoutButton.Font = AppTheme.Typography.SemiBold(10F);
        checkoutButton.Cursor = Cursors.Hand;
        checkoutButton.UseVisualStyleBackColor = false;

        // Thẻ trắng chứa Thanh tìm kiếm & lọc (giống Admin InvoicesPage / InventoryPage) + Bảng lịch sử
        historyCard.Name = "historyCard";
        historyCard.Dock = DockStyle.Fill;
        historyCard.Margin = Padding.Empty;
        historyCard.Padding = new Padding(20, 16, 20, 16);
        historyCard.BackColor = Color.White;
        historyCard.Controls.Add(historyCardLayout);

        historyCardLayout.Dock = DockStyle.Fill;
        historyCardLayout.Margin = Padding.Empty;
        historyCardLayout.ColumnCount = 1;
        historyCardLayout.RowCount = 2;
        historyCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        historyCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        historyCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        historyCardLayout.Controls.Add(filtersLayout, 0, 0);
        historyCardLayout.Controls.Add(historyGrid, 0, 1);

        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = Padding.Empty;
        filtersLayout.ColumnCount = 2;
        filtersLayout.RowCount = 1;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.Controls.Add(searchTextBox, 0, 0);
        filtersLayout.Controls.Add(periodComboBox, 1, 0);

        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Tìm theo mã hóa đơn hoặc tên bàn...";
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Margin = new Padding(0, 4, 12, 0);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.BackColor = Color.White;
        searchTextBox.Font = AppTheme.Typography.Regular(10F);

        periodComboBox.Name = "periodComboBox";
        periodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        periodComboBox.Dock = DockStyle.Top;
        periodComboBox.Margin = new Padding(0, 4, 0, 0);
        periodComboBox.BackColor = Color.White;
        periodComboBox.ForeColor = AppTheme.Colors.TextPrimary;
        periodComboBox.Font = AppTheme.Typography.Regular(10F);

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
        var activeBodyStyle = new DataGridViewCellStyle(bodyStyle)
        {
            BackColor = AppTheme.Colors.SurfacePaper,
            SelectionBackColor = AppTheme.Colors.SurfacePaper
        };
        var invoiceStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };
        var totalStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };
        var centerStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };

        activeItemsGrid.DefaultCellStyle = activeBodyStyle;
        itemTotalColumn.DefaultCellStyle = totalStyle;

        historyGrid.Name = "historyGrid";
        historyGrid.Dock = DockStyle.Fill;
        historyGrid.Margin = Padding.Empty;
        historyGrid.BackgroundColor = Color.White;
        historyGrid.BorderStyle = BorderStyle.None;
        historyGrid.GridColor = Color.FromArgb(237, 240, 238);
        historyGrid.EnableHeadersVisualStyles = false;
        historyGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        historyGrid.DefaultCellStyle = bodyStyle;
        historyGrid.ColumnHeadersHeight = 44;
        historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        historyGrid.RowTemplate.Height = 52;
        historyGrid.RowHeadersVisible = false;
        historyGrid.ReadOnly = true;
        historyGrid.AllowUserToAddRows = false;
        historyGrid.AllowUserToDeleteRows = false;
        historyGrid.AllowUserToResizeRows = false;
        historyGrid.AllowUserToOrderColumns = false;
        historyGrid.AutoGenerateColumns = false;
        historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.MultiSelect = false;
        historyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        historyGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        invoiceColumn.Name = "invoiceColumn";
        invoiceColumn.HeaderText = "Mã hóa đơn";
        invoiceColumn.FillWeight = 20F;
        invoiceColumn.MinimumWidth = 120;
        invoiceColumn.DefaultCellStyle = invoiceStyle;
        invoiceColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        dateColumn.Name = "dateColumn";
        dateColumn.HeaderText = "Ngày & giờ";
        dateColumn.FillWeight = 25F;
        dateColumn.MinimumWidth = 160;
        dateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        tableColumn.Name = "tableColumn";
        tableColumn.HeaderText = "Bàn";
        tableColumn.FillWeight = 20F;
        tableColumn.MinimumWidth = 100;
        tableColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        totalColumn.Name = "totalColumn";
        totalColumn.HeaderText = "Tổng tiền";
        totalColumn.FillWeight = 18F;
        totalColumn.MinimumWidth = 115;
        totalColumn.DefaultCellStyle = totalStyle;
        totalColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        paymentColumn.Name = "paymentColumn";
        paymentColumn.HeaderText = "Thanh toán";
        paymentColumn.FillWeight = 17F;
        paymentColumn.MinimumWidth = 120;
        paymentColumn.DefaultCellStyle = centerStyle;
        paymentColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        historyGrid.Columns.AddRange(invoiceColumn, dateColumn, tableColumn, totalColumn, paymentColumn);
        AdminLayoutStyle.AlignGridHeaders(historyGrid);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = AppTheme.Typography.Regular(10.5F);
        ForeColor = AppTheme.Colors.TextPrimary;
        BackColor = AppTheme.Colors.CreamBg;
        Name = "MyOrderPage";
        Size = new Size(1450, 844);
        Controls.Add(contentPanel);
        ((ISupportInitialize)historyGrid).EndInit();
        ((ISupportInitialize)activeItemsGrid).EndInit();
        filtersLayout.ResumeLayout(false);
        filtersLayout.PerformLayout();
        historyCardLayout.ResumeLayout(false);
        historyCard.ResumeLayout(false);
        actionsLayout.ResumeLayout(false);
        activePickerLayout.ResumeLayout(false);
        orderFooter.ResumeLayout(false);
        orderSummary.ResumeLayout(false);
        orderHeader.ResumeLayout(false);
        activeOrderLayout.ResumeLayout(false);
        activeOrderPanel.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion
}
