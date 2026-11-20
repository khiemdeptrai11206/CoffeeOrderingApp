#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;


namespace CoffeeOrderingApp.Views.Admin;

public partial class DashboardPage
{
    private IContainer? components;
    private Panel sidebar = null!, accountBar = null!, scrollContent = null!;
    private TableLayoutPanel navigation = null!, accountLayout = null!, headingLayout = null!;
    private TableLayoutPanel contentLayout = null!, metricsLayout = null!, detailsLayout = null!;
    private TableLayoutPanel revenueLayout = null!, ordersLayout = null!, profitLayout = null!;
    private TableLayoutPanel inventoryLayout = null!, bestLayout = null!;
    private Panel revenueCard = null!, ordersCard = null!, profitCard = null!;
    private Panel inventoryCard = null!, bestSellersCard = null!;
    private Label appName = null!, brandCaption = null!;
    private Label avatar = null!, accountName = null!, roleBadge = null!;
    private Label titleLabel = null!, subtitleLabel = null!, calculationNote = null!;
    private Label revenueTitle = null!, revenueValue = null!, revenueHint = null!;
    private Label ordersTitle = null!, ordersValue = null!, ordersHint = null!;
    private Label profitTitle = null!, profitValue = null!, profitHint = null!;
    private Label inventoryTitle = null!, inventorySubtitle = null!, bestTitle = null!, bestSubtitle = null!, bestNote = null!;
    private Button overviewButton = null!, refreshButton = null!, logoutButton = null!;
    private Label posLabel = null!, inventoryLabel = null!, purchaseLabel = null!;
    private Label invoicesLabel = null!;
    private Button warningButton = null!, reportsButton = null!;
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
        sidebar = new Panel(); accountBar = new Panel(); scrollContent = new Panel();
        navigation = new TableLayoutPanel(); accountLayout = new TableLayoutPanel(); headingLayout = new TableLayoutPanel();
        contentLayout = new TableLayoutPanel(); metricsLayout = new TableLayoutPanel(); detailsLayout = new TableLayoutPanel();
        revenueLayout = new TableLayoutPanel(); ordersLayout = new TableLayoutPanel(); profitLayout = new TableLayoutPanel();
        inventoryLayout = new TableLayoutPanel(); bestLayout = new TableLayoutPanel();
        revenueCard = new Panel(); ordersCard = new Panel(); profitCard = new Panel();
        inventoryCard = new Panel(); bestSellersCard = new Panel();
        appName = new Label(); brandCaption = new Label();
        avatar = new Label(); accountName = new Label(); roleBadge = new Label();
        titleLabel = new Label(); subtitleLabel = new Label(); calculationNote = new Label();
        revenueTitle = new Label(); revenueValue = new Label(); revenueHint = new Label();
        ordersTitle = new Label(); ordersValue = new Label(); ordersHint = new Label();
        profitTitle = new Label(); profitValue = new Label(); profitHint = new Label();
        inventoryTitle = new Label(); inventorySubtitle = new Label(); bestTitle = new Label(); bestSubtitle = new Label(); bestNote = new Label();
        overviewButton = new Button(); refreshButton = new Button(); logoutButton = new Button();
        posLabel = new Label(); inventoryLabel = new Label(); purchaseLabel = new Label();
        warningButton = new Button(); invoicesLabel = new Label(); reportsButton = new Button();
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
        sidebar.SuspendLayout(); navigation.SuspendLayout(); accountBar.SuspendLayout(); accountLayout.SuspendLayout();
        scrollContent.SuspendLayout(); contentLayout.SuspendLayout(); headingLayout.SuspendLayout();
        metricsLayout.SuspendLayout(); detailsLayout.SuspendLayout(); revenueCard.SuspendLayout(); ordersCard.SuspendLayout();
        profitCard.SuspendLayout(); inventoryCard.SuspendLayout(); bestSellersCard.SuspendLayout();
        revenueLayout.SuspendLayout(); ordersLayout.SuspendLayout(); profitLayout.SuspendLayout();
        inventoryLayout.SuspendLayout(); bestLayout.SuspendLayout();
        ((ISupportInitialize)productsGrid).BeginInit();

