#nullable enable
using System.ComponentModel;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin;

partial class SalesInvoicesPage
{
    private IContainer? components;
    private Panel scrollContent = null!;
    private TableLayoutPanel catalogHeading = null!;
    private Label catalogTitle = null!, catalogSubtitle = null!, sampleNote = null!;
    private Label searchLabel = null!, paymentLabel = null!, statusLabel = null!, periodLabel = null!;
    private TableLayoutPanel pageLayout = null!, headingLayout = null!, statisticsLayout = null!;
    private TableLayoutPanel revenueCard = null!, completedCard = null!, averageCard = null!, refundedCard = null!;
    private TableLayoutPanel invoiceLayout = null!, filterLayout = null!, footerLayout = null!;
    private Panel revenueBorder = null!, completedBorder = null!, averageBorder = null!, refundedBorder = null!, invoiceBorder = null!;
    private Label titleLabel = null!, subtitleLabel = null!;
    private Label revenueHint = null!, completedHint = null!, averageHint = null!, refundedHint = null!;
    private Label revenueTitle = null!, completedTitle = null!, averageTitle = null!, refundedTitle = null!;
    private Label revenueValue = null!, completedValue = null!, averageValue = null!, refundedValue = null!;
    private Label paginationLabel = null!;
    private Button exportButton = null!, refreshButton = null!, previousButton = null!, firstButton = null!, secondButton = null!, thirdButton = null!, nextButton = null!;
    private FlowLayoutPanel paginationButtons = null!;
    private TextBox searchBox = null!;
    private ComboBox paymentFilter = null!, statusFilter = null!, periodFilter = null!;
    private DataGridView invoicesGrid = null!;
    private DataGridViewTextBoxColumn codeColumn = null!, timeColumn = null!, customerColumn = null!, channelColumn = null!;
    private DataGridViewTextBoxColumn cashierColumn = null!, paymentColumn = null!, totalColumn = null!, statusColumn = null!;
    private DataGridViewButtonColumn viewColumn = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        scrollContent = new Panel(); catalogHeading = new TableLayoutPanel();
        catalogTitle = new Label(); catalogSubtitle = new Label(); sampleNote = new Label();
        searchLabel = new Label(); paymentLabel = new Label(); statusLabel = new Label(); periodLabel = new Label();
        pageLayout = new TableLayoutPanel(); headingLayout = new TableLayoutPanel(); statisticsLayout = new TableLayoutPanel();
        revenueCard = new TableLayoutPanel(); completedCard = new TableLayoutPanel();
        averageCard = new TableLayoutPanel(); refundedCard = new TableLayoutPanel();
        invoiceLayout = new TableLayoutPanel(); filterLayout = new TableLayoutPanel(); footerLayout = new TableLayoutPanel();
        revenueBorder = new Panel(); completedBorder = new Panel(); averageBorder = new Panel(); refundedBorder = new Panel(); invoiceBorder = new Panel();
        titleLabel = new Label(); subtitleLabel = new Label(); exportButton = new Button(); refreshButton = new Button();
        revenueHint = new Label(); completedHint = new Label(); averageHint = new Label(); refundedHint = new Label();
        revenueTitle = new Label(); completedTitle = new Label(); averageTitle = new Label(); refundedTitle = new Label();
        revenueValue = new Label(); completedValue = new Label(); averageValue = new Label(); refundedValue = new Label();
        searchBox = new TextBox(); paymentFilter = new ComboBox(); statusFilter = new ComboBox(); periodFilter = new ComboBox();
        invoicesGrid = new DataGridView();
        codeColumn = new DataGridViewTextBoxColumn(); timeColumn = new DataGridViewTextBoxColumn();
        customerColumn = new DataGridViewTextBoxColumn(); channelColumn = new DataGridViewTextBoxColumn();
        cashierColumn = new DataGridViewTextBoxColumn(); paymentColumn = new DataGridViewTextBoxColumn();
        totalColumn = new DataGridViewTextBoxColumn(); statusColumn = new DataGridViewTextBoxColumn(); viewColumn = new DataGridViewButtonColumn();
        paginationLabel = new Label(); paginationButtons = new FlowLayoutPanel();
        previousButton = new Button(); firstButton = new Button(); secondButton = new Button(); thirdButton = new Button(); nextButton = new Button();
        SuspendLayout(); scrollContent.SuspendLayout(); catalogHeading.SuspendLayout();
        pageLayout.SuspendLayout(); headingLayout.SuspendLayout(); statisticsLayout.SuspendLayout();
        revenueCard.SuspendLayout(); completedCard.SuspendLayout(); averageCard.SuspendLayout(); refundedCard.SuspendLayout();
        invoiceLayout.SuspendLayout(); filterLayout.SuspendLayout(); footerLayout.SuspendLayout(); paginationButtons.SuspendLayout();
        ((ISupportInitialize)invoicesGrid).BeginInit();

