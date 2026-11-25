#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class InventoryPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, cardLayout = null!, filtersLayout = null!;
    private FlowLayoutPanel headerButtons = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Button addButton = null!, refreshButton = null!;
    private TextBox searchTextBox = null!;
    private ComboBox categoryComboBox = null!;
    private DataGridView inventoryGrid = null!;
    private DataGridViewTextBoxColumn nameColumn = null!, categoryColumn = null!;
    private DataGridViewTextBoxColumn purchasePriceColumn = null!, salePriceColumn = null!, stockColumn = null!;
    private DataGridViewButtonColumn editColumn = null!, deleteColumn = null!;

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
        headerButtons = new FlowLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        addButton = new Button();
        refreshButton = new Button();
        searchTextBox = new TextBox();
        categoryComboBox = new ComboBox();
        inventoryGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        purchasePriceColumn = new DataGridViewTextBoxColumn();
        salePriceColumn = new DataGridViewTextBoxColumn();
        stockColumn = new DataGridViewTextBoxColumn();
        editColumn = new DataGridViewButtonColumn();
        deleteColumn = new DataGridViewButtonColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        tableCard.SuspendLayout();
        cardLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((ISupportInitialize)inventoryGrid).BeginInit();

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
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 276F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(headerButtons, 1, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.SetColumnSpan(subtitleLabel, 2);

        titleLabel.Text = "Hàng hóa & tồn kho";
        titleLabel.UseMnemonic = false;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang tải danh sách hàng hóa…";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        headerButtons.Dock = DockStyle.Fill;
        headerButtons.FlowDirection = FlowDirection.RightToLeft;
        headerButtons.WrapContents = false;
        headerButtons.Margin = Padding.Empty;

        refreshButton.Text = "Làm mới";
        refreshButton.Size = new Size(112, 36);
        refreshButton.Margin = new Padding(8, 6, 0, 0);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderColor = AppTheme.Colors.Border;
        refreshButton.BackColor = Color.White;
        refreshButton.ForeColor = AppTheme.Colors.TextPrimary;
        refreshButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.Click += RefreshButton_Click;

        addButton.Text = "+ Thêm mới";
        addButton.Size = new Size(136, 36);
        addButton.Margin = new Padding(0, 6, 0, 0);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.BackColor = AppTheme.Colors.TealPrimary;
        addButton.ForeColor = Color.White;
        addButton.Font = AppTheme.Typography.SemiBoldFace(9.5F);
        addButton.Cursor = Cursors.Hand;
        addButton.Click += AddButton_Click;

        headerButtons.Controls.Add(refreshButton);
        headerButtons.Controls.Add(addButton);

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
        cardLayout.Controls.Add(inventoryGrid, 0, 1);

        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = Padding.Empty;
        filtersLayout.ColumnCount = 2;
        filtersLayout.RowCount = 1;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.Controls.Add(searchTextBox, 0, 0);
        filtersLayout.Controls.Add(categoryComboBox, 1, 0);

        searchTextBox.PlaceholderText = "Tìm theo tên mặt hàng...";
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Margin = new Padding(0, 4, 12, 0);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.Font = AppTheme.Typography.Regular(10F);
        searchTextBox.TextChanged += Filters_Changed;

        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.Dock = DockStyle.Top;
        categoryComboBox.Margin = new Padding(0, 4, 0, 0);
        categoryComboBox.Font = AppTheme.Typography.Regular(10F);
        categoryComboBox.Items.Add("Tất cả danh mục");
        categoryComboBox.SelectedIndexChanged += Filters_Changed;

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
        var moneyStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "#,##0'đ'",
            FormatProvider = CultureInfo.GetCultureInfo("vi-VN")
        };
        var saleStyle = new DataGridViewCellStyle(moneyStyle)
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Font = AppTheme.Typography.SemiBoldFace(10F)
        };
        var centerStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };
        var editBtnStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.TealPrimary,
            SelectionForeColor = AppTheme.Colors.TealPrimary,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(6, 10, 6, 10)
        };
        var deleteBtnStyle = new DataGridViewCellStyle
        {
            ForeColor = AppTheme.Colors.RedAccent,
            SelectionForeColor = AppTheme.Colors.RedAccent,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(6, 10, 6, 10)
        };

        inventoryGrid.Dock = DockStyle.Fill;
        inventoryGrid.BackgroundColor = Color.White;
        inventoryGrid.BorderStyle = BorderStyle.None;
        inventoryGrid.ReadOnly = true;
        inventoryGrid.AllowUserToAddRows = false;
        inventoryGrid.AllowUserToDeleteRows = false;
        inventoryGrid.AllowUserToResizeRows = false;
        inventoryGrid.AutoGenerateColumns = false;
        inventoryGrid.RowHeadersVisible = false;
        inventoryGrid.MultiSelect = false;
        inventoryGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        inventoryGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        inventoryGrid.EnableHeadersVisualStyles = false;
        inventoryGrid.ColumnHeadersHeight = 44;
        inventoryGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        inventoryGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        inventoryGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        inventoryGrid.GridColor = Color.FromArgb(237, 240, 238);
        inventoryGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        inventoryGrid.DefaultCellStyle = bodyStyle;
        inventoryGrid.RowTemplate.Height = 52;
        inventoryGrid.CellFormatting += InventoryGrid_CellFormatting;
        inventoryGrid.CellContentClick += InventoryGrid_CellContentClick;

        nameColumn.HeaderText = "Mặt hàng";
        nameColumn.FillWeight = 32F;
        nameColumn.MinimumWidth = 150;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        categoryColumn.HeaderText = "Danh mục";
        categoryColumn.FillWeight = 16F;
        categoryColumn.MinimumWidth = 100;

        purchasePriceColumn.HeaderText = "Giá nhập";
        purchasePriceColumn.FillWeight = 15F;
        purchasePriceColumn.MinimumWidth = 95;
        purchasePriceColumn.DefaultCellStyle = moneyStyle;

        salePriceColumn.HeaderText = "Giá bán";
        salePriceColumn.FillWeight = 15F;
        salePriceColumn.MinimumWidth = 95;
        salePriceColumn.DefaultCellStyle = saleStyle;

        stockColumn.HeaderText = "Tồn / Tối thiểu";
        stockColumn.FillWeight = 16F;
        stockColumn.MinimumWidth = 110;
        stockColumn.DefaultCellStyle = centerStyle;

        editColumn.HeaderText = "Sửa";
        editColumn.Text = "Sửa";
        editColumn.UseColumnTextForButtonValue = true;
        editColumn.FillWeight = 8F;
        editColumn.MinimumWidth = 60;
        editColumn.FlatStyle = FlatStyle.Flat;
        editColumn.DefaultCellStyle = editBtnStyle;

        deleteColumn.HeaderText = "Xóa";
        deleteColumn.Text = "Xóa";
        deleteColumn.UseColumnTextForButtonValue = true;
        deleteColumn.FillWeight = 8F;
        deleteColumn.MinimumWidth = 60;
        deleteColumn.FlatStyle = FlatStyle.Flat;
        deleteColumn.DefaultCellStyle = deleteBtnStyle;

        inventoryGrid.Columns.AddRange(
            nameColumn, categoryColumn, purchasePriceColumn, salePriceColumn, stockColumn, editColumn, deleteColumn);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "InventoryPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)inventoryGrid).EndInit();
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
