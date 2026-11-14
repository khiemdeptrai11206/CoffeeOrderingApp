#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using static CoffeeOrderingApp.Utils.AppTheme.Colors;

namespace CoffeeOrderingApp.Views.POS;

partial class ConfirmOrderPage
{
    private IContainer? components = null;

    private Button _btnBack = null!;
    private Button _btnSaveAndSend = null!;
    private Button _btnBackToEdit = null!;
    private LinkLabel _lnkAddMore = null!;
    private FlowLayoutPanel _flpItems = null!;

    // Cac nhan hien thi du lieu dong
    private Label _lblItemCount = null!;
    private Label _lblTableValue = null!;
    private Label _lblGuestValue = null!;
    private Label _lblStaffValue = null!;
    private Label _lblTimeValue = null!;
    private Label _lblTotalValue = null!;

    private readonly List<Font> _ownedFonts = new();
    private static readonly Color DeleteSoftBg = Color.FromArgb(248, 218, 212);

    private void InitializeComponent()
    {
        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = CreamBg;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        Name = "ConfirmOrderPage";
        Size = new Size(1280, 724);

        BuildLayout();

        ResumeLayout(true);
    }

    private Font OwnFont(Font font)
    {
        _ownedFonts.Add(font);
        return font;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            foreach (var font in _ownedFonts)
                font.Dispose();
            _ownedFonts.Clear();
        }
        base.Dispose(disposing);
    }

    // ==================== LAYOUT ====================
    private void BuildLayout()
    {
        var pnlMain = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CreamBg,
            AutoScroll = true,
            Padding = new Padding(28, 16, 28, 20)
        };

        var tblRoot = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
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
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 386F));
        tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var pnlDetailsCard = CreateRetroCard();
        pnlDetailsCard.Dock = DockStyle.Fill;
        pnlDetailsCard.Margin = new Padding(0, 0, 16, 12);
        pnlDetailsCard.Padding = new Padding(24, 14, 32, 16);
        BuildOrderDetailsCard(pnlDetailsCard);

        var pnlSummaryCard = CreateRetroCard();
        pnlSummaryCard.Dock = DockStyle.Fill;
        pnlSummaryCard.Margin = new Padding(0, 0, 12, 12);
        pnlSummaryCard.Padding = new Padding(22, 14, 28, 18);
        BuildOrderSummaryCard(pnlSummaryCard);

        tblBody.Controls.Add(pnlDetailsCard, 0, 0);
        tblBody.Controls.Add(pnlSummaryCard, 1, 0);

        tblRoot.Controls.Add(tblBody, 0, 1);
        pnlMain.Controls.Add(tblRoot);
        Controls.Add(pnlMain);
    }

    // ==================== HEADER ====================
    private Panel BuildPageHeader()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        var pnlBackContainer = new Panel
        {
            Size = new Size(48, 48),
            Location = new Point(0, 12),
            BackColor = Color.Transparent
        };

        var pnlBackShadow = new Panel
        {
            Size = new Size(44, 44),
            Location = new Point(4, 4),
            BackColor = InkBorder
        };

        _btnBack = new Button
        {
            Text = "\u2190",
            Font = OwnFont(AppTheme.Typography.SemiBold(13F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(44, 44),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnBack.FlatAppearance.BorderColor = InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        pnlBackContainer.Controls.Add(_btnBack);
        pnlBackContainer.Controls.Add(pnlBackShadow);
        _btnBack.BringToFront();

        var lblTitle = new Label
        {
            Text = "Xac nhan don hang",
            Font = OwnFont(AppTheme.Typography.Display(24F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 2)
        };

        var lblSub = new Label
        {
            Text = "Kiem tra lai truoc khi gui mon",
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(66, 50)
        };

        pnl.Controls.AddRange(new Control[] { pnlBackContainer, lblTitle, lblSub });
        return pnl;
    }

    // ==================== LEFT CARD: CHI TIET MON ====================
    private void BuildOrderDetailsCard(Panel card)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        var dividerTop = CreateDashedLine(0, 0, 100);
        dividerTop.Dock = DockStyle.Bottom;
        dividerTop.Height = 2;

        var lblHeader = new Label
        {
            Text = "Chi tiet mon",
            Font = OwnFont(AppTheme.Typography.Display(15F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(0, 4)
        };

        _lblItemCount = new Label
        {
            Text = "0 mon",
            Font = OwnFont(AppTheme.Typography.Regular(10F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            Size = new Size(120, 24),
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(0, 14)
        };

        pnlHeader.Controls.Add(dividerTop);
        pnlHeader.Controls.Add(lblHeader);
        pnlHeader.Controls.Add(_lblItemCount);
        pnlHeader.Resize += (_, _) =>
            _lblItemCount.Left = Math.Max(0, pnlHeader.ClientSize.Width - _lblItemCount.Width);

        _flpItems = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = new Padding(0, 4, 0, 0)
        };
        _flpItems.SizeChanged += (_, _) => ResizeItemRows();

        var pnlAddMore = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        _lnkAddMore = new LinkLabel
        {
            Text = "+   Them mon khac",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            LinkColor = TealPrimary,
            ActiveLinkColor = TealHover,
            VisitedLinkColor = TealPrimary,
            LinkBehavior = LinkBehavior.NeverUnderline,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(2, 10),
            Cursor = Cursors.Hand
        };
        pnlAddMore.Controls.Add(_lnkAddMore);

        layout.Controls.Add(pnlHeader, 0, 0);
        layout.Controls.Add(_flpItems, 0, 1);
        layout.Controls.Add(pnlAddMore, 0, 2);

        card.Controls.Add(layout);
    }

    private int GetItemRowWidth()
    {
        int width = _flpItems.ClientSize.Width
            - SystemInformation.VerticalScrollBarWidth
            - _flpItems.Padding.Horizontal
            - 4;
        return Math.Max(360, width);
    }

    private void ResizeItemRows()
    {
        if (_flpItems.IsDisposed) return;

        int width = GetItemRowWidth();
        foreach (Control row in _flpItems.Controls)
            row.Width = width;
    }

    public Panel BuildOrderItemRow(
        int index, string name, string note, int quantity, string totalPrice, int width = 640)
    {
        var row = new Panel
        {
            Size = new Size(width, 92),
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        var badge = new Panel
        {
            Size = new Size(32, 32),
            Location = new Point(2, 26),
            BackColor = Color.Transparent
        };
        var badgeFont = OwnFont(AppTheme.Typography.SemiBold(9.5F));
        badge.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, badge.Width - 3, badge.Height - 3);
            using var bgBrush = new SolidBrush(TealLightBg);
            using var pen = new Pen(InkBorder, 1.2f);
            using var path = CreateRoundRect(rect, 5);
            e.Graphics.FillPath(bgBrush, path);
            e.Graphics.DrawPath(pen, path);

            TextRenderer.DrawText(
                e.Graphics,
                index.ToString(),
                badgeFont,
                rect,
                TealPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var lblName = new Label
        {
            Text = name,
            Font = OwnFont(AppTheme.Typography.SemiBold(10.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = false,
            Height = 22,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Location = new Point(46, 20)
        };

        var lblNote = new Label
        {
            Text = note,
            Font = OwnFont(AppTheme.Typography.Regular(9F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            AutoSize = false,
            Height = 20,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Location = new Point(46, 44)
        };

        var lblQty = new Label
        {
            Text = $"x{quantity}",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(40, 22),
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(0, 32)
        };

        var lblPrice = new Label
        {
            Text = totalPrice,
            Font = OwnFont(AppTheme.Typography.SemiBold(10.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(104, 22),
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(0, 32)
        };

        var btnEdit = CreateIconActionButton(TealLightBg, TealPrimary, isEditIcon: true);
        var btnDelete = CreateIconActionButton(DeleteSoftBg, RedAccent, isEditIcon: false);

        var bottomDivider = CreateDashedLine(0, 90, width);

        row.Controls.AddRange(new Control[]
        {
            badge, lblName, lblNote, lblQty, lblPrice, btnEdit, btnDelete, bottomDivider
        });

        void LayoutRow()
        {
            int w = row.Width;

            btnDelete.Location = new Point(Math.Max(0, w - 40), 26);
            btnEdit.Location = new Point(Math.Max(0, w - 82), 26);

            lblPrice.Location = new Point(Math.Max(0, w - 198), 32);
            lblQty.Location = new Point(Math.Max(0, w - 242), 32);

            int textWidth = Math.Max(60, w - 300);
            lblName.Width = textWidth;
            lblNote.Width = textWidth;

            bottomDivider.Width = Math.Max(1, w - 1);
        }

        row.Resize += (_, _) => LayoutRow();
        LayoutRow();

        return row;
    }

    private Control CreateIconActionButton(Color bgColor, Color iconColor, bool isEditIcon)
    {
        var btn = new Panel
        {
            Size = new Size(34, 34),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };

        btn.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using var bgBrush = new SolidBrush(bgColor);
            using var path = CreateRoundRect(rect, 7);
            g.FillPath(bgBrush, path);

            using var pen = new Pen(iconColor, 1.5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            if (isEditIcon)
            {
                PointF[] pts =
                {
                    new(19, 10),
                    new(23, 14),
                    new(14, 23),
                    new(10, 23),
                    new(10, 19)
                };
                g.DrawPolygon(pen, pts);
                g.DrawLine(pen, 17, 12, 21, 16);
            }
            else
            {
                g.DrawLine(pen, 11, 12, 23, 12);
                g.DrawLine(pen, 15, 10, 19, 10);
                g.DrawRectangle(pen, 13, 12, 8, 11);
                g.DrawLine(pen, 16, 15, 16, 20);
                g.DrawLine(pen, 18, 15, 18, 20);
            }
        };

        return btn;
    }

    // ==================== RIGHT CARD: TOM TAT DON ====================
    private void BuildOrderSummaryCard(Panel card)
    {
        var tbl = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 11,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };
        var lblHeader = new Label
        {
            Text = "Tom tat don",
            Font = OwnFont(AppTheme.Typography.Display(15F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(0, 4)
        };
        pnlHeader.Controls.Add(lblHeader);
        tbl.Controls.Add(pnlHeader, 0, 0);

        _lblTableValue = AddSummaryRow(tbl, "Ban phuc vu", 1);
        _lblGuestValue = AddSummaryRow(tbl, "So khach", 2);
        _lblStaffValue = AddSummaryRow(tbl, "Nhan vien", 3);
        _lblTimeValue = AddSummaryRow(tbl, "Thoi gian", 4);

        var divider = CreateDashedLine(0, 12, 100);
        divider.Dock = DockStyle.Fill;
        divider.Height = 2;
        tbl.Controls.Add(divider, 0, 5);

        var pnlTotal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1
        };
        pnlTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        pnlTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        pnlTotal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var lblTotalLabel = new Label
        {
            Text = "Tong cong",
            Font = OwnFont(AppTheme.Typography.Regular(11.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _lblTotalValue = new Label
        {
            Text = "0d",
            Font = OwnFont(AppTheme.Typography.SemiBold(19F)),
            ForeColor = TealPrimary,
            BackColor = SurfacePaper,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleRight,
        };
        pnlTotal.Controls.Add(lblTotalLabel, 0, 0);
        pnlTotal.Controls.Add(_lblTotalValue, 1, 0);
        tbl.Controls.Add(pnlTotal, 0, 6);

        _btnSaveAndSend = new Button
        {
            Text = "\u2713   Luu va gui pha che",
            Font = OwnFont(AppTheme.Typography.SemiBold(10.5F)),
            ForeColor = Surface,
            BackColor = TealPrimary,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Margin = Padding.Empty
        };
        _btnSaveAndSend.FlatAppearance.BorderColor = InkBorder;
        _btnSaveAndSend.FlatAppearance.BorderSize = 2;
        _btnSaveAndSend.FlatAppearance.MouseOverBackColor = TealHover;
        _btnSaveAndSend.FlatAppearance.MouseDownBackColor = TealPressed;
        tbl.Controls.Add(CreateRaisedButtonHost(_btnSaveAndSend), 0, 8);

        _btnBackToEdit = new Button
        {
            Text = "Quay lai chinh sua",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = TealPrimary,
            BackColor = SurfacePaper,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Margin = Padding.Empty
        };
        _btnBackToEdit.FlatAppearance.BorderColor = InkBorder;
        _btnBackToEdit.FlatAppearance.BorderSize = 2;
        _btnBackToEdit.FlatAppearance.MouseOverBackColor = TealLightBg;
        tbl.Controls.Add(CreateRaisedButtonHost(_btnBackToEdit), 0, 10);

        card.Controls.Add(tbl);
    }

    private Label AddSummaryRow(TableLayoutPanel parent, string labelText, int row)
    {
        var pnl = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            ColumnCount = 2,
            RowCount = 1
        };
        pnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        pnl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        pnl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblLeft = new Label
        {
            Text = labelText,
            Font = OwnFont(AppTheme.Typography.Regular(10F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        var lblRight = new Label
        {
            Text = "-",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleRight,
        };

        pnl.Controls.Add(lblLeft, 0, 0);
        pnl.Controls.Add(lblRight, 1, 0);

        parent.Controls.Add(pnl, 0, row);
        return lblRight;
    }

    private Panel CreateRaisedButtonHost(Button button)
    {
        var host = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        var shadow = new Panel
        {
            BackColor = InkBorder,
            Location = new Point(4, 4),
            Size = new Size(10, 10)
        };

        button.Location = Point.Empty;
        button.TextAlign = ContentAlignment.MiddleCenter;
        host.Controls.Add(shadow);
        host.Controls.Add(button);
        button.BringToFront();

        void LayoutHost()
        {
            int w = Math.Max(1, host.ClientSize.Width - 4);
            int h = Math.Max(1, host.ClientSize.Height - 4);
            button.Size = new Size(w, h);
            shadow.Size = new Size(w, h);
            shadow.Location = new Point(4, 4);
        }

        host.Resize += (_, _) => LayoutHost();
        LayoutHost();

        return host;
    }

    // ==================== RETRO HELPERS ====================
    private Panel CreateRetroCard()
    {
        var card = new Panel
        {
            BackColor = Color.Transparent
        };

        card.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var shadowBrush = new SolidBrush(InkBorder);
            g.FillRectangle(shadowBrush, 6, 6, card.Width - 6, card.Height - 6);

            using var paperBrush = new SolidBrush(SurfacePaper);
            g.FillRectangle(paperBrush, 0, 0, card.Width - 6, card.Height - 6);

            using var borderPen = new Pen(InkBorder, 2f);
            g.DrawRectangle(borderPen, 1, 1, card.Width - 8, card.Height - 8);
        };

        return card;
    }

    private Panel CreateDashedLine(int x, int y, int width)
    {
        var line = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(width, 2),
            BackColor = SurfacePaper
        };

        line.Paint += (_, e) =>
        {
            using var pen = new Pen(Border, 1.5f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawLine(pen, 0, 0, line.Width, 0);
        };

        return line;
    }

    private static GraphicsPath CreateRoundRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