        scrollContent.Name = "scrollContent"; scrollContent.Dock = DockStyle.Fill;
        scrollContent.Padding = new Padding(28, 20, 28, 20); scrollContent.AutoScroll = true;
        scrollContent.BackColor = AppTheme.Colors.CreamBg;
        scrollContent.Controls.Add(pageLayout); scrollContent.Layout += ScrollContent_Layout;
        pageLayout.Name = "pageLayout"; pageLayout.Dock = DockStyle.Top; pageLayout.MinimumSize = new Size(900, 880);
        pageLayout.Height = 880; pageLayout.Margin = Padding.Empty;
        pageLayout.ColumnCount = 1; pageLayout.RowCount = 4;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        pageLayout.Controls.Add(headingLayout, 0, 0); pageLayout.Controls.Add(statisticsLayout, 0, 1); pageLayout.Controls.Add(invoiceBorder, 0, 2);
        pageLayout.Controls.Add(sampleNote, 0, 3);
        sampleNote.Text = "Dữ liệu từ đơn hàng trong database; thời gian là ngày tạo đơn.";
        sampleNote.Dock = DockStyle.Fill; sampleNote.Margin = new Padding(0, 12, 0, 0);
        sampleNote.Padding = new Padding(12, 6, 12, 6); sampleNote.BackColor = AppTheme.Colors.SurfacePaper;
        sampleNote.Font = AppTheme.Typography.Regular(8.5F); sampleNote.ForeColor = AppTheme.Colors.TextMuted;
        sampleNote.TextAlign = ContentAlignment.MiddleLeft;
        invoiceBorder.Name = "invoiceBorder"; invoiceBorder.Dock = DockStyle.Fill; invoiceBorder.Padding = new Padding(24, 18, 24, 18);
        invoiceBorder.BackColor = Color.White; invoiceBorder.Margin = Padding.Empty;
        invoiceBorder.Controls.Add(invoiceLayout);

