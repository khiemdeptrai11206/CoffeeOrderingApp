#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static CoffeeOrderingApp.Utils.AppTheme;

namespace CoffeeOrderingApp.Views.POS;

public sealed partial class CheckoutPage
{
    private IContainer? components;
    private Button _backButton = null!;
    private Button _finishButton = null!;
    private Button[] _methodButtons = null!;
    private Label _checkoutTitle = null!;
    private Label _orderCode = null!;
    private Label _orderTables = null!;
    private Label _orderSelectedMethod = null!;
    private Label _orderItems = null!;
    private Label _orderSubtotal = null!;
    private Label _orderTotal = null!;
    private Panel _paymentNotePanel = null!;
    private Label _paymentNoteTitle = null!;
    private Label _paymentNote = null!;
    private DataGridView _itemsGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        SuspendLayout();

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Colors.CreamBg;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        Font = Typography.Regular(10F);
        ForeColor = Colors.TextPrimary;
        Name = "CheckoutPage";
        Size = new Size(1280, 760);

        BuildLayout();

        ResumeLayout(true);
    }

    private void BuildLayout()
    {
        var checkoutPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Colors.CreamBg,
            Padding = new Padding(28, 16, 28, 24)
        };

        var tblRoot = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 620,
            MinimumSize = new Size(880, 580),
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        tblRoot.Controls.Add(BuildPageHeader(), 0, 0);

        var tblBody = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));
        tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var paymentCard = BuildPaymentCard();
        var summaryCard = BuildSummaryCard();

        tblBody.Controls.Add(paymentCard, 0, 0);
        tblBody.Controls.Add(summaryCard, 1, 0);

        tblRoot.Controls.Add(tblBody, 0, 1);
        checkoutPanel.Controls.Add(tblRoot);
        Controls.Add(checkoutPanel);
    }

    private Panel BuildPageHeader()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        _backButton = new Button
        {
            Text = "\u2190",
            AccessibleName = "Quay lại đơn của tôi",
            Font = Typography.SemiBold(13F),
            ForeColor = Colors.InkBorder,
            BackColor = Colors.SurfacePaper,
            Size = new Size(44, 44),
            Location = new Point(0, 12),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _backButton.FlatAppearance.BorderColor = Colors.InkBorder;
        _backButton.FlatAppearance.BorderSize = 2;
        _backButton.FlatAppearance.MouseOverBackColor = Colors.ChoiceHoverBg;

        _checkoutTitle = new Label
        {
            Text = "Thanh toán",
            UseMnemonic = false,
            Font = Typography.Display(23F),
            ForeColor = Colors.InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 4)
        };

        var lblSub = new Label
        {
            Text = "Chọn phương thức thanh toán để hoàn tất đơn hàng của bạn",
            UseMnemonic = false,
            Font = Typography.Regular(10F),
            ForeColor = Colors.TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(65, 48)
        };

        pnl.Controls.AddRange(new Control[] { _backButton, _checkoutTitle, lblSub });
        return pnl;
    }

    private Panel BuildPaymentCard()
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 18, 0),
            Padding = new Padding(26, 22, 26, 22)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = Colors.SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));  // 0: Tiêu đề Phương thức thanh toán
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));  // 1: Mô tả phụ
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));  // 2: Lựa chọn 1 - Tiền mặt
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));  // 3: Lựa chọn 2 - Thẻ
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));  // 4: Lựa chọn 3 - Chuyển khoản
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // 5: Khung hướng dẫn theo phương thức

        layout.Controls.Add(CheckoutLabel("Phương thức thanh toán", Typography.Display(15F)), 0, 0);

        var subLabel = CheckoutLabel(
            "Vui lòng chọn một trong các hình thức thanh toán bên dưới:",
            Typography.Regular(10F),
            muted: true);
        layout.Controls.Add(subLabel, 0, 1);

        _methodButtons =
        [
            CreateMethodOptionButton(),
            CreateMethodOptionButton(),
            CreateMethodOptionButton()
        ];

        layout.Controls.Add(_methodButtons[0], 0, 2);
        layout.Controls.Add(_methodButtons[1], 0, 3);
        layout.Controls.Add(_methodButtons[2], 0, 4);

        var noteContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 12, 0, 0),
            Margin = Padding.Empty
        };

        _paymentNotePanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Colors.TipBackground,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(16, 12, 16, 12)
        };

        var noteLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty
        };
        noteLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        noteLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        noteLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _paymentNoteTitle = CheckoutLabel("Hướng dẫn thanh toán", Typography.SemiBold(10F));
        _paymentNoteTitle.ForeColor = Colors.InkBorder;

        _paymentNote = CheckoutLabel("", Typography.Regular(9.5F));
        _paymentNote.ForeColor = Colors.TipText;

        noteLayout.Controls.Add(_paymentNoteTitle, 0, 0);
        noteLayout.Controls.Add(_paymentNote, 0, 1);
        _paymentNotePanel.Controls.Add(noteLayout);

        noteContainer.Controls.Add(_paymentNotePanel);
        layout.Controls.Add(noteContainer, 0, 5);

        card.Controls.Add(layout);
        return card;
    }

    private Panel BuildSummaryCard()
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = Padding.Empty,
            Padding = new Padding(22, 18, 22, 20)
        };

        var summary = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 11,
            BackColor = Colors.SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // 0: Tiêu đề
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 1: Đơn hàng
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 2: Bàn phục vụ
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 3: Hình thức trả
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 4: Tạm tính (Số món)
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F)); // 5: Đường kẻ trên danh sách món
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // 6: Nhãn Chi tiết món
        summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 7: Danh sách món (DataGridView)
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F)); // 8: Đường kẻ trên tổng tiền
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F)); // 9: Khách cần trả
        summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // 10: Nút Hoàn tất thanh toán

        summary.Controls.Add(CheckoutLabel("Thông tin thanh toán", Typography.Display(14.5F)), 0, 0);

        _orderCode = AddSummaryLine(summary, 1, CheckoutLabel("Đơn hàng", Typography.Regular(10F), muted: true));
        _orderTables = AddSummaryLine(summary, 2, CheckoutLabel("Bàn phục vụ", Typography.Regular(10F), muted: true));
        _orderSelectedMethod = AddSummaryLine(summary, 3, CheckoutLabel("Hình thức", Typography.Regular(10F), muted: true));
        _orderItems = CheckoutLabel("Tạm tính", Typography.Regular(10F), muted: true);
        _orderSubtotal = AddSummaryLine(summary, 4, _orderItems);

        summary.Controls.Add(BuildHorizontalDivider(topPadding: 6), 0, 5);

        var itemsCaption = CheckoutLabel("Chi tiết món trong đơn", Typography.SemiBold(9.5F), muted: true);
        summary.Controls.Add(itemsCaption, 0, 6);

        _itemsGrid = BuildItemsGrid();
        summary.Controls.Add(_itemsGrid, 0, 7);

        summary.Controls.Add(BuildHorizontalDivider(topPadding: 8), 0, 8);

        _orderTotal = AddSummaryLine(
            summary,
            9,
            CheckoutLabel("Tổng thanh toán", Typography.SemiBold(11F)),
            isTotal: true);

        _finishButton = new Button
        {
            Text = "\u2713   Hoàn tất thanh toán",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Colors.TealPrimary,
            ForeColor = Color.White,
            Font = Typography.SemiBold(10.5F),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _finishButton.FlatAppearance.BorderColor = Colors.InkBorder;
        _finishButton.FlatAppearance.BorderSize = 2;
        _finishButton.FlatAppearance.MouseOverBackColor = Colors.TealHover;
        _finishButton.FlatAppearance.MouseDownBackColor = Colors.TealPressed;
        summary.Controls.Add(_finishButton, 0, 10);

        card.Controls.Add(summary);
        return card;
    }

    private static Button CreateMethodOptionButton()
    {
        var button = new Button
        {
            UseMnemonic = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 6),
            Padding = new Padding(16, 0, 16, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Colors.SurfacePaper,
            ForeColor = Colors.TextPrimary,
            Font = Typography.SemiBold(10.5F),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = Colors.InkBorder;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    private static DataGridView BuildItemsGrid()
    {
        var grid = new DataGridView
        {
            Name = "_itemsGrid",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 2),
            BackgroundColor = Colors.SurfacePaper,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Colors.Border,
            ColumnHeadersVisible = false,
            RowHeadersVisible = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AllowUserToResizeColumns = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            ScrollBars = ScrollBars.Vertical,
            TabStop = false
        };
        grid.RowTemplate.Height = 32;

        var bodyStyle = new DataGridViewCellStyle
        {
            BackColor = Colors.SurfacePaper,
            ForeColor = Colors.TextPrimary,
            Font = Typography.Regular(9.5F),
            Padding = new Padding(2, 0, 4, 0),
            SelectionBackColor = Colors.SurfacePaper,
            SelectionForeColor = Colors.TextPrimary
        };
        var priceStyle = new DataGridViewCellStyle(bodyStyle)
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Font = Typography.SemiBold(9.5F)
        };

        grid.DefaultCellStyle = bodyStyle;

        var colName = new DataGridViewTextBoxColumn
        {
            Name = "colItemName",
            FillWeight = 66F,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        var colTotal = new DataGridViewTextBoxColumn
        {
            Name = "colItemTotal",
            FillWeight = 34F,
            MinimumWidth = 100,
            DefaultCellStyle = priceStyle,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        grid.Columns.AddRange(colName, colTotal);
        return grid;
    }

    private static Panel BuildHorizontalDivider(int topPadding)
    {
        var wrap = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(0, topPadding, 0, 0)
        };
        wrap.Controls.Add(new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = Colors.Border
        });
        return wrap;
    }

    private static Label AddSummaryLine(TableLayoutPanel summary, int index, Label caption, bool isTotal = false)
    {
        var line = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        line.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, isTotal ? 38F : 42F));
        line.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, isTotal ? 62F : 58F));
        line.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        line.Controls.Add(caption, 0, 0);
        var value = CheckoutLabel("", Typography.SemiBold(isTotal ? 18F : 10.5F), right: true);
        if (isTotal) value.ForeColor = Colors.TealPrimary;
        line.Controls.Add(value, 1, 0);
        summary.Controls.Add(line, 0, index);
        return value;
    }

    private static Label CheckoutLabel(string text, Font? font = null, bool right = false, bool muted = false) => new()
    {
        Text = text,
        UseMnemonic = false,
        Dock = DockStyle.Fill,
        Margin = Padding.Empty,
        AutoEllipsis = true,
        ForeColor = muted ? Colors.TextMuted : Colors.TextPrimary,
        TextAlign = right ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
        Font = font ?? Typography.Regular(10F)
    };
}
