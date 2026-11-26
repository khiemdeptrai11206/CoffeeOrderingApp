#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class UserStatsPage
{
    private IContainer? components;
    private Panel rootPanel = null!, tableCard = null!;
    private Panel totalUsersCard = null!, customerCard = null!, pointsCard = null!, spentCard = null!;
    private TableLayoutPanel mainLayout = null!, headerLayout = null!, metricsLayout = null!;
    private TableLayoutPanel cardLayout = null!, filtersLayout = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label totalUsersTitle = null!, totalUsersValue = null!;
    private Label customerTitle = null!, customerValue = null!;
    private Label pointsTitle = null!, pointsValue = null!;
    private Label spentTitle = null!, spentValue = null!;
    private TextBox searchTextBox = null!;
    private ComboBox roleComboBox = null!, statusComboBox = null!;
    private DataGridView usersGrid = null!;
    private DataGridViewTextBoxColumn nameColumn = null!, phoneColumn = null!, roleColumn = null!, joinedColumn = null!;
    private DataGridViewTextBoxColumn pointsColumn = null!, ordersColumn = null!, spentColumn = null!, statusColumn = null!;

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
        cardLayout = new TableLayoutPanel();
        filtersLayout = new TableLayoutPanel();
        totalUsersCard = new Panel();
        customerCard = new Panel();
        pointsCard = new Panel();
        spentCard = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        totalUsersTitle = new Label(); totalUsersValue = new Label();
        customerTitle = new Label(); customerValue = new Label();
        pointsTitle = new Label(); pointsValue = new Label();
        spentTitle = new Label(); spentValue = new Label();
        searchTextBox = new TextBox();
        roleComboBox = new ComboBox();
        statusComboBox = new ComboBox();
        usersGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        phoneColumn = new DataGridViewTextBoxColumn();
        roleColumn = new DataGridViewTextBoxColumn();
        joinedColumn = new DataGridViewTextBoxColumn();
        pointsColumn = new DataGridViewTextBoxColumn();
        ordersColumn = new DataGridViewTextBoxColumn();
        spentColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();

        SuspendLayout();
        rootPanel.SuspendLayout();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        metricsLayout.SuspendLayout();
        tableCard.SuspendLayout();
        cardLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((ISupportInitialize)usersGrid).BeginInit();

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

        titleLabel.Text = "Thống kê người dùng";
        titleLabel.UseMnemonic = false;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBoldFace(22F);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;

        subtitleLabel.Text = "Đang tải thống kê người dùng…";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);

        metricsLayout.Dock = DockStyle.Fill;
        metricsLayout.Margin = new Padding(0, 0, 0, AdminLayoutStyle.CardGap);

        BuildSimpleCard(totalUsersCard, totalUsersTitle, totalUsersValue, "Tổng tài khoản", AppTheme.Colors.TealPrimary, Padding.Empty);
        BuildSimpleCard(customerCard, customerTitle, customerValue, "Khách hàng thành viên", AppTheme.Colors.TextPrimary, Padding.Empty);
        BuildSimpleCard(pointsCard, pointsTitle, pointsValue, "Tổng điểm tích lũy", Color.FromArgb(180, 110, 20), Padding.Empty);
        BuildSimpleCard(spentCard, spentTitle, spentValue, "Tổng chi tiêu", AppTheme.Colors.Success, Padding.Empty);
        AdminLayoutStyle.ConfigureCardRow(metricsLayout, totalUsersCard, customerCard, pointsCard, spentCard);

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
        cardLayout.Controls.Add(usersGrid, 0, 1);

        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = Padding.Empty;
        filtersLayout.ColumnCount = 3;
        filtersLayout.RowCount = 1;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.Controls.Add(searchTextBox, 0, 0);
        filtersLayout.Controls.Add(roleComboBox, 1, 0);
        filtersLayout.Controls.Add(statusComboBox, 2, 0);

        searchTextBox.PlaceholderText = "Tìm theo tên hoặc số điện thoại...";
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Margin = new Padding(0, 4, 12, 0);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.Font = AppTheme.Typography.Regular(10F);

        roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roleComboBox.Dock = DockStyle.Top;
        roleComboBox.Margin = new Padding(0, 4, 12, 0);
        roleComboBox.Font = AppTheme.Typography.Regular(10F);
        roleComboBox.Items.AddRange(new object[]
        {
            "Tất cả vai trò",
            "Khách hàng",
            "Quản trị viên"
        });
        roleComboBox.SelectedIndex = 0;

        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Dock = DockStyle.Top;
        statusComboBox.Margin = new Padding(0, 4, 0, 0);
        statusComboBox.Font = AppTheme.Typography.Regular(10F);
        statusComboBox.Items.AddRange(new object[]
        {
            "Tất cả trạng thái",
            "Hoạt động",
            "Chưa kích hoạt",
            "Đã khóa"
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

        usersGrid.Dock = DockStyle.Fill;
        usersGrid.BackgroundColor = Color.White;
        usersGrid.BorderStyle = BorderStyle.None;
        usersGrid.ReadOnly = true;
        usersGrid.AllowUserToAddRows = false;
        usersGrid.AllowUserToDeleteRows = false;
        usersGrid.AllowUserToResizeRows = false;
        usersGrid.AutoGenerateColumns = false;
        usersGrid.RowHeadersVisible = false;
        usersGrid.MultiSelect = false;
        usersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        usersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        usersGrid.EnableHeadersVisualStyles = false;
        usersGrid.ColumnHeadersHeight = 44;
        usersGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        usersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        usersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        usersGrid.GridColor = Color.FromArgb(237, 240, 238);
        usersGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        usersGrid.DefaultCellStyle = bodyStyle;
        usersGrid.RowTemplate.Height = 50;

        nameColumn.HeaderText = "Họ và tên";
        nameColumn.FillWeight = 19F;
        nameColumn.MinimumWidth = 130;
        nameColumn.DefaultCellStyle = new DataGridViewCellStyle { Font = AppTheme.Typography.SemiBoldFace(10F) };

        phoneColumn.HeaderText = "Số điện thoại";
        phoneColumn.FillWeight = 13F;
        phoneColumn.MinimumWidth = 110;

        roleColumn.HeaderText = "Vai trò";
        roleColumn.FillWeight = 12F;
        roleColumn.MinimumWidth = 95;
        roleColumn.DefaultCellStyle = centerStyle;

        joinedColumn.HeaderText = "Ngày tham gia";
        joinedColumn.FillWeight = 13F;
        joinedColumn.MinimumWidth = 110;
        joinedColumn.DefaultCellStyle = centerStyle;

        pointsColumn.HeaderText = "Điểm tích lũy";
        pointsColumn.FillWeight = 13F;
        pointsColumn.MinimumWidth = 115;
        pointsColumn.DefaultCellStyle = centerStyle;

        ordersColumn.HeaderText = "Số đơn mua";
        ordersColumn.FillWeight = 12F;
        ordersColumn.MinimumWidth = 105;
        ordersColumn.DefaultCellStyle = centerStyle;

        spentColumn.HeaderText = "Tổng chi tiêu";
        spentColumn.FillWeight = 16F;
        spentColumn.MinimumWidth = 115;
        spentColumn.DefaultCellStyle = moneyStyle;

        statusColumn.HeaderText = "Trạng thái";
        statusColumn.FillWeight = 13F;
        statusColumn.MinimumWidth = 100;
        statusColumn.DefaultCellStyle = centerStyle;

        usersGrid.Columns.AddRange(
            nameColumn, phoneColumn, roleColumn, joinedColumn,
            pointsColumn, ordersColumn, spentColumn, statusColumn);
        AdminLayoutStyle.AlignGridHeaders(usersGrid);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 892);
        BackColor = AppTheme.Colors.CreamBg;
        ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F);
        Name = "UserStatsPage";
        Controls.Add(rootPanel);

        ((ISupportInitialize)usersGrid).EndInit();
        filtersLayout.ResumeLayout(false);
        filtersLayout.PerformLayout();
        cardLayout.ResumeLayout(false);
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