        headingLayout.Name = "headingLayout"; headingLayout.Dock = DockStyle.Fill; headingLayout.Margin = Padding.Empty;
        headingLayout.ColumnCount = 3; headingLayout.RowCount = 2;
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        headingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F)); headingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headingLayout.Controls.Add(titleLabel, 0, 0); headingLayout.Controls.Add(subtitleLabel, 0, 1);
        headingLayout.Controls.Add(refreshButton, 1, 0); headingLayout.Controls.Add(exportButton, 2, 0); headingLayout.SetColumnSpan(subtitleLabel, 3);
        titleLabel.Name = "titleLabel"; titleLabel.Text = "Hóa đơn bán hàng"; titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty; titleLabel.Font = AppTheme.Typography.SemiBoldFace(23F); titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        titleLabel.AutoEllipsis = true;
        subtitleLabel.Text = "Tra cứu, kiểm tra và xuất hóa đơn đã phát sinh"; subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty; subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.Font = AppTheme.Typography.Regular(10F);
        exportButton.Name = "exportButton"; exportButton.Text = "Xuất danh sách"; exportButton.Dock = DockStyle.Fill;
        exportButton.Margin = new Padding(0, 6, 0, 10); exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.Font = AppTheme.Typography.SemiBoldFace(10F); exportButton.ForeColor = AppTheme.Colors.TealPrimary;
        exportButton.BackColor = Color.White; exportButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226);
        exportButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        exportButton.UseVisualStyleBackColor = false; exportButton.Cursor = Cursors.Hand;
        refreshButton.Name = "refreshButton"; refreshButton.Text = "Làm mới"; refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 6, 12, 10); refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.BackColor = AppTheme.Colors.TealPrimary; refreshButton.ForeColor = Color.White;
        refreshButton.FlatAppearance.BorderSize = 0; refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Cursor = Cursors.Hand;

        statisticsLayout.Name = "statisticsLayout"; statisticsLayout.Dock = DockStyle.Fill; statisticsLayout.Margin = new Padding(0, 0, 0, 16);
        statisticsLayout.ColumnCount = 4; statisticsLayout.RowCount = 1;
        statisticsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); statisticsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statisticsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); statisticsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statisticsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statisticsLayout.Controls.Add(revenueBorder, 0, 0); statisticsLayout.Controls.Add(completedBorder, 1, 0);
        statisticsLayout.Controls.Add(averageBorder, 2, 0); statisticsLayout.Controls.Add(refundedBorder, 3, 0);
        revenueBorder.Name = "revenueBorder"; revenueBorder.Dock = DockStyle.Fill;
        revenueBorder.Margin = new Padding(0, 0, 8, 0); revenueBorder.Controls.Add(revenueCard);
        completedBorder.Name = "completedBorder"; completedBorder.Dock = DockStyle.Fill;
        completedBorder.Margin = new Padding(8, 0, 8, 0); completedBorder.Controls.Add(completedCard);
        averageBorder.Name = "averageBorder"; averageBorder.Dock = DockStyle.Fill;
        averageBorder.Margin = new Padding(8, 0, 8, 0); averageBorder.Controls.Add(averageCard);
        refundedBorder.Name = "refundedBorder"; refundedBorder.Dock = DockStyle.Fill;
        refundedBorder.Margin = new Padding(8, 0, 0, 0); refundedBorder.Controls.Add(refundedCard);

        revenueCard.Name = "revenueCard"; revenueCard.Dock = DockStyle.Fill; revenueCard.BackColor = AppTheme.Colors.TealLightBg;
        revenueCard.Margin = Padding.Empty;
        revenueCard.Padding = new Padding(22, 14, 22, 14); revenueCard.ColumnCount = 1; revenueCard.RowCount = 3;
        revenueCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        revenueCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); revenueCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        revenueCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        revenueCard.Controls.Add(revenueTitle, 0, 0); revenueCard.Controls.Add(revenueValue, 0, 1); revenueCard.Controls.Add(revenueHint, 0, 2);
        revenueHint.Text = "Đơn đã thanh toán theo bộ lọc"; revenueHint.Dock = DockStyle.Fill; revenueHint.Margin = Padding.Empty;
        revenueHint.Font = AppTheme.Typography.Regular(8.5F); revenueHint.ForeColor = AppTheme.Colors.TextMuted;
        revenueTitle.Text = "Doanh thu"; revenueTitle.Dock = DockStyle.Fill; revenueTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        revenueTitle.Margin = Padding.Empty; revenueTitle.ForeColor = AppTheme.Colors.TealPrimary;
        revenueValue.Name = "revenueValue"; revenueValue.Dock = DockStyle.Fill; revenueValue.Font = AppTheme.Typography.SemiBoldFace(24F);
        revenueValue.Margin = Padding.Empty; revenueValue.ForeColor = AppTheme.Colors.TealPrimary; revenueValue.AutoEllipsis = true;
        revenueValue.TextAlign = ContentAlignment.MiddleLeft;

        completedCard.Name = "completedCard"; completedCard.Dock = DockStyle.Fill; completedCard.BackColor = Color.White;
        completedCard.Margin = Padding.Empty;
        completedCard.Padding = new Padding(22, 14, 22, 14); completedCard.ColumnCount = 1; completedCard.RowCount = 3;
        completedCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        completedCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); completedCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        completedCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        completedCard.Controls.Add(completedTitle, 0, 0); completedCard.Controls.Add(completedValue, 0, 1); completedCard.Controls.Add(completedHint, 0, 2);
        completedHint.Text = "Hóa đơn đã thanh toán"; completedHint.Dock = DockStyle.Fill; completedHint.Margin = Padding.Empty;
        completedHint.Font = AppTheme.Typography.Regular(8.5F); completedHint.ForeColor = AppTheme.Colors.TextMuted;
        completedTitle.Text = "Hóa đơn hoàn tất"; completedTitle.Dock = DockStyle.Fill; completedTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        completedTitle.Margin = Padding.Empty; completedTitle.ForeColor = AppTheme.Colors.TextMuted;
        completedValue.Name = "completedValue"; completedValue.Dock = DockStyle.Fill; completedValue.Font = AppTheme.Typography.SemiBoldFace(24F);
        completedValue.Margin = Padding.Empty; completedValue.AutoEllipsis = true;
        completedValue.TextAlign = ContentAlignment.MiddleLeft;

        averageCard.Name = "averageCard"; averageCard.Dock = DockStyle.Fill; averageCard.BackColor = AppTheme.Colors.SurfacePaper;
        averageCard.Margin = Padding.Empty;
        averageCard.Padding = new Padding(22, 14, 22, 14); averageCard.ColumnCount = 1; averageCard.RowCount = 3;
        averageCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        averageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); averageCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        averageCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        averageCard.Controls.Add(averageTitle, 0, 0); averageCard.Controls.Add(averageValue, 0, 1); averageCard.Controls.Add(averageHint, 0, 2);
        averageHint.Text = "Giá trị trên mỗi hóa đơn"; averageHint.Dock = DockStyle.Fill; averageHint.Margin = Padding.Empty;
        averageHint.Font = AppTheme.Typography.Regular(8.5F); averageHint.ForeColor = AppTheme.Colors.TextMuted;
        averageTitle.Text = "Giá trị trung bình"; averageTitle.Dock = DockStyle.Fill; averageTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        averageTitle.Margin = Padding.Empty; averageTitle.ForeColor = AppTheme.Colors.TextMuted;
        averageValue.Name = "averageValue"; averageValue.Dock = DockStyle.Fill; averageValue.Font = AppTheme.Typography.SemiBoldFace(24F);
        averageValue.Margin = Padding.Empty; averageValue.AutoEllipsis = true;
        averageValue.TextAlign = ContentAlignment.MiddleLeft;

        refundedCard.Name = "refundedCard"; refundedCard.Dock = DockStyle.Fill; refundedCard.BackColor = Color.White;
        refundedCard.Margin = Padding.Empty;
        refundedCard.Padding = new Padding(22, 14, 22, 14); refundedCard.ColumnCount = 1; refundedCard.RowCount = 3;
        refundedCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        refundedCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); refundedCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        refundedCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        refundedCard.Controls.Add(refundedTitle, 0, 0); refundedCard.Controls.Add(refundedValue, 0, 1); refundedCard.Controls.Add(refundedHint, 0, 2);
        refundedHint.Text = "Không tính vào doanh thu"; refundedHint.Dock = DockStyle.Fill; refundedHint.Margin = Padding.Empty;
        refundedHint.Font = AppTheme.Typography.Regular(8.5F); refundedHint.ForeColor = AppTheme.Colors.TextMuted;
        refundedTitle.Text = "Đơn đã hủy"; refundedTitle.Dock = DockStyle.Fill; refundedTitle.Font = AppTheme.Typography.SemiBoldFace(10F);
        refundedTitle.Margin = Padding.Empty; refundedTitle.ForeColor = AppTheme.Colors.TextMuted;
        refundedValue.Name = "refundedValue"; refundedValue.Dock = DockStyle.Fill; refundedValue.Font = AppTheme.Typography.SemiBoldFace(24F);
        refundedValue.Margin = Padding.Empty; refundedValue.ForeColor = AppTheme.Colors.RedAccent; refundedValue.AutoEllipsis = true;
        refundedValue.TextAlign = ContentAlignment.MiddleLeft;

        invoiceLayout.Name = "invoiceLayout"; invoiceLayout.Dock = DockStyle.Fill; invoiceLayout.BackColor = Color.White;
        invoiceLayout.Margin = Padding.Empty; invoiceLayout.ColumnCount = 1; invoiceLayout.RowCount = 4;
        invoiceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F)); invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        invoiceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        invoiceLayout.Controls.Add(catalogHeading, 0, 0); invoiceLayout.Controls.Add(filterLayout, 0, 1);
        invoiceLayout.Controls.Add(invoicesGrid, 0, 2); invoiceLayout.Controls.Add(footerLayout, 0, 3);
        catalogHeading.Name = "catalogHeading"; catalogHeading.Dock = DockStyle.Fill; catalogHeading.Margin = Padding.Empty;
        catalogHeading.ColumnCount = 1; catalogHeading.RowCount = 2;
        catalogHeading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogHeading.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); catalogHeading.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogHeading.Controls.Add(catalogTitle, 0, 0); catalogHeading.Controls.Add(catalogSubtitle, 0, 1);
        catalogTitle.Text = "Danh sách hóa đơn"; catalogTitle.Dock = DockStyle.Fill; catalogTitle.Margin = Padding.Empty;
        catalogTitle.Font = AppTheme.Typography.SemiBoldFace(13F); catalogTitle.TextAlign = ContentAlignment.MiddleLeft;
        catalogSubtitle.Text = "Thông tin bán hàng, thanh toán và trạng thái hóa đơn";
        catalogSubtitle.Dock = DockStyle.Fill; catalogSubtitle.Margin = Padding.Empty;
        catalogSubtitle.Font = AppTheme.Typography.Regular(9F); catalogSubtitle.ForeColor = AppTheme.Colors.TextMuted;
        filterLayout.Name = "filterLayout"; filterLayout.Dock = DockStyle.Fill; filterLayout.Margin = Padding.Empty;
        filterLayout.ColumnCount = 4; filterLayout.RowCount = 2;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 194F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F)); filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Controls.Add(searchLabel, 0, 0); filterLayout.Controls.Add(paymentLabel, 1, 0);
        filterLayout.Controls.Add(statusLabel, 2, 0); filterLayout.Controls.Add(periodLabel, 3, 0);
        searchLabel.Text = "Tìm kiếm hóa đơn"; searchLabel.Dock = DockStyle.Fill; searchLabel.Margin = Padding.Empty;
        searchLabel.Font = AppTheme.Typography.Regular(9F); searchLabel.ForeColor = AppTheme.Colors.TextMuted;
        paymentLabel.Text = "Phương thức thanh toán"; paymentLabel.Dock = DockStyle.Fill; paymentLabel.Margin = Padding.Empty;
        paymentLabel.Font = AppTheme.Typography.Regular(9F); paymentLabel.ForeColor = AppTheme.Colors.TextMuted;
        statusLabel.Text = "Trạng thái"; statusLabel.Dock = DockStyle.Fill; statusLabel.Margin = Padding.Empty;
        statusLabel.Font = AppTheme.Typography.Regular(9F); statusLabel.ForeColor = AppTheme.Colors.TextMuted;
        periodLabel.Text = "Thời gian"; periodLabel.Dock = DockStyle.Fill; periodLabel.Margin = Padding.Empty;
        periodLabel.Font = AppTheme.Typography.Regular(9F); periodLabel.ForeColor = AppTheme.Colors.TextMuted;
        filterLayout.Controls.Add(searchBox, 0, 1); filterLayout.Controls.Add(paymentFilter, 1, 1);
        filterLayout.Controls.Add(statusFilter, 2, 1); filterLayout.Controls.Add(periodFilter, 3, 1);
        searchBox.Name = "searchBox"; searchBox.PlaceholderText = "Tìm mã hóa đơn, khách hàng, bàn...";
        searchBox.Anchor = AnchorStyles.Left | AnchorStyles.Right; searchBox.Margin = new Padding(0, 0, 12, 16);
        searchBox.Font = AppTheme.Typography.Regular(10.5F); searchBox.BackColor = Color.White;
        searchBox.BorderStyle = BorderStyle.FixedSingle; searchBox.AccessibleName = "Tìm hóa đơn";
        paymentFilter.Name = "paymentFilter"; paymentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        paymentFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right; paymentFilter.Margin = new Padding(0, 0, 12, 16);
        paymentFilter.Font = AppTheme.Typography.Regular(10.5F); paymentFilter.BackColor = Color.White;
        paymentFilter.AccessibleName = "Phương thức thanh toán";
        statusFilter.Name = "statusFilter"; statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        statusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right; statusFilter.Margin = new Padding(0, 0, 12, 16);
        statusFilter.Font = AppTheme.Typography.Regular(10.5F); statusFilter.BackColor = Color.White;
        statusFilter.AccessibleName = "Trạng thái hóa đơn";
        periodFilter.Name = "periodFilter"; periodFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        periodFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right; periodFilter.Margin = new Padding(0, 0, 0, 16);
        periodFilter.Font = AppTheme.Typography.Regular(10.5F); periodFilter.BackColor = Color.White;
        periodFilter.AccessibleName = "Thời gian";

        invoicesGrid.Name = "invoicesGrid"; invoicesGrid.Dock = DockStyle.Fill; invoicesGrid.Margin = Padding.Empty;
        invoicesGrid.ReadOnly = true; invoicesGrid.AllowUserToAddRows = false; invoicesGrid.AllowUserToDeleteRows = false;
        invoicesGrid.AllowUserToResizeRows = false; invoicesGrid.AutoGenerateColumns = false; invoicesGrid.RowHeadersVisible = false;
        invoicesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; invoicesGrid.MultiSelect = false;
        invoicesGrid.EnableHeadersVisualStyles = false; invoicesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        invoicesGrid.ScrollBars = ScrollBars.Both; invoicesGrid.BackgroundColor = Color.White; invoicesGrid.BorderStyle = BorderStyle.None;
        invoicesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; invoicesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        invoicesGrid.GridColor = Color.FromArgb(232, 237, 233); invoicesGrid.RowTemplate.Height = 60; invoicesGrid.RowTemplate.MinimumHeight = 60;
        invoicesGrid.ColumnHeadersHeight = 42; invoicesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        invoicesGrid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White, ForeColor = AppTheme.Colors.TextPrimary, Font = AppTheme.Typography.Regular(10F),
            SelectionBackColor = AppTheme.Colors.TealLightBg, SelectionForeColor = AppTheme.Colors.TextPrimary,
            Padding = new Padding(8, 0, 8, 0), Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        invoicesGrid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(246, 248, 247), ForeColor = AppTheme.Colors.TextSecondary,
            Font = AppTheme.Typography.SemiBoldFace(9F), Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft, SelectionBackColor = Color.FromArgb(246, 248, 247),
            SelectionForeColor = AppTheme.Colors.TextSecondary, WrapMode = DataGridViewTriState.True
        };
        codeColumn.Name = "codeColumn"; codeColumn.HeaderText = "Mã hóa đơn"; codeColumn.MinimumWidth = 175; codeColumn.FillWeight = 175F;
        codeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        codeColumn.DefaultCellStyle.ForeColor = AppTheme.Colors.TealPrimary;
        codeColumn.DefaultCellStyle.SelectionForeColor = AppTheme.Colors.TealPrimary;
        timeColumn.Name = "timeColumn"; timeColumn.HeaderText = "Thời gian"; timeColumn.MinimumWidth = 108; timeColumn.FillWeight = 108F;
        timeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        timeColumn.ValueType = typeof(DateTime); timeColumn.DefaultCellStyle.Format = "HH:mm'\n'dd/MM/yyyy";
        timeColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        customerColumn.Name = "customerColumn"; customerColumn.HeaderText = "Khách hàng"; customerColumn.MinimumWidth = 170; customerColumn.FillWeight = 170F;
        customerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        channelColumn.Name = "channelColumn"; channelColumn.HeaderText = "Kênh bán"; channelColumn.MinimumWidth = 100; channelColumn.FillWeight = 100F;
        channelColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        cashierColumn.Name = "cashierColumn"; cashierColumn.HeaderText = "Thu ngân"; cashierColumn.MinimumWidth = 145; cashierColumn.FillWeight = 145F;
        cashierColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        paymentColumn.Name = "paymentColumn"; paymentColumn.HeaderText = "Thanh toán"; paymentColumn.MinimumWidth = 135; paymentColumn.FillWeight = 135F;
        paymentColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        totalColumn.Name = "totalColumn"; totalColumn.HeaderText = "Tổng tiền"; totalColumn.MinimumWidth = 110; totalColumn.FillWeight = 110F;
        totalColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        totalColumn.ValueType = typeof(decimal); totalColumn.DefaultCellStyle.Format = "#,##0'đ'";
        totalColumn.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        totalColumn.DefaultCellStyle.Font = AppTheme.Typography.SemiBold(10F);
        totalColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        statusColumn.Name = "statusColumn"; statusColumn.HeaderText = "Trạng thái"; statusColumn.MinimumWidth = 145; statusColumn.FillWeight = 145F;
        statusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        statusColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        statusColumn.DefaultCellStyle.Font = AppTheme.Typography.SemiBoldFace(9F);
        viewColumn.Name = "viewColumn"; viewColumn.HeaderText = "Xem"; viewColumn.MinimumWidth = 58; viewColumn.FillWeight = 58F;
        viewColumn.Text = "Xem"; viewColumn.UseColumnTextForButtonValue = true; viewColumn.FlatStyle = FlatStyle.Flat;
        viewColumn.DefaultCellStyle.ForeColor = AppTheme.Colors.TealPrimary;
        viewColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        viewColumn.DefaultCellStyle.Padding = new Padding(7, 16, 7, 16);
        viewColumn.DefaultCellStyle.SelectionForeColor = AppTheme.Colors.TealPrimary;
        invoicesGrid.Columns.AddRange(codeColumn, timeColumn, customerColumn, channelColumn, cashierColumn, paymentColumn, totalColumn, statusColumn, viewColumn);

        footerLayout.Name = "footerLayout"; footerLayout.Dock = DockStyle.Fill; footerLayout.Margin = Padding.Empty;
        footerLayout.Padding = new Padding(0, 16, 0, 0); footerLayout.ColumnCount = 2; footerLayout.RowCount = 1;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F)); footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 232F));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerLayout.Controls.Add(paginationLabel, 0, 0); footerLayout.Controls.Add(paginationButtons, 1, 0);
        paginationLabel.Text = "0 hóa đơn"; paginationLabel.Dock = DockStyle.Fill; paginationLabel.Margin = Padding.Empty;
        paginationLabel.TextAlign = ContentAlignment.MiddleLeft; paginationLabel.ForeColor = AppTheme.Colors.TextMuted;
        paginationButtons.Dock = DockStyle.Fill; paginationButtons.Margin = Padding.Empty; paginationButtons.WrapContents = false;
        paginationButtons.Controls.Add(previousButton); paginationButtons.Controls.Add(firstButton); paginationButtons.Controls.Add(secondButton);
        paginationButtons.Controls.Add(thirdButton); paginationButtons.Controls.Add(nextButton);
        previousButton.Name = "previousButton"; previousButton.Text = "‹"; previousButton.Size = new Size(38, 36);
        previousButton.Margin = new Padding(4, 0, 4, 0); previousButton.FlatStyle = FlatStyle.Flat;
        previousButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226); previousButton.BackColor = Color.White; previousButton.UseVisualStyleBackColor = false;
        previousButton.ForeColor = AppTheme.Colors.TealPrimary; previousButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        firstButton.Name = "firstButton"; firstButton.Text = "1"; firstButton.Size = new Size(38, 36);
        firstButton.Margin = new Padding(4, 0, 4, 0); firstButton.FlatStyle = FlatStyle.Flat; firstButton.FlatAppearance.BorderSize = 0;
        firstButton.BackColor = AppTheme.Colors.TealPrimary; firstButton.ForeColor = Color.White; firstButton.UseVisualStyleBackColor = false;
        firstButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealHover;
        secondButton.Name = "secondButton"; secondButton.Text = "2"; secondButton.Size = new Size(38, 36);
        secondButton.Margin = new Padding(4, 0, 4, 0); secondButton.FlatStyle = FlatStyle.Flat;
        secondButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226); secondButton.BackColor = Color.White; secondButton.UseVisualStyleBackColor = false;
        secondButton.ForeColor = AppTheme.Colors.TealPrimary; secondButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        thirdButton.Name = "thirdButton"; thirdButton.Text = "3"; thirdButton.Size = new Size(38, 36);
        thirdButton.Margin = new Padding(4, 0, 4, 0); thirdButton.FlatStyle = FlatStyle.Flat;
        thirdButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226); thirdButton.BackColor = Color.White; thirdButton.UseVisualStyleBackColor = false;
        thirdButton.ForeColor = AppTheme.Colors.TealPrimary; thirdButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;
        nextButton.Name = "nextButton"; nextButton.Text = "›"; nextButton.Size = new Size(38, 36);
        nextButton.Margin = new Padding(4, 0, 4, 0); nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.FlatAppearance.BorderColor = Color.FromArgb(224, 228, 226); nextButton.BackColor = Color.White; nextButton.UseVisualStyleBackColor = false;
        nextButton.ForeColor = AppTheme.Colors.TealPrimary; nextButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealLightBg;

        AutoScaleDimensions = new SizeF(96F, 96F); AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = AppTheme.Colors.CreamBg; ForeColor = AppTheme.Colors.TextPrimary;
        Font = AppTheme.Typography.Regular(10F); Name = "SalesInvoicesPage"; Size = new Size(1180, 892);
        Controls.Add(scrollContent);
        ((ISupportInitialize)invoicesGrid).EndInit();
        paginationButtons.ResumeLayout(false); footerLayout.ResumeLayout(false); filterLayout.ResumeLayout(false); filterLayout.PerformLayout();
        invoiceLayout.ResumeLayout(false); refundedCard.ResumeLayout(false); averageCard.ResumeLayout(false);
        completedCard.ResumeLayout(false); revenueCard.ResumeLayout(false); statisticsLayout.ResumeLayout(false);
        headingLayout.ResumeLayout(false); pageLayout.ResumeLayout(false); catalogHeading.ResumeLayout(false);
        scrollContent.ResumeLayout(false); ResumeLayout(false);
    }
}
