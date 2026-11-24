#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public partial class MergeTablesPage
{
    private IContainer? components;
    private Panel contentPanel = null!, previewHost = null!, previewPanel = null!, legendBox = null!;
    private TableLayoutPanel pageLayout = null!, headerLayout = null!, bodyLayout = null!, filterLayout = null!;
    private TableLayoutPanel tablesLayout = null!, tablesHeader = null!, previewLayout = null!, summaryLayout = null!, guestsRow = null!;
    private FlowLayoutPanel tablesFlow = null!, selectedCodesFlow = null!, floorTabs = null!;
    private Label titleLabel = null!, subtitleLabel = null!, tablesTitleLabel = null!, selectedCountLabel = null!, dataStatusLabel = null!;
    private Label previewTitleLabel = null!, mainTableLabel = null!, mainTableValue = null!;
    private Label tableCountLabel = null!, tableCountValue = null!, capacityLabel = null!, capacityValue = null!;
    private Label invoiceLabel = null!, invoiceValue = null!, guestsLabel = null!, noteLabel = null!, warningLabel = null!;
    private Label freeDotLabel = null!, freeTextLabel = null!, freeCountLabel = null!;
    private Label pickDotLabel = null!, pickTextLabel = null!, pickCountLabel = null!;
    private NumericUpDown guestsInput = null!;
    private TextBox noteBox = null!;
    private Button backButton = null!, mergeButton = null!, refreshButton = null!;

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
        headerLayout = new TableLayoutPanel();
        filterLayout = new TableLayoutPanel();
        floorTabs = new FlowLayoutPanel();
        legendBox = new Panel();
        bodyLayout = new TableLayoutPanel();
        tablesLayout = new TableLayoutPanel();
        tablesHeader = new TableLayoutPanel();
        tablesFlow = new FlowLayoutPanel();
        previewHost = new Panel();
        previewPanel = new Panel();
        previewLayout = new TableLayoutPanel();
        selectedCodesFlow = new FlowLayoutPanel();
        summaryLayout = new TableLayoutPanel();
        guestsRow = new TableLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        dataStatusLabel = new Label();
        tablesTitleLabel = new Label();
        selectedCountLabel = new Label();
        previewTitleLabel = new Label();
        mainTableLabel = new Label();
        mainTableValue = new Label();
        tableCountLabel = new Label();
        tableCountValue = new Label();
        capacityLabel = new Label();
        capacityValue = new Label();
        invoiceLabel = new Label();
        invoiceValue = new Label();
        guestsLabel = new Label();
        noteLabel = new Label();
        warningLabel = new Label();
        freeDotLabel = new Label();
        freeTextLabel = new Label();
        freeCountLabel = new Label();
        pickDotLabel = new Label();
        pickTextLabel = new Label();
        pickCountLabel = new Label();
        guestsInput = new NumericUpDown();
        noteBox = new TextBox();
        backButton = new Button();
        mergeButton = new Button();
        refreshButton = new Button();
        ((ISupportInitialize)guestsInput).BeginInit();
        SuspendLayout();
        contentPanel.SuspendLayout();
        pageLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        filterLayout.SuspendLayout();
        floorTabs.SuspendLayout();
        legendBox.SuspendLayout();
        bodyLayout.SuspendLayout();
        tablesLayout.SuspendLayout();
        tablesHeader.SuspendLayout();
        previewHost.SuspendLayout();
        previewPanel.SuspendLayout();
        previewLayout.SuspendLayout();
        summaryLayout.SuspendLayout();
        guestsRow.SuspendLayout();

        // TopNavBar nằm trong MainLayoutForm. Cùng lề/màu nền với TablesPage và TransferTablePage.
        contentPanel.Name = "contentPanel";
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Padding = new Padding(42, 24, 38, 28);
        contentPanel.BackColor = AppTheme.Colors.PageCream;
        contentPanel.Controls.Add(pageLayout);
        pageLayout.Name = "pageLayout";
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.Margin = Padding.Empty;
        pageLayout.ColumnCount = 1;
        pageLayout.RowCount = 4;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.Controls.Add(headerLayout, 0, 0);
        pageLayout.Controls.Add(dataStatusLabel, 0, 1);
        pageLayout.Controls.Add(filterLayout, 0, 2);
        pageLayout.Controls.Add(bodyLayout, 0, 3);

        // Dòng trạng thái tải dữ liệu
        dataStatusLabel.Name = "dataStatusLabel";
        dataStatusLabel.Dock = DockStyle.Fill;
        dataStatusLabel.Margin = Padding.Empty;
        dataStatusLabel.ForeColor = AppTheme.Colors.InkMuted;
        dataStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        dataStatusLabel.AutoEllipsis = true;

        // Header: tiêu đề + nút Làm mới / Quay lại (giống TablesPage)
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 3;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 176F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.SetRowSpan(refreshButton, 2);
        headerLayout.Controls.Add(backButton, 2, 0);
        headerLayout.SetRowSpan(backButton, 2);
        titleLabel.Text = "Gộp bàn";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.Display(24F);
        titleLabel.ForeColor = AppTheme.Colors.InkBorder;
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.Text = "Ghép các bàn trống cho nhóm đông, tính chung 1 hóa đơn";
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Margin = Padding.Empty;
        subtitleLabel.Font = AppTheme.Typography.Regular(10.5F);
        subtitleLabel.ForeColor = AppTheme.Colors.TextMuted;
        subtitleLabel.TextAlign = ContentAlignment.TopLeft;
        refreshButton.Name = "refreshButton";
        refreshButton.Text = "Làm mới";
        refreshButton.Size = new Size(140, 52);
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.Margin = new Padding(0, 2, AppTheme.Spacing.Medium, 0);
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.Font = AppTheme.Typography.SemiBold(10.5F);
        refreshButton.BackColor = AppTheme.Colors.PageCream;
        refreshButton.ForeColor = AppTheme.Colors.InkBorder;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        refreshButton.FlatAppearance.BorderSize = 2;
        refreshButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.PaperCream;
        refreshButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TabTrack;
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += RefreshButton_Click;
        backButton.Name = "backButton";
        backButton.Text = "← Sơ đồ bàn";
        backButton.Size = new Size(160, 52);
        backButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backButton.Margin = new Padding(0, 2, 0, 0);
        backButton.AccessibleName = "Quay lại sơ đồ bàn";
        backButton.Cursor = Cursors.Hand;
        backButton.Font = AppTheme.Typography.SemiBold(10.5F);
        backButton.BackColor = AppTheme.Colors.PageCream;
        backButton.ForeColor = AppTheme.Colors.InkBorder;
        backButton.FlatStyle = FlatStyle.Flat;
        backButton.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        backButton.FlatAppearance.BorderSize = 2;
        backButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.PaperCream;
        backButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TabTrack;
        backButton.UseVisualStyleBackColor = false;
        backButton.Click += BackButton_Click;

        // Hàng lọc: tab tầng (nạp động) + chú thích, giống filterPanel của TablesPage
        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Margin = Padding.Empty;
        filterLayout.ColumnCount = 2;
        filterLayout.RowCount = 1;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344F));
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Controls.Add(floorTabs, 0, 0);
        filterLayout.Controls.Add(legendBox, 1, 0);
        floorTabs.Name = "floorTabs";
        floorTabs.Anchor = AnchorStyles.Left;
        floorTabs.AutoSize = true;
        floorTabs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        floorTabs.Margin = Padding.Empty;
        floorTabs.Padding = new Padding(6);
        floorTabs.BackColor = AppTheme.Colors.TabTrack;
        floorTabs.BorderStyle = BorderStyle.FixedSingle;
        floorTabs.FlowDirection = FlowDirection.LeftToRight;
        floorTabs.WrapContents = false;
        legendBox.Name = "legendBox";
        legendBox.Anchor = AnchorStyles.Right;
        legendBox.Size = new Size(330, 44);
        legendBox.Margin = Padding.Empty;
        legendBox.BackColor = AppTheme.Colors.PaperCream;
        legendBox.BorderStyle = BorderStyle.FixedSingle;
        var legendLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(10, 0, 10, 0),
            ColumnCount = 6,
            RowCount = 1
        };
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        legendLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        legendLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureLegend(freeDotLabel, "●", AppTheme.Colors.TealPrimary, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleCenter);
        ConfigureLegend(freeTextLabel, "Bàn trống", AppTheme.Colors.TextMuted, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleLeft);
        ConfigureLegend(freeCountLabel, "0", AppTheme.Colors.InkBorder, AppTheme.Typography.SemiBold(10.5F), ContentAlignment.MiddleLeft);
        ConfigureLegend(pickDotLabel, "●", AppTheme.Colors.InkBorder, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleCenter);
        ConfigureLegend(pickTextLabel, "Đang chọn", AppTheme.Colors.TextMuted, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleLeft);
        ConfigureLegend(pickCountLabel, "0", AppTheme.Colors.InkBorder, AppTheme.Typography.SemiBold(10.5F), ContentAlignment.MiddleLeft);
        freeCountLabel.Name = "freeCountLabel";
        pickCountLabel.Name = "pickCountLabel";
        legendLayout.Controls.Add(freeDotLabel, 0, 0);
        legendLayout.Controls.Add(freeTextLabel, 1, 0);
        legendLayout.Controls.Add(freeCountLabel, 2, 0);
        legendLayout.Controls.Add(pickDotLabel, 3, 0);
        legendLayout.Controls.Add(pickTextLabel, 4, 0);
        legendLayout.Controls.Add(pickCountLabel, 5, 0);
        legendBox.Controls.Add(legendLayout);

        // Body: lưới bàn trống (trái) + đơn gộp (phải)
        bodyLayout.Name = "bodyLayout";
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Margin = Padding.Empty;
        bodyLayout.ColumnCount = 2;
        bodyLayout.RowCount = 1;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(tablesLayout, 0, 0);
        bodyLayout.Controls.Add(previewHost, 1, 0);

        tablesLayout.Name = "tablesLayout";
        tablesLayout.Dock = DockStyle.Fill;
        tablesLayout.Margin = new Padding(0, 0, AppTheme.Spacing.XLarge, 0);
        tablesLayout.ColumnCount = 1;
        tablesLayout.RowCount = 2;
        tablesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tablesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablesLayout.Controls.Add(tablesHeader, 0, 0);
        tablesLayout.Controls.Add(tablesFlow, 0, 1);
        tablesHeader.Dock = DockStyle.Fill;
        tablesHeader.Margin = Padding.Empty;
        tablesHeader.ColumnCount = 2;
        tablesHeader.RowCount = 1;
        tablesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        tablesHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablesHeader.Controls.Add(tablesTitleLabel, 0, 0);
        tablesHeader.Controls.Add(selectedCountLabel, 1, 0);
        tablesTitleLabel.Text = "Chọn bàn trống";
        tablesTitleLabel.Dock = DockStyle.Fill;
        tablesTitleLabel.Margin = Padding.Empty;
        tablesTitleLabel.Font = AppTheme.Typography.SemiBold(13F);
        tablesTitleLabel.ForeColor = AppTheme.Colors.InkBorder;
        tablesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        selectedCountLabel.Name = "selectedCountLabel";
        selectedCountLabel.Anchor = AnchorStyles.Right;
        selectedCountLabel.Size = new Size(116, 30);
        selectedCountLabel.Margin = Padding.Empty;
        selectedCountLabel.BackColor = AppTheme.Colors.TealPrimary;
        selectedCountLabel.ForeColor = Color.White;
        selectedCountLabel.Font = AppTheme.Typography.SemiBold(10F);
        selectedCountLabel.TextAlign = ContentAlignment.MiddleCenter;
        tablesFlow.Name = "tablesFlow";
        tablesFlow.Dock = DockStyle.Fill;
        tablesFlow.Margin = Padding.Empty;
        tablesFlow.Padding = new Padding(0, AppTheme.Spacing.Small, 0, 0);
        tablesFlow.BackColor = AppTheme.Colors.PageCream;
        tablesFlow.AutoScroll = true;
        tablesFlow.WrapContents = true;
        tablesFlow.FlowDirection = FlowDirection.LeftToRight;

        // Đơn gộp (cuộn được nếu màn hình thấp)
        previewHost.Dock = DockStyle.Fill;
        previewHost.Margin = Padding.Empty;
        previewHost.AutoScroll = true;
        previewHost.BackColor = AppTheme.Colors.PageCream;
        previewHost.Controls.Add(previewPanel);
        previewPanel.Name = "previewPanel";
        previewPanel.Dock = DockStyle.Top;
        previewPanel.AutoSize = true;
        previewPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        previewPanel.Margin = Padding.Empty;
        previewPanel.Padding = new Padding(AppTheme.Spacing.Large);
        previewPanel.BackColor = AppTheme.Colors.PaperCream;
        previewPanel.BorderStyle = BorderStyle.FixedSingle;
        previewPanel.Controls.Add(previewLayout);
        previewLayout.Dock = DockStyle.Top;
        previewLayout.AutoSize = true;
        previewLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        previewLayout.Margin = Padding.Empty;
        previewLayout.ColumnCount = 1;
        previewLayout.RowCount = 7;
        previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));   // tiêu đề
        previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // chip bàn
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 152F));  // tóm tắt
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));   // số khách
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));   // nhãn ghi chú
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));   // ô ghi chú
        previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // cảnh báo + nút
        previewLayout.Controls.Add(previewTitleLabel, 0, 0);
        previewLayout.Controls.Add(selectedCodesFlow, 0, 1);
        previewLayout.Controls.Add(summaryLayout, 0, 2);
        previewLayout.Controls.Add(guestsRow, 0, 3);
        previewLayout.Controls.Add(noteLabel, 0, 4);
        previewLayout.Controls.Add(noteBox, 0, 5);
        previewLayout.Controls.Add(MakeBottom(), 0, 6);
        previewTitleLabel.Text = "Đơn gộp";
        previewTitleLabel.Dock = DockStyle.Fill;
        previewTitleLabel.Margin = Padding.Empty;
        previewTitleLabel.Font = AppTheme.Typography.Display(14F);
        previewTitleLabel.ForeColor = AppTheme.Colors.InkBorder;
        previewTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        selectedCodesFlow.Name = "selectedCodesFlow";
        selectedCodesFlow.Dock = DockStyle.Fill;
        selectedCodesFlow.AutoSize = true;
        selectedCodesFlow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        selectedCodesFlow.MinimumSize = new Size(0, 60);
        selectedCodesFlow.Margin = Padding.Empty;
        selectedCodesFlow.Padding = new Padding(AppTheme.Spacing.Small);
        selectedCodesFlow.BackColor = AppTheme.Colors.PageCream;
        selectedCodesFlow.BorderStyle = BorderStyle.FixedSingle;
        selectedCodesFlow.WrapContents = true;

        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Margin = new Padding(0, AppTheme.Spacing.Small, 0, AppTheme.Spacing.Small);
        summaryLayout.ColumnCount = 2;
        summaryLayout.RowCount = 4;
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        for (int i = 0; i < 4; i++) summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        summaryLayout.Controls.Add(mainTableLabel, 0, 0);
        summaryLayout.Controls.Add(mainTableValue, 1, 0);
        summaryLayout.Controls.Add(tableCountLabel, 0, 1);
        summaryLayout.Controls.Add(tableCountValue, 1, 1);
        summaryLayout.Controls.Add(capacityLabel, 0, 2);
        summaryLayout.Controls.Add(capacityValue, 1, 2);
        summaryLayout.Controls.Add(invoiceLabel, 0, 3);
        summaryLayout.Controls.Add(invoiceValue, 1, 3);
        ConfigureSummaryLabel(mainTableLabel, "Bàn chính");
        ConfigureSummaryValue(mainTableValue, "mainTableValue");
        ConfigureSummaryLabel(tableCountLabel, "Số bàn");
        ConfigureSummaryValue(tableCountValue, "tableCountValue");
        ConfigureSummaryLabel(capacityLabel, "Tổng chỗ ngồi");
        ConfigureSummaryValue(capacityValue, "capacityValue");
        ConfigureSummaryLabel(invoiceLabel, "Hóa đơn");
        ConfigureSummaryValue(invoiceValue, "invoiceValue");
        invoiceValue.Text = "1 hóa đơn chung";
        invoiceValue.ForeColor = AppTheme.Colors.TealPrimary;

        guestsRow.Dock = DockStyle.Fill;
        guestsRow.Margin = Padding.Empty;
        guestsRow.ColumnCount = 2;
        guestsRow.RowCount = 1;
        guestsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        guestsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        guestsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        guestsRow.Controls.Add(guestsLabel, 0, 0);
        guestsRow.Controls.Add(guestsInput, 1, 0);
        ConfigureSummaryLabel(guestsLabel, "Số khách");
        guestsLabel.Font = AppTheme.Typography.SemiBold(10.5F);
        guestsLabel.ForeColor = AppTheme.Colors.InkBorder;
        guestsInput.Name = "guestsInput";
        guestsInput.Anchor = AnchorStyles.Right;
        guestsInput.Size = new Size(110, 32);
        guestsInput.Margin = Padding.Empty;
        guestsInput.Minimum = 1;
        guestsInput.Maximum = 99;
        guestsInput.Value = 2;
        guestsInput.Font = AppTheme.Typography.SemiBold(12F);
        guestsInput.TextAlign = HorizontalAlignment.Center;
        guestsInput.BorderStyle = BorderStyle.FixedSingle;
        guestsInput.BackColor = AppTheme.Colors.SurfacePaper;
        guestsInput.ForeColor = AppTheme.Colors.InkBorder;
        guestsInput.ValueChanged += GuestsInput_ValueChanged;

        noteLabel.Text = "Ghi chú (tùy chọn)";
        noteLabel.Dock = DockStyle.Fill;
        noteLabel.Margin = Padding.Empty;
        noteLabel.ForeColor = AppTheme.Colors.InkMuted;
        noteLabel.TextAlign = ContentAlignment.BottomLeft;
        noteBox.Name = "noteBox";
        noteBox.Dock = DockStyle.Fill;
        noteBox.Margin = new Padding(0, AppTheme.Spacing.XSmall, 0, 0);
        noteBox.Multiline = true;
        noteBox.MaxLength = 200;
        noteBox.ScrollBars = ScrollBars.Vertical;
        noteBox.BorderStyle = BorderStyle.FixedSingle;
        noteBox.BackColor = AppTheme.Colors.SurfacePaper;
        noteBox.ForeColor = AppTheme.Colors.InkBorder;

        warningLabel.Name = "warningLabel";
        warningLabel.Dock = DockStyle.Top;
        warningLabel.AutoSize = true;
        warningLabel.MaximumSize = new Size(0, 0);
        warningLabel.Margin = Padding.Empty;
        warningLabel.Padding = new Padding(0, AppTheme.Spacing.Small, 0, 0);
        warningLabel.Font = AppTheme.Typography.SemiBold(10F);
        warningLabel.ForeColor = AppTheme.Colors.RedAccent;
        mergeButton.Name = "mergeButton";
        mergeButton.Dock = DockStyle.Top;
        mergeButton.Height = 56;
        mergeButton.Cursor = Cursors.Hand;
        mergeButton.Font = AppTheme.Typography.SemiBold(11.5F);
        mergeButton.BackColor = AppTheme.Colors.TealPrimary;
        mergeButton.ForeColor = Color.White;
        mergeButton.FlatStyle = FlatStyle.Flat;
        mergeButton.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        mergeButton.FlatAppearance.BorderSize = 2;
        mergeButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealHover;
        mergeButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TealPressed;
        mergeButton.UseVisualStyleBackColor = false;
        mergeButton.Click += MergeButton_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = AppTheme.Typography.Regular(10.5F);
        ForeColor = AppTheme.Colors.TextPrimary;
        BackColor = AppTheme.Colors.PageCream;
        Name = "MergeTablesPage";
        Size = new Size(1450, 884);
        Dock = DockStyle.Fill;
        Controls.Add(contentPanel);
        guestsRow.ResumeLayout(false);
        summaryLayout.ResumeLayout(false);
        previewLayout.ResumeLayout(false);
        previewLayout.PerformLayout();
        previewPanel.ResumeLayout(false);
        previewPanel.PerformLayout();
        previewHost.ResumeLayout(false);
        previewHost.PerformLayout();
        tablesHeader.ResumeLayout(false);
        tablesLayout.ResumeLayout(false);
        bodyLayout.ResumeLayout(false);
        legendBox.ResumeLayout(false);
        legendBox.PerformLayout();
        floorTabs.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        filterLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        ((ISupportInitialize)guestsInput).EndInit();
        ResumeLayout(false);
    }

    // Ô cuối của đơn gộp: dòng cảnh báo sức chứa + nút gộp.
    private Panel MakeBottom()
    {
        var bottom = new Panel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = Padding.Empty };
        var gap = new Panel { Dock = DockStyle.Top, Height = AppTheme.Spacing.MediumLarge };
        bottom.Controls.Add(mergeButton);
        bottom.Controls.Add(gap);
        bottom.Controls.Add(warningLabel);
        return bottom;
    }

    private static void ConfigureLegend(Label label, string text, Color color, Font font, ContentAlignment align)
    {
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.Margin = new Padding(2, 0, 4, 0);
        label.Text = text;
        label.ForeColor = color;
        label.Font = font;
        label.TextAlign = align;
    }

    private static void ConfigureSummaryLabel(Label label, string text)
    {
        label.Text = text;
        label.Dock = DockStyle.Fill;
        label.Margin = Padding.Empty;
        label.ForeColor = AppTheme.Colors.InkMuted;
        label.TextAlign = ContentAlignment.MiddleLeft;
    }

    private static void ConfigureSummaryValue(Label label, string name)
    {
        label.Name = name;
        label.Dock = DockStyle.Fill;
        label.Margin = Padding.Empty;
        label.Font = AppTheme.Typography.SemiBold(10.5F);
        label.ForeColor = AppTheme.Colors.InkBorder;
        label.TextAlign = ContentAlignment.MiddleRight;
    }
    #endregion
}
