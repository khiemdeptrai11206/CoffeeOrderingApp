#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public partial class TransferTablePage
{
    private IContainer? components;
    private Panel contentPanel = null!, transferCard = null!, legendBox = null!;
    private Panel sourceTile = null!, sourceTileInner = null!, destinationTile = null!, destinationTileInner = null!;
    private TableLayoutPanel pageLayout = null!, headerLayout = null!, transferLayout = null!, bodyLayout = null!, actionsLayout = null!;
    private TableLayoutPanel sourceSide = null!, destinationSide = null!;
    private TableLayoutPanel sourceColumnLayout = null!, sourceColumnHeader = null!;
    private TableLayoutPanel destColumnLayout = null!, destColumnHeader = null!, filterLayout = null!;
    private FlowLayoutPanel sourceTablesFlow = null!, floorTabs = null!, tableChoices = null!;
    private Label titleLabel = null!, subtitleLabel = null!, dataStatusLabel = null!, arrowLabel = null!, hintLabel = null!;
    private Label sourceCaptionLabel = null!, sourceCodeLabel = null!, sourceInfoLabel = null!;
    private Label destinationCaptionLabel = null!, destinationCodeLabel = null!, destinationInfoLabel = null!;
    private Label sourceSectionTitle = null!, sourceCountBadge = null!, destSectionTitle = null!;
    private Label freeDotLabel = null!, freeTextLabel = null!, freeCountLabel = null!;
    private Label pickDotLabel = null!, pickTextLabel = null!, pickCodeLabel = null!;
    private Button refreshButton = null!, backButton = null!, cancelButton = null!, confirmButton = null!;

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
        dataStatusLabel = new Label();
        transferCard = new Panel();
        transferLayout = new TableLayoutPanel();
        sourceSide = new TableLayoutPanel();
        destinationSide = new TableLayoutPanel();
        sourceTile = new Panel();
        sourceTileInner = new Panel();
        destinationTile = new Panel();
        destinationTileInner = new Panel();
        bodyLayout = new TableLayoutPanel();
        sourceColumnLayout = new TableLayoutPanel();
        sourceColumnHeader = new TableLayoutPanel();
        sourceTablesFlow = new FlowLayoutPanel();
        destColumnLayout = new TableLayoutPanel();
        destColumnHeader = new TableLayoutPanel();
        filterLayout = new TableLayoutPanel();
        floorTabs = new FlowLayoutPanel();
        legendBox = new Panel();
        tableChoices = new FlowLayoutPanel();
        actionsLayout = new TableLayoutPanel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        arrowLabel = new Label();
        hintLabel = new Label();
        sourceCaptionLabel = new Label();
        sourceCodeLabel = new Label();
        sourceInfoLabel = new Label();
        destinationCaptionLabel = new Label();
        destinationCodeLabel = new Label();
        destinationInfoLabel = new Label();
        sourceSectionTitle = new Label();
        sourceCountBadge = new Label();
        destSectionTitle = new Label();
        freeDotLabel = new Label();
        freeTextLabel = new Label();
        freeCountLabel = new Label();
        pickDotLabel = new Label();
        pickTextLabel = new Label();
        pickCodeLabel = new Label();
        refreshButton = new Button();
        backButton = new Button();
        cancelButton = new Button();
        confirmButton = new Button();
        SuspendLayout();
        contentPanel.SuspendLayout();
        pageLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        transferCard.SuspendLayout();
        transferLayout.SuspendLayout();
        sourceSide.SuspendLayout();
        destinationSide.SuspendLayout();
        sourceTile.SuspendLayout();
        sourceTileInner.SuspendLayout();
        destinationTile.SuspendLayout();
        destinationTileInner.SuspendLayout();
        bodyLayout.SuspendLayout();
        sourceColumnLayout.SuspendLayout();
        sourceColumnHeader.SuspendLayout();
        destColumnLayout.SuspendLayout();
        destColumnHeader.SuspendLayout();
        filterLayout.SuspendLayout();
        floorTabs.SuspendLayout();
        legendBox.SuspendLayout();
        actionsLayout.SuspendLayout();

        // MainLayoutForm giữ TopNavBar; trang chỉ chứa 1 contentPanel nằm dưới TopNavBar.
        contentPanel.Name = "contentPanel";
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Padding = new Padding(42, 24, 38, 28);
        contentPanel.BackColor = AppTheme.Colors.PageCream;
        contentPanel.Controls.Add(pageLayout);

        pageLayout.Name = "pageLayout";
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.Margin = Padding.Empty;
        pageLayout.BackColor = AppTheme.Colors.PageCream;
        pageLayout.ColumnCount = 1;
        pageLayout.RowCount = 5;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        pageLayout.Controls.Add(headerLayout, 0, 0);
        pageLayout.Controls.Add(dataStatusLabel, 0, 1);
        pageLayout.Controls.Add(transferCard, 0, 2);
        pageLayout.Controls.Add(bodyLayout, 0, 3);
        pageLayout.Controls.Add(actionsLayout, 0, 4);

        // Header: tiêu đề + nút Làm mới / Quay lại
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 3;
        headerLayout.RowCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 176F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(subtitleLabel, 0, 1);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.SetRowSpan(refreshButton, 2);
        headerLayout.Controls.Add(backButton, 2, 0);
        headerLayout.SetRowSpan(backButton, 2);
        titleLabel.Text = "Chuyển bàn";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = AppTheme.Typography.Display(24F);
        titleLabel.ForeColor = AppTheme.Colors.InkBorder;
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.Text = "Chọn bàn đang phục vụ của bạn và chọn bàn trống mới muốn chuyển sang";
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
        backButton.Text = "← Quay lại";
        backButton.Size = new Size(160, 52);
        backButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        backButton.Margin = new Padding(0, 2, 0, 0);
        backButton.AccessibleName = "Quay lại";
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

        dataStatusLabel.Name = "dataStatusLabel";
        dataStatusLabel.Dock = DockStyle.Fill;
        dataStatusLabel.Margin = Padding.Empty;
        dataStatusLabel.ForeColor = AppTheme.Colors.InkMuted;
        dataStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        dataStatusLabel.AutoEllipsis = true;

        // Thẻ tóm tắt chuyển bàn: BÀN HIỆN TẠI (đỏ) → CHUYỂN ĐẾN (teal)
        transferCard.Name = "transferCard";
        transferCard.Dock = DockStyle.Fill;
        transferCard.Margin = new Padding(0, 4, 0, AppTheme.Spacing.Medium);
        transferCard.Padding = new Padding(AppTheme.Spacing.Large, AppTheme.Spacing.Small, AppTheme.Spacing.Large, AppTheme.Spacing.Small);
        transferCard.BackColor = AppTheme.Colors.PaperCream;
        transferCard.BorderStyle = BorderStyle.FixedSingle;
        transferCard.Controls.Add(transferLayout);
        transferLayout.Dock = DockStyle.Fill;
        transferLayout.Margin = Padding.Empty;
        transferLayout.ColumnCount = 3;
        transferLayout.RowCount = 1;
        transferLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        transferLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        transferLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        transferLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        transferLayout.Controls.Add(sourceSide, 0, 0);
        transferLayout.Controls.Add(arrowLabel, 1, 0);
        transferLayout.Controls.Add(destinationSide, 2, 0);
        arrowLabel.Text = "→";
        arrowLabel.Dock = DockStyle.Fill;
        arrowLabel.Margin = new Padding(0, 22, 0, 0);
        arrowLabel.Font = AppTheme.Typography.Display(28F);
        arrowLabel.ForeColor = AppTheme.Colors.InkBorder;
        arrowLabel.TextAlign = ContentAlignment.MiddleCenter;

        ConfigureSide(sourceSide, sourceCaptionLabel, sourceTile, "BÀN HIỆN TẠI CỦA BẠN");
        ConfigureTile(sourceTile, sourceTileInner, sourceCodeLabel, sourceInfoLabel, "sourceCodeLabel", "sourceInfoLabel", AppTheme.Colors.RedAccent);
        ConfigureSide(destinationSide, destinationCaptionLabel, destinationTile, "BÀN TRỐNG CHUYỂN ĐẾN");
        ConfigureTile(destinationTile, destinationTileInner, destinationCodeLabel, destinationInfoLabel, "destinationCodeLabel", "destinationInfoLabel", AppTheme.Colors.TealPrimary);

        // Body 2 cột: Cột trái = bàn đang phục vụ của bạn; Cột phải = bàn trống muốn chuyển đến
        bodyLayout.Name = "bodyLayout";
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Margin = Padding.Empty;
        bodyLayout.ColumnCount = 2;
        bodyLayout.RowCount = 1;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(sourceColumnLayout, 0, 0);
        bodyLayout.Controls.Add(destColumnLayout, 1, 0);

        // Cột trái: 1. Bàn đang phục vụ của bạn
        sourceColumnLayout.Dock = DockStyle.Fill;
        sourceColumnLayout.Margin = new Padding(0, 0, AppTheme.Spacing.Large, 0);
        sourceColumnLayout.Padding = new Padding(AppTheme.Spacing.Medium);
        sourceColumnLayout.BackColor = AppTheme.Colors.PaperCream;
        sourceColumnLayout.BorderStyle = BorderStyle.FixedSingle;
        sourceColumnLayout.ColumnCount = 1;
        sourceColumnLayout.RowCount = 2;
        sourceColumnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sourceColumnLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        sourceColumnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sourceColumnLayout.Controls.Add(sourceColumnHeader, 0, 0);
        sourceColumnLayout.Controls.Add(sourceTablesFlow, 0, 1);

        sourceColumnHeader.Dock = DockStyle.Fill;
        sourceColumnHeader.Margin = Padding.Empty;
        sourceColumnHeader.ColumnCount = 2;
        sourceColumnHeader.RowCount = 1;
        sourceColumnHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sourceColumnHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        sourceColumnHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sourceColumnHeader.Controls.Add(sourceSectionTitle, 0, 0);
        sourceColumnHeader.Controls.Add(sourceCountBadge, 1, 0);
        sourceSectionTitle.Text = "1. Bàn đang phục vụ của bạn";
        sourceSectionTitle.Dock = DockStyle.Fill;
        sourceSectionTitle.Margin = Padding.Empty;
        sourceSectionTitle.Font = AppTheme.Typography.SemiBold(12F);
        sourceSectionTitle.ForeColor = AppTheme.Colors.InkBorder;
        sourceSectionTitle.TextAlign = ContentAlignment.MiddleLeft;
        sourceCountBadge.Name = "sourceCountBadge";
        sourceCountBadge.Anchor = AnchorStyles.Right;
        sourceCountBadge.Size = new Size(100, 28);
        sourceCountBadge.Margin = Padding.Empty;
        sourceCountBadge.BackColor = AppTheme.Colors.RedAccent;
        sourceCountBadge.ForeColor = Color.White;
        sourceCountBadge.Font = AppTheme.Typography.SemiBold(9.5F);
        sourceCountBadge.TextAlign = ContentAlignment.MiddleCenter;

        sourceTablesFlow.Name = "sourceTablesFlow";
        sourceTablesFlow.Dock = DockStyle.Fill;
        sourceTablesFlow.Margin = Padding.Empty;
        sourceTablesFlow.Padding = new Padding(0, AppTheme.Spacing.Small, 0, 0);
        sourceTablesFlow.BackColor = AppTheme.Colors.PaperCream;
        sourceTablesFlow.AutoScroll = true;
        sourceTablesFlow.FlowDirection = FlowDirection.LeftToRight;
        sourceTablesFlow.WrapContents = true;

        // Cột phải: 2. Chọn bàn trống muốn chuyển đến
        destColumnLayout.Dock = DockStyle.Fill;
        destColumnLayout.Margin = Padding.Empty;
        destColumnLayout.Padding = new Padding(AppTheme.Spacing.Medium);
        destColumnLayout.BackColor = AppTheme.Colors.PaperCream;
        destColumnLayout.BorderStyle = BorderStyle.FixedSingle;
        destColumnLayout.ColumnCount = 1;
        destColumnLayout.RowCount = 3;
        destColumnLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        destColumnLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        destColumnLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        destColumnLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        destColumnLayout.Controls.Add(destColumnHeader, 0, 0);
        destColumnLayout.Controls.Add(filterLayout, 0, 1);
        destColumnLayout.Controls.Add(tableChoices, 0, 2);

        destColumnHeader.Dock = DockStyle.Fill;
        destColumnHeader.Margin = Padding.Empty;
        destColumnHeader.ColumnCount = 1;
        destColumnHeader.RowCount = 1;
        destColumnHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        destColumnHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        destColumnHeader.Controls.Add(destSectionTitle, 0, 0);
        destSectionTitle.Text = "2. Chọn bàn trống mới muốn chuyển đến";
        destSectionTitle.Dock = DockStyle.Fill;
        destSectionTitle.Margin = Padding.Empty;
        destSectionTitle.Font = AppTheme.Typography.SemiBold(12F);
        destSectionTitle.ForeColor = AppTheme.Colors.InkBorder;
        destSectionTitle.TextAlign = ContentAlignment.MiddleLeft;

        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Margin = Padding.Empty;
        filterLayout.ColumnCount = 2;
        filterLayout.RowCount = 1;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 336F));
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Controls.Add(floorTabs, 0, 0);
        filterLayout.Controls.Add(legendBox, 1, 0);
        floorTabs.Name = "floorTabs";
        floorTabs.Anchor = AnchorStyles.Left;
        floorTabs.AutoSize = true;
        floorTabs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        floorTabs.Margin = Padding.Empty;
        floorTabs.Padding = new Padding(5);
        floorTabs.BackColor = AppTheme.Colors.TabTrack;
        floorTabs.BorderStyle = BorderStyle.FixedSingle;
        floorTabs.FlowDirection = FlowDirection.LeftToRight;
        floorTabs.WrapContents = false;

        legendBox.Name = "legendBox";
        legendBox.Anchor = AnchorStyles.Right;
        legendBox.Size = new Size(330, 44);
        legendBox.Margin = Padding.Empty;
        legendBox.BackColor = AppTheme.Colors.PageCream;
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
        ConfigureLegendCell(freeDotLabel, "●", AppTheme.Colors.TealPrimary, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleCenter);
        ConfigureLegendCell(freeTextLabel, "Bàn trống", AppTheme.Colors.TextMuted, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleLeft);
        ConfigureLegendCell(freeCountLabel, "0", AppTheme.Colors.InkBorder, AppTheme.Typography.SemiBold(10.5F), ContentAlignment.MiddleLeft);
        ConfigureLegendCell(pickDotLabel, "●", AppTheme.Colors.InkBorder, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleCenter);
        ConfigureLegendCell(pickTextLabel, "Chuyển đến", AppTheme.Colors.TextMuted, AppTheme.Typography.Regular(10F), ContentAlignment.MiddleLeft);
        ConfigureLegendCell(pickCodeLabel, "—", AppTheme.Colors.InkBorder, AppTheme.Typography.SemiBold(10.5F), ContentAlignment.MiddleLeft);
        freeCountLabel.Name = "freeCountLabel";
        pickCodeLabel.Name = "pickCodeLabel";
        legendLayout.Controls.Add(freeDotLabel, 0, 0);
        legendLayout.Controls.Add(freeTextLabel, 1, 0);
        legendLayout.Controls.Add(freeCountLabel, 2, 0);
        legendLayout.Controls.Add(pickDotLabel, 3, 0);
        legendLayout.Controls.Add(pickTextLabel, 4, 0);
        legendLayout.Controls.Add(pickCodeLabel, 5, 0);
        legendBox.Controls.Add(legendLayout);

        tableChoices.Name = "tableChoices";
        tableChoices.Dock = DockStyle.Fill;
        tableChoices.Margin = Padding.Empty;
        tableChoices.Padding = new Padding(0, AppTheme.Spacing.Small, 0, 0);
        tableChoices.BackColor = AppTheme.Colors.PaperCream;
        tableChoices.AutoScroll = true;
        tableChoices.FlowDirection = FlowDirection.LeftToRight;
        tableChoices.WrapContents = true;

        // Thanh hành động dưới cùng
        actionsLayout.Name = "actionsLayout";
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Margin = Padding.Empty;
        actionsLayout.ColumnCount = 3;
        actionsLayout.RowCount = 1;
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 336F));
        actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsLayout.Controls.Add(hintLabel, 0, 0);
        actionsLayout.Controls.Add(cancelButton, 1, 0);
        actionsLayout.Controls.Add(confirmButton, 2, 0);
        hintLabel.Name = "hintLabel";
        hintLabel.Dock = DockStyle.Fill;
        hintLabel.Margin = new Padding(0, 0, AppTheme.Spacing.MediumLarge, 0);
        hintLabel.Font = AppTheme.Typography.Regular(10.5F);
        hintLabel.ForeColor = AppTheme.Colors.InkMuted;
        hintLabel.TextAlign = ContentAlignment.MiddleLeft;
        hintLabel.AutoEllipsis = true;
        cancelButton.Name = "cancelButton";
        cancelButton.Text = "Hủy";
        cancelButton.Dock = DockStyle.Fill;
        cancelButton.Margin = new Padding(0, 12, 0, 12);
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.Font = AppTheme.Typography.SemiBold(10.5F);
        cancelButton.BackColor = AppTheme.Colors.PageCream;
        cancelButton.ForeColor = AppTheme.Colors.InkBorder;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        cancelButton.FlatAppearance.BorderSize = 2;
        cancelButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.PaperCream;
        cancelButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TabTrack;
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += BackButton_Click;
        confirmButton.Name = "confirmButton";
        confirmButton.Dock = DockStyle.Fill;
        confirmButton.Margin = new Padding(AppTheme.Spacing.Medium, 12, 0, 12);
        confirmButton.Cursor = Cursors.Hand;
        confirmButton.Font = AppTheme.Typography.SemiBold(10.5F);
        confirmButton.BackColor = AppTheme.Colors.TealPrimary;
        confirmButton.ForeColor = Color.White;
        confirmButton.FlatStyle = FlatStyle.Flat;
        confirmButton.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        confirmButton.FlatAppearance.BorderSize = 2;
        confirmButton.FlatAppearance.MouseOverBackColor = AppTheme.Colors.TealHover;
        confirmButton.FlatAppearance.MouseDownBackColor = AppTheme.Colors.TealPressed;
        confirmButton.UseVisualStyleBackColor = false;
        confirmButton.Click += ConfirmButton_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = AppTheme.Typography.Regular(10.5F);
        ForeColor = AppTheme.Colors.TextPrimary;
        BackColor = AppTheme.Colors.PageCream;
        Name = "TransferTablePage";
        Size = new Size(1450, 884);
        Dock = DockStyle.Fill;
        Controls.Add(contentPanel);
        actionsLayout.ResumeLayout(false);
        legendBox.ResumeLayout(false);
        legendBox.PerformLayout();
        floorTabs.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        filterLayout.PerformLayout();
        destColumnHeader.ResumeLayout(false);
        destColumnLayout.ResumeLayout(false);
        sourceColumnHeader.ResumeLayout(false);
        sourceColumnLayout.ResumeLayout(false);
        bodyLayout.ResumeLayout(false);
        destinationTileInner.ResumeLayout(false);
        destinationTileInner.PerformLayout();
        destinationTile.ResumeLayout(false);
        destinationTile.PerformLayout();
        sourceTileInner.ResumeLayout(false);
        sourceTileInner.PerformLayout();
        sourceTile.ResumeLayout(false);
        sourceTile.PerformLayout();
        destinationSide.ResumeLayout(false);
        sourceSide.ResumeLayout(false);
        transferLayout.ResumeLayout(false);
        transferCard.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureSide(TableLayoutPanel side, Label caption, Panel tile, string text)
    {
        side.Dock = DockStyle.Fill;
        side.Margin = Padding.Empty;
        side.ColumnCount = 1;
        side.RowCount = 2;
        side.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        side.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        side.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        side.Controls.Add(caption, 0, 0);
        side.Controls.Add(tile, 0, 1);
        caption.Text = text;
        caption.Dock = DockStyle.Fill;
        caption.Margin = Padding.Empty;
        caption.Font = AppTheme.Typography.SemiBold(9F);
        caption.ForeColor = AppTheme.Colors.InkMuted;
        caption.TextAlign = ContentAlignment.BottomCenter;
    }

    private static void ConfigureTile(Panel outer, Panel inner, Label code, Label info, string codeName, string infoName, Color fill)
    {
        outer.Anchor = AnchorStyles.None;
        outer.Size = new Size(320, 88);
        outer.Margin = new Padding(0, 4, 0, 0);
        outer.Padding = new Padding(3);
        outer.BackColor = AppTheme.Colors.InkBorder;

        inner.Size = new Size(314, 82);
        inner.Dock = DockStyle.Fill;
        inner.BackColor = fill;
        inner.Padding = Padding.Empty;
        outer.Controls.Add(inner);

        code.Name = codeName;
        code.AutoSize = false;
        code.Dock = DockStyle.Fill;
        code.Margin = Padding.Empty;
        code.Font = AppTheme.Typography.Display(22F);
        code.ForeColor = Color.White;
        code.TextAlign = ContentAlignment.MiddleCenter;
        inner.Controls.Add(code);

        info.Name = infoName;
        info.Visible = false;
    }

    private static void ConfigureLegendCell(Label label, string text, Color color, Font font, ContentAlignment align)
    {
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.Margin = new Padding(2, 0, 4, 0);
        label.Text = text;
        label.ForeColor = color;
        label.Font = font;
        label.TextAlign = align;
    }
    #endregion
}
