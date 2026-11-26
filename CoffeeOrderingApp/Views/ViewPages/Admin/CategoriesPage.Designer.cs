#nullable enable
using System.ComponentModel;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class CategoriesPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, cardLayout = null!, filtersLayout = null!;
    private FlowLayoutPanel headerButtons = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Button addButton = null!;
    private TextBox searchTextBox = null!;
    private DataGridView categoriesGrid = null!;
    private DataGridViewTextBoxColumn codeColumn = null!, nameColumn = null!, sortOrderColumn = null!;
    private DataGridViewTextBoxColumn productCountColumn = null!, createdColumn = null!;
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
        searchTextBox = new TextBox();
        categoriesGrid = new DataGridView();
        codeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        sortOrderColumn = new DataGridViewTextBoxColumn();
        productCountColumn = new DataGridViewTextBoxColumn();
        createdColumn = new DataGridViewTextBoxColumn();
        editColumn = new DataGridViewButtonColumn();
        deleteColumn = new DataGridViewButtonColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        tableCard.SuspendLayout();
        cardLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((ISupportInitialize)categoriesGrid).BeginInit();

        rootPanel.Dock = DockStyle.Fill;
        rootPanel.BackColor = AppTheme.Colors.CreamBg;
        rootPanel.Padding = AdminLayoutStyle.PagePadding;
        rootPanel.Controls.Add(mainLayout);

        mainLayout.Dock = DockStyle.Fill;
        mainLayout.ColumnCount = 1;
        mainLayout.RowCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, AdminLayoutStyle.HeaderRowHeight));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(tableCard, 0, 1);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 2;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 276F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, AdminLayoutStyle.HeaderTitleRowHeight));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(headerButtons, 1, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.SetColumnSpan(subtitleLabel, 2);

        titleLabel.Text = "Quản lý danh mục";
        titleLabel.UseMnemonic = false;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang tải danh sách danh mục…";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        addButton.Text = "+ Thêm mới";
        AdminLayoutStyle.StylePrimaryButton(addButton);
        addButton.Click += AddButton_Click;
        AdminLayoutStyle.ConfigureHeaderActions(headerButtons, addButton);

        tableCard.Dock = DockStyle.Fill;
        tableCard.Margin = Padding.Empty;
        tableCard.Padding = AdminLayoutStyle.CardPadding;
        tableCard.BackColor = Color.White;
        tableCard.Controls.Add(cardLayout);

        cardLayout.Dock = DockStyle.Fill;
        cardLayout.ColumnCount = 1;
        cardLayout.RowCount = 2;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(filtersLayout, 0, 0);
        cardLayout.Controls.Add(categoriesGrid, 0, 1);

        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = Padding.Empty;
        filtersLayout.ColumnCount = 1;
        filtersLayout.RowCount = 1;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.Controls.Add(searchTextBox, 0, 0);

        searchTextBox.PlaceholderText = "Tìm theo tên hoặc mã danh mục...";
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Margin = new Padding(0, 4, 0, 0);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.Font = AppTheme.Typography.Regular(10F);
        searchTextBox.TextChanged += Filters_Changed;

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

        categoriesGrid.Dock = DockStyle.Fill;
        categoriesGrid.BackgroundColor = Color.White;
        categoriesGrid.BorderStyle = BorderStyle.None;
        categoriesGrid.ReadOnly = true;
        categoriesGrid.AllowUserToAddRows = false;
        categoriesGrid.AllowUserToDeleteRows = false;
        categoriesGrid.AllowUserToResizeRows = false;
        categoriesGrid.AutoGenerateColumns = false;
        categoriesGrid.RowHeadersVisible = false;
        categoriesGrid.MultiSelect = false;
        categoriesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        categoriesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        categoriesGrid.EnableHeadersVisualStyles = false;
        categoriesGrid.ColumnHeadersHeight = 44;
        categoriesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        categoriesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        categoriesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        categoriesGrid.GridColor = Color.FromArgb(237, 240, 238);
        categoriesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        categoriesGrid.DefaultCellStyle = bodyStyle;
        categoriesGrid.RowTemplate.Height = 52;
        categoriesGrid.CellClick += CategoriesGrid_CellClick;

        codeColumn.HeaderText = "Mã DM";
        codeColumn.FillWeight = 14F;
        codeColumn.MinimumWidth = 90;
        codeColumn.DefaultCellStyle = codeStyle;

        nameColumn.HeaderText = "Tên danh mục";
        nameColumn.FillWeight = 32F;
        nameColumn.MinimumWidth = 150;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        sortOrderColumn.HeaderText = "Thứ tự hiển thị";
        sortOrderColumn.FillWeight = 14F;
        sortOrderColumn.MinimumWidth = 110;
        sortOrderColumn.DefaultCellStyle = centerStyle;

        productCountColumn.HeaderText = "Số mặt hàng";
        productCountColumn.FillWeight = 14F;
        productCountColumn.MinimumWidth = 105;
        productCountColumn.DefaultCellStyle = centerStyle;

        createdColumn.HeaderText = "Ngày tạo";
        createdColumn.FillWeight = 16F;
        createdColumn.MinimumWidth = 110;
        createdColumn.DefaultCellStyle = centerStyle;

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

        categoriesGrid.Columns.AddRange(
            codeColumn, nameColumn, sortOrderColumn, productCountColumn, createdColumn, editColumn, deleteColumn);
        AdminLayoutStyle.AlignGridHeaders(categoriesGrid);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "CategoriesPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)categoriesGrid).EndInit();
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