        // Mục chưa tích hợp là Label không tương tác, không giả làm nút có chức năng.
        sidebar.Name = "sidebar"; sidebar.Dock = DockStyle.Left; sidebar.Width = 240;
        sidebar.Padding = new Padding(20); sidebar.BackColor = Color.FromArgb(22, 76, 74); sidebar.AutoScroll = true;
        sidebar.Controls.Add(navigation); sidebar.Controls.Add(brandCaption);
        sidebar.Controls.Add(appName);
        appName.Text = "CoffeeOrderingApp"; appName.Dock = DockStyle.Top; appName.Height = 48;
        appName.Font = AppTheme.Typography.SemiBold(12F); appName.ForeColor = Color.White;
        appName.TextAlign = ContentAlignment.MiddleLeft;
        brandCaption.Text = "CAFE POS · QUẢN LÝ"; brandCaption.Dock = DockStyle.Top; brandCaption.Height = 40;
        brandCaption.ForeColor = Color.FromArgb(170, 201, 191); brandCaption.Font = AppTheme.Typography.Regular(8F);
        navigation.Dock = DockStyle.Top; navigation.Height = 350;
        navigation.ColumnCount = 1; navigation.RowCount = 7;
        navigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28571F));
        navigation.Controls.Add(overviewButton, 0, 0); navigation.Controls.Add(posLabel, 0, 1);
        navigation.Controls.Add(inventoryLabel, 0, 2); navigation.Controls.Add(purchaseLabel, 0, 3);
        navigation.Controls.Add(warningButton, 0, 4); navigation.Controls.Add(invoicesLabel, 0, 5);
        navigation.Controls.Add(reportsButton, 0, 6);
        overviewButton.Text = "Tổng quan"; overviewButton.Dock = DockStyle.Fill;
        overviewButton.Margin = new Padding(0, 4, 0, 4); overviewButton.FlatStyle = FlatStyle.Flat;
        overviewButton.FlatAppearance.BorderSize = 0; overviewButton.BackColor = sidebar.BackColor;
        overviewButton.ForeColor = Color.White; overviewButton.UseVisualStyleBackColor = false; overviewButton.TabStop = false;
        overviewButton.TextAlign = ContentAlignment.MiddleLeft; overviewButton.Padding = new Padding(12, 0, 0, 0);
        overviewButton.Font = AppTheme.Typography.SemiBold(10F);
        posLabel.Text = "Bán hàng tại quầy"; posLabel.Dock = DockStyle.Fill;
        posLabel.Margin = Padding.Empty; posLabel.Padding = new Padding(12, 0, 0, 0);
        posLabel.ForeColor = Color.FromArgb(179, 201, 193); posLabel.TextAlign = ContentAlignment.MiddleLeft;
        posLabel.AccessibleDescription = "Chưa tích hợp trên Dashboard";
        inventoryLabel.Text = "Hàng hóa và tồn kho"; inventoryLabel.Dock = DockStyle.Fill;
        inventoryLabel.Margin = Padding.Empty; inventoryLabel.Padding = new Padding(12, 0, 0, 0);
        inventoryLabel.ForeColor = Color.FromArgb(179, 201, 193); inventoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        inventoryLabel.AccessibleDescription = "Chưa tích hợp trên Dashboard";
        purchaseLabel.Text = "Phiếu nhập kho"; purchaseLabel.Dock = DockStyle.Fill;
        purchaseLabel.Margin = Padding.Empty; purchaseLabel.Padding = new Padding(12, 0, 0, 0);
        purchaseLabel.ForeColor = Color.FromArgb(179, 201, 193); purchaseLabel.TextAlign = ContentAlignment.MiddleLeft;
        purchaseLabel.AccessibleDescription = "Chưa tích hợp trên Dashboard";
        warningButton.Text = "Cảnh báo tồn kho"; warningButton.Dock = DockStyle.Fill;
        warningButton.Margin = Padding.Empty; warningButton.Padding = new Padding(12, 0, 0, 0);
        warningButton.FlatStyle = FlatStyle.Flat; warningButton.FlatAppearance.BorderSize = 0;
        warningButton.UseVisualStyleBackColor = false;
        warningButton.ForeColor = Color.FromArgb(179, 201, 193); warningButton.TextAlign = ContentAlignment.MiddleLeft;
        invoicesLabel.Text = "Hóa đơn bán hàng"; invoicesLabel.Dock = DockStyle.Fill;
        invoicesLabel.Margin = Padding.Empty; invoicesLabel.Padding = new Padding(12, 0, 0, 0);
        invoicesLabel.ForeColor = Color.FromArgb(179, 201, 193); invoicesLabel.TextAlign = ContentAlignment.MiddleLeft;
        invoicesLabel.AccessibleDescription = "Chưa tích hợp trên Dashboard";
        reportsButton.Text = "Báo cáo & thống kê"; reportsButton.Dock = DockStyle.Fill;
        reportsButton.Margin = Padding.Empty; reportsButton.Padding = new Padding(12, 0, 0, 0);
        reportsButton.FlatStyle = FlatStyle.Flat; reportsButton.FlatAppearance.BorderSize = 0;
        reportsButton.UseVisualStyleBackColor = false;
        reportsButton.BackColor = Color.White; reportsButton.ForeColor = sidebar.BackColor; reportsButton.TextAlign = ContentAlignment.MiddleLeft;

        // Thanh tài khoản.
        accountBar.Name = "accountBar"; accountBar.Dock = DockStyle.Top; accountBar.Height = 80;
        accountBar.Padding = new Padding(16, 10, 24, 10); accountBar.BackColor = Color.White;
        accountBar.Controls.Add(accountLayout);
        accountLayout.Dock = DockStyle.Right; accountLayout.Width = 440;
        accountLayout.ColumnCount = 3; accountLayout.RowCount = 2;
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        accountLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        accountLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        accountLayout.Controls.Add(avatar, 0, 0); accountLayout.SetRowSpan(avatar, 2);
        accountLayout.Controls.Add(accountName, 1, 0); accountLayout.Controls.Add(roleBadge, 1, 1);
        accountLayout.Controls.Add(logoutButton, 2, 0); accountLayout.SetRowSpan(logoutButton, 2);
        avatar.Name = "avatarLabel"; avatar.Text = "?"; avatar.Dock = DockStyle.Fill;
        avatar.Margin = new Padding(0, 4, 8, 4); avatar.BackColor = AppTheme.Colors.TealLightBg;
        avatar.ForeColor = AppTheme.Colors.TealPrimary; avatar.Font = AppTheme.Typography.SemiBold(13F);
        avatar.TextAlign = ContentAlignment.MiddleCenter;
        accountName.Dock = DockStyle.Fill; accountName.Font = AppTheme.Typography.SemiBold(10F);
        accountName.AutoEllipsis = true; accountName.TextAlign = ContentAlignment.MiddleLeft;
        roleBadge.Dock = DockStyle.Fill; roleBadge.ForeColor = AppTheme.Colors.TextMuted; roleBadge.AutoEllipsis = true;
        logoutButton.Text = "Đăng xuất"; logoutButton.Dock = DockStyle.Fill; logoutButton.Margin = new Padding(8);
        logoutButton.FlatStyle = FlatStyle.Flat; logoutButton.FlatAppearance.BorderColor = AppTheme.Colors.RedAccent;
        logoutButton.ForeColor = AppTheme.Colors.RedAccent; logoutButton.UseVisualStyleBackColor = false;
        logoutButton.FlatAppearance.BorderSize = 0; logoutButton.BackColor = Color.White;
        logoutButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.RedAccentSoft;
        logoutButton.Click += LogoutButton_Click;

        // Vùng nội dung có kích thước tối thiểu, cuộn theo DPI khi cửa sổ nhỏ.
        scrollContent.Name = "scrollContent"; scrollContent.Dock = DockStyle.Fill;
        scrollContent.AutoScroll = true; scrollContent.Padding = new Padding(24);
        InitializeStockAlerts();
        scrollContent.Controls.Add(stockAlertsLayout);
        scrollContent.Controls.Add(contentLayout); scrollContent.Layout += ScrollContent_Layout;
        contentLayout.Name = "contentLayout"; contentLayout.Dock = DockStyle.Top; contentLayout.Height = 692;
        contentLayout.MinimumSize = new Size(680, 692); contentLayout.Margin = Padding.Empty;
        contentLayout.ColumnCount = 1; contentLayout.RowCount = 5;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 126F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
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
        titleLabel.Text = "Báo cáo & thống kê"; titleLabel.Dock = DockStyle.Fill; titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.SemiBold(22F); titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.Dock = DockStyle.Fill; subtitleLabel.Margin = Padding.Empty; subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        refreshButton.Name = "refreshButton"; refreshButton.Text = "Làm mới"; refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 8, 0, 8); refreshButton.BackColor = AppTheme.Colors.TealPrimary;
        refreshButton.ForeColor = Color.White; refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0; refreshButton.UseVisualStyleBackColor = false;

        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Margin = Padding.Empty;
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
        dayButton.Text = "Theo ngày";
        monthButton.Text = "Theo tháng";
        yearButton.Text = "Theo năm";
        dayButton.Size = new Size(100, 38);
        dayButton.Margin = new Padding(0, 0, 4, 0);
        dayButton.FlatStyle = FlatStyle.Flat;
        dayButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        dayButton.UseVisualStyleBackColor = false;
        monthButton.Size = new Size(100, 38);
        monthButton.Margin = new Padding(0, 0, 4, 0);
        monthButton.FlatStyle = FlatStyle.Flat;
        monthButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        monthButton.UseVisualStyleBackColor = false;
        yearButton.Size = new Size(100, 38);
        yearButton.Margin = new Padding(0, 0, 4, 0);
        yearButton.FlatStyle = FlatStyle.Flat;
        yearButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        yearButton.UseVisualStyleBackColor = false;
        refreshButton.Margin = new Padding(0, 0, 8, 18);
        reportDatePicker.Dock = DockStyle.Top;
        reportDatePicker.Margin = new Padding(0, 5, 0, 0);
        reportDatePicker.Format = DateTimePickerFormat.Custom;
        reportDatePicker.CustomFormat = "dd/MM/yyyy";
        reportDatePicker.AccessibleName = "Ngày trong kỳ báo cáo";
        exportButton.Text = "Xuất báo cáo";
        exportButton.Dock = DockStyle.Fill;
        exportButton.Margin = new Padding(0, 6, 0, 10);
        exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        exportButton.BackColor = Color.White;
        exportButton.UseVisualStyleBackColor = false;
        exportButton.Enabled = false;

        // Các thẻ trắng phân tách bằng khoảng trống thay vì viền đen.
        metricsLayout.Dock = DockStyle.Fill; metricsLayout.Margin = new Padding(0, 0, 0, 16);
        metricsLayout.ColumnCount = 3; metricsLayout.RowCount = 1;
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        metricsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        metricsLayout.Controls.Add(revenueCard, 0, 0); metricsLayout.Controls.Add(ordersCard, 1, 0); metricsLayout.Controls.Add(profitCard, 2, 0);
        revenueCard.Dock = DockStyle.Fill; revenueCard.Margin = new Padding(0, 0, 8, 0);
        revenueCard.Padding = new Padding(20); revenueCard.BackColor = Color.White;
        revenueCard.BorderStyle = BorderStyle.None; revenueCard.Controls.Add(revenueLayout);
        ordersCard.Dock = DockStyle.Fill; ordersCard.Margin = new Padding(8, 0, 8, 0);
        ordersCard.Padding = new Padding(20); ordersCard.BackColor = Color.White;
        ordersCard.BorderStyle = BorderStyle.None; ordersCard.Controls.Add(ordersLayout);
        profitCard.Dock = DockStyle.Fill; profitCard.Margin = new Padding(8, 0, 0, 0);
        profitCard.Padding = new Padding(20); profitCard.BackColor = Color.White;
        profitCard.BorderStyle = BorderStyle.None; profitCard.Controls.Add(profitLayout);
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
        profitLayout.Dock = DockStyle.Fill; profitLayout.ColumnCount = 1; profitLayout.RowCount = 3;
        profitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        profitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        profitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        profitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        profitLayout.Controls.Add(profitTitle, 0, 0); profitLayout.Controls.Add(profitValue, 0, 1); profitLayout.Controls.Add(profitHint, 0, 2);
        revenueTitle.Text = "Doanh thu"; revenueTitle.Dock = DockStyle.Fill;
        revenueTitle.Margin = Padding.Empty; revenueTitle.ForeColor = AppTheme.Colors.TextMuted;
        revenueValue.Text = "—"; revenueValue.Dock = DockStyle.Fill; revenueValue.Margin = Padding.Empty;
        revenueValue.Font = AppTheme.Typography.SemiBold(22F); revenueValue.AutoEllipsis = true;
        revenueValue.ForeColor = AppTheme.Colors.TealPrimary;
        revenueHint.Dock = DockStyle.Fill; revenueHint.Margin = Padding.Empty;
        revenueHint.Font = AppTheme.Typography.Regular(9F); revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        ordersTitle.Text = "Số hóa đơn"; ordersTitle.Dock = DockStyle.Fill;
        ordersTitle.Margin = Padding.Empty; ordersTitle.ForeColor = AppTheme.Colors.TextMuted;
        ordersValue.Text = "—"; ordersValue.Dock = DockStyle.Fill; ordersValue.Margin = Padding.Empty;
        ordersValue.Font = AppTheme.Typography.SemiBold(22F); ordersValue.AutoEllipsis = true;
        ordersHint.Dock = DockStyle.Fill; ordersHint.Margin = Padding.Empty;
        ordersHint.Font = AppTheme.Typography.Regular(9F); ordersHint.ForeColor = AppTheme.Colors.TextMuted;
        profitTitle.Text = "Lợi nhuận ước tính"; profitTitle.Dock = DockStyle.Fill;
        profitTitle.Margin = Padding.Empty; profitTitle.ForeColor = AppTheme.Colors.TextMuted;
        profitValue.Text = "—"; profitValue.Dock = DockStyle.Fill;
        profitValue.Margin = Padding.Empty; profitValue.Font = AppTheme.Typography.Regular(17F);
        profitValue.ForeColor = AppTheme.Colors.TextSecondary;
        profitHint.Text = "DB chưa có giá vốn"; profitHint.Dock = DockStyle.Fill; profitHint.Margin = Padding.Empty;
        profitHint.Font = AppTheme.Typography.Regular(9F); profitHint.ForeColor = AppTheme.Colors.TextMuted;


        detailsLayout.Dock = DockStyle.Fill; detailsLayout.Margin = Padding.Empty;
        detailsLayout.ColumnCount = 2; detailsLayout.RowCount = 1;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Controls.Add(bestSellersCard, 0, 0); detailsLayout.Controls.Add(inventoryCard, 1, 0);
        inventoryCard.Dock = DockStyle.Fill; inventoryCard.Margin = new Padding(8, 0, 0, 0); inventoryCard.Padding = new Padding(20);
        inventoryCard.BackColor = Color.White; inventoryCard.BorderStyle = BorderStyle.None; inventoryCard.Controls.Add(inventoryLayout);
        bestSellersCard.Dock = DockStyle.Fill; bestSellersCard.Margin = new Padding(0, 0, 8, 0); bestSellersCard.Padding = new Padding(20);
        bestSellersCard.BackColor = Color.White; bestSellersCard.BorderStyle = BorderStyle.None; bestSellersCard.Controls.Add(bestLayout);
        inventoryLayout.Dock = DockStyle.Fill; inventoryLayout.ColumnCount = 1; inventoryLayout.RowCount = 3;
        inventoryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        inventoryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inventoryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        inventoryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        inventoryLayout.Controls.Add(inventoryTitle, 0, 0); inventoryLayout.Controls.Add(inventorySubtitle, 0, 1);
        inventoryTitle.Text = "Hàng tồn lâu chưa bán"; inventoryTitle.Dock = DockStyle.Fill;
        inventoryTitle.Margin = Padding.Empty; inventoryTitle.Font = AppTheme.Typography.SemiBold(12F);
        inventorySubtitle.Text = "DB chưa có số lượng và lịch sử nhập kho."; inventorySubtitle.Dock = DockStyle.Fill; inventorySubtitle.Margin = Padding.Empty;
        inventorySubtitle.ForeColor = AppTheme.Colors.TextMuted; inventorySubtitle.Font = AppTheme.Typography.Regular(9F);
        bestLayout.Dock = DockStyle.Fill; bestLayout.ColumnCount = 1; bestLayout.RowCount = 4;
        bestLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bestLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        bestLayout.Controls.Add(bestTitle, 0, 0); bestLayout.Controls.Add(bestSubtitle, 0, 1);
        bestLayout.Controls.Add(productsGrid, 0, 2); bestLayout.Controls.Add(bestNote, 0, 3);
        bestTitle.Text = "Sản phẩm bán chạy"; bestTitle.Dock = DockStyle.Fill;
        bestTitle.Margin = Padding.Empty; bestTitle.Font = AppTheme.Typography.SemiBold(12F);
        bestSubtitle.Dock = DockStyle.Fill; bestSubtitle.Margin = Padding.Empty;
        bestSubtitle.ForeColor = AppTheme.Colors.TextMuted; bestSubtitle.Font = AppTheme.Typography.Regular(9F);
        bestNote.Text = "Doanh số trước giảm giá hóa đơn, không gồm topping.";
        bestNote.Dock = DockStyle.Fill; bestNote.Margin = new Padding(0, 8, 0, 0);
        bestNote.Font = AppTheme.Typography.Regular(9F); bestNote.ForeColor = AppTheme.Colors.TextMuted;
        calculationNote.Text = "Số liệu của đơn đã thanh toán, phân theo ngày tạo đơn (chưa có ngày thanh toán riêng).";
        calculationNote.Dock = DockStyle.Fill; calculationNote.Margin = new Padding(0, 12, 0, 0);
        calculationNote.Font = AppTheme.Typography.Regular(9F); calculationNote.ForeColor = AppTheme.Colors.TextMuted;

        headerStyle.BackColor = Color.FromArgb(246, 248, 247); headerStyle.ForeColor = AppTheme.Colors.TextSecondary;
        headerStyle.Font = AppTheme.Typography.Regular(9F); headerStyle.WrapMode = DataGridViewTriState.True;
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
        ClientSize = new Size(1450, 970); MinimumSize = new Size(900, 600);
        Font = AppTheme.Typography.Regular(10F); ForeColor = AppTheme.Colors.TextPrimary; BackColor = Color.FromArgb(245, 245, 245);
        Name = "DashboardPage"; Text = "Báo cáo & thống kê - CoffeeOrderingApp";
        StartPosition = FormStartPosition.CenterScreen; WindowState = FormWindowState.Maximized;
        Controls.Add(scrollContent); Controls.Add(accountBar); Controls.Add(sidebar);
        ((ISupportInitialize)productsGrid).EndInit();
        bestLayout.ResumeLayout(false); inventoryLayout.ResumeLayout(false);
        profitLayout.ResumeLayout(false); ordersLayout.ResumeLayout(false); revenueLayout.ResumeLayout(false);
        bestSellersCard.ResumeLayout(false); inventoryCard.ResumeLayout(false); profitCard.ResumeLayout(false);
        ordersCard.ResumeLayout(false); revenueCard.ResumeLayout(false); detailsLayout.ResumeLayout(false);
        metricsLayout.ResumeLayout(false); headingLayout.ResumeLayout(false); contentLayout.ResumeLayout(false);
        scrollContent.ResumeLayout(false); accountLayout.ResumeLayout(false); accountBar.ResumeLayout(false);
        navigation.ResumeLayout(false); sidebar.ResumeLayout(false);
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
