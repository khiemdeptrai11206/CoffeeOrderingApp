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
    private Panel _pnlWrapper = null!;
    private Button _btnBack = null!;
    private Button _btnSaveAndSend = null!;
    private Button _btnBackToEdit = null!;
    private LinkLabel _lnkAddMore = null!;
    private FlowLayoutPanel _flpItems = null!;

    // Các nhãn hiển thị dữ liệu động
    private Label _lblItemCount = null!;
    private Label _lblTableValue = null!;
    private Label _lblGuestValue = null!;
    private Label _lblStaffValue = null!;
    private Label _lblTimeValue = null!;
    private Label _lblTotalValue = null!;

    // TopBar User Controls
    private Label _lblAvatar = null!;
    private Label _lblUserName = null!;
    private Label _lblRoleBadge = null!;

    private readonly List<Font> _ownedFonts = new();
    private static readonly Color DeleteSoftBg = Color.FromArgb(248, 218, 212);

    private void InitializeComponent()
    {
        SuspendLayout();
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        Text = "CoffeeOrderingApp - Xác nhận đơn hàng";
        BackColor = CreamBg;
        DoubleBuffered = true;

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
        base.Dispose(disposing);
        if (disposing)
        {
            components?.Dispose();
            foreach (var font in _ownedFonts)
                font.Dispose();
            _ownedFonts.Clear();
        }
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = CreamBg
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Controls.Add(root);

        root.Controls.Add(BuildTopBar(), 0, 0);

        var pnlMainContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CreamBg,
            AutoScroll = true
        };

        _pnlWrapper = new Panel
        {
            Size = new Size(1140, 620),
            BackColor = Color.Transparent
        };

        var pnlHeader = BuildPageHeader();
        pnlHeader.Location = new Point(0, 0);

        var pnlLeftCard = BuildOrderDetailsCard();
        pnlLeftCard.Location = new Point(0, 95);

        var pnlRightCard = BuildOrderSummaryCard();
        pnlRightCard.Location = new Point(780, 95);

        _pnlWrapper.Controls.AddRange(new Control[] { pnlHeader, pnlLeftCard, pnlRightCard });
        pnlMainContent.Controls.Add(_pnlWrapper);

        pnlMainContent.Resize += (_, _) => CenterWrapper(pnlMainContent);
        CenterWrapper(pnlMainContent);

        root.Controls.Add(pnlMainContent, 0, 1);
    }

    private void CenterWrapper(Panel parent)
    {
        int x = Math.Max(30, (parent.ClientSize.Width - _pnlWrapper.Width) / 2);
        _pnlWrapper.Location = new Point(x, 30);
    }

    // ==================== HEADER ====================
    private Panel BuildPageHeader()
    {
        var pnl = new Panel
        {
            Size = new Size(760, 80),
            BackColor = Color.Transparent
        };

        var pnlBackContainer = new Panel
        {
            Size = new Size(46, 46),
            Location = new Point(0, 12),
            BackColor = Color.Transparent
        };

        var pnlBackShadow = new Panel
        {
            Size = new Size(42, 42),
            Location = new Point(4, 4),
            BackColor = InkBorder
        };

        _btnBack = new Button
        {
            Text = "←",
            Font = OwnFont(AppTheme.Typography.SemiBold(13F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(42, 42),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnBack.FlatAppearance.BorderColor = InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        pnlBackContainer.Controls.Add(_btnBack);
        pnlBackContainer.Controls.Add(pnlBackShadow);
        _btnBack.BringToFront();

        var lblTitle = new Label
        {
            Text = "Xác nhận đơn hàng",
            Font = OwnFont(AppTheme.Typography.Display(24F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(58, 2)
        };

        var lblSub = new Label
        {
            Text = "Kiểm tra lại trước khi gửi món",
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 48)
        };

        pnl.Controls.AddRange(new Control[] { pnlBackContainer, lblTitle, lblSub });
        return pnl;
    }

    // ==================== LEFT CARD: CHI TIẾT MÓN ====================
    private Panel BuildOrderDetailsCard()
    {
        var card = CreateRetroCard(new Size(756, 360));

        var lblHeader = new Label
        {
            Text = "Chi tiết món",
            Font = OwnFont(AppTheme.Typography.Display(14.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(28, 24)
        };

        _lblItemCount = new Label
        {
            Text = "0 món",
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            Size = new Size(100, 22),
            Location = new Point(622, 28),
            TextAlign = ContentAlignment.MiddleRight
        };

        var topDivider = CreateDashedLine(28, 66, 694);

        _flpItems = new FlowLayoutPanel
        {
            Location = new Point(28, 72),
            Size = new Size(694, 210),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        _lnkAddMore = new LinkLabel
        {
            Text = "+   Thêm món khác",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            LinkColor = TealPrimary,
            ActiveLinkColor = TealHover,
            VisitedLinkColor = TealPrimary,
            LinkBehavior = LinkBehavior.NeverUnderline,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(30, 302),
            Cursor = Cursors.Hand
        };

        card.Controls.AddRange(new Control[] { lblHeader, _lblItemCount, topDivider, _flpItems, _lnkAddMore });
        return card;
    }

    public Panel BuildOrderItemRow(int index, string name, string note, int quantity, string totalPrice, int width = 694)
    {
        var row = new Panel
        {
            Size = new Size(width, 96),
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        var badge = new Panel
        {
            Size = new Size(32, 32),
            Location = new Point(2, 28),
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
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(46, 22)
        };

        var lblNote = new Label
        {
            Text = note,
            Font = OwnFont(AppTheme.Typography.Regular(8.5F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(46, 46)
        };

        var lblQty = new Label
        {
            Text = $"x{quantity}",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(458, 34)
        };

        var lblPrice = new Label
        {
            Text = totalPrice,
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(512, 34)
        };

        var btnEdit = CreateIconActionButton(TealLightBg, TealPrimary, isEditIcon: true);
        btnEdit.Location = new Point(width - 80, 25);

        var btnDelete = CreateIconActionButton(DeleteSoftBg, RedAccent, isEditIcon: false);
        btnDelete.Location = new Point(width - 38, 25);

        var bottomDivider = CreateDashedLine(0, 92, width);

        row.Controls.AddRange(new Control[]
        {
            badge, lblName, lblNote, lblQty, lblPrice, btnEdit, btnDelete, bottomDivider
        });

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

    // ==================== RIGHT CARD: TÓM TẮT ĐƠN ====================
    private Panel BuildOrderSummaryCard()
    {
        var card = CreateRetroCard(new Size(342, 460));

        var lblHeader = new Label
        {
            Text = "Tóm tắt đơn",
            Font = OwnFont(AppTheme.Typography.Display(14.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(26, 24)
        };
        card.Controls.Add(lblHeader);

        _lblTableValue = AddSummaryRow(card, "Bàn phục vụ", "-", 74);
        _lblGuestValue = AddSummaryRow(card, "Số khách", "-", 112);
        _lblStaffValue = AddSummaryRow(card, "Nhân viên", "-", 150);
        _lblTimeValue = AddSummaryRow(card, "Thời gian", "-", 188);

        var divider = CreateDashedLine(26, 232, 284);
        card.Controls.Add(divider);

        var lblTotalLabel = new Label
        {
            Text = "Tổng cộng",
            Font = OwnFont(AppTheme.Typography.Regular(10.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(26, 258)
        };

        _lblTotalValue = new Label
        {
            Text = "0đ",
            Font = OwnFont(AppTheme.Typography.SemiBold(18F)),
            ForeColor = TealPrimary,
            BackColor = SurfacePaper,
            Size = new Size(175, 36),
            Location = new Point(135, 250),
            TextAlign = ContentAlignment.MiddleRight
        };

        var pnlSaveShadow = new Panel
        {
            Location = new Point(30, 319),
            Size = new Size(280, 52),
            BackColor = InkBorder
        };

        _btnSaveAndSend = new Button
        {
            Text = "✓   Lưu và gửi pha chế",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = Surface,
            BackColor = TealPrimary,
            Location = new Point(26, 315),
            Size = new Size(280, 52),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        _btnSaveAndSend.FlatAppearance.BorderColor = InkBorder;
        _btnSaveAndSend.FlatAppearance.BorderSize = 2;
        _btnSaveAndSend.FlatAppearance.MouseOverBackColor = TealHover;
        _btnSaveAndSend.FlatAppearance.MouseDownBackColor = TealPressed;

        var pnlBackEditShadow = new Panel
        {
            Location = new Point(30, 383),
            Size = new Size(280, 48),
            BackColor = InkBorder
        };

        _btnBackToEdit = new Button
        {
            Text = "Quay lại chỉnh sửa",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = TealPrimary,
            BackColor = SurfacePaper,
            Location = new Point(26, 379),
            Size = new Size(280, 48),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        _btnBackToEdit.FlatAppearance.BorderColor = InkBorder;
        _btnBackToEdit.FlatAppearance.BorderSize = 2;

        card.Controls.AddRange(new Control[]
        {
            lblTotalLabel, _lblTotalValue,
            pnlSaveShadow, _btnSaveAndSend,
            pnlBackEditShadow, _btnBackToEdit
        });

        _btnSaveAndSend.BringToFront();
        _btnBackToEdit.BringToFront();

        return card;
    }

    private Label AddSummaryRow(Panel parent, string labelText, string initialValue, int y)
    {
        var lblLeft = new Label
        {
            Text = labelText,
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = TextMuted,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(26, y)
        };

        var lblRight = new Label
        {
            Text = initialValue,
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(160, 22),
            Location = new Point(150, y),
            TextAlign = ContentAlignment.MiddleRight
        };

        parent.Controls.Add(lblLeft);
        parent.Controls.Add(lblRight);
        return lblRight;
    }

    // ==================== RETRO HELPERS ====================
    private Panel CreateRetroCard(Size size)
    {
        var card = new Panel
        {
            Size = size,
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

    // ==================== TOP BAR ====================
    private Control BuildTopBar()
    {
        var topBar = new Panel { Dock = DockStyle.Fill, BackColor = SurfacePaper };
        var line = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = InkBorder };

        var pnlLogo = new Panel { Size = new Size(46, 46), Location = new Point(34, 16), BackColor = TealPrimary };
        var logoFont = OwnFont(AppTheme.Typography.Emoji(12F));
        pnlLogo.Paint += (_, e) =>
        {
            using var pen = new Pen(InkBorder, 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlLogo.Width - 1, pnlLogo.Height - 1);
            TextRenderer.DrawText(
                e.Graphics,
                "☕",
                logoFont,
                pnlLogo.ClientRectangle,
                Surface,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var lblBrand = new Label
        {
            Text = "CoffeeOrderingApp",
            Font = OwnFont(AppTheme.Typography.SemiBold(11F)),
            ForeColor = TealPrimary,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(92, 28)
        };

        var btnTabTables = new Button
        {
            Text = "⊞  Sơ đồ bàn",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = RedAccent,
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(320, 16),
            Size = new Size(130, 48),
            Cursor = Cursors.Hand
        };
        btnTabTables.FlatAppearance.BorderSize = 0;

        var redTabIndicator = new Panel
        {
            Location = new Point(325, 72),
            Size = new Size(125, 4),
            BackColor = RedAccent
        };

        var btnTabHistory = new Button
        {
            Text = "📋  Đơn của tôi",
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(465, 16),
            Size = new Size(145, 48),
            Cursor = Cursors.Hand
        };
        btnTabHistory.FlatAppearance.BorderSize = 0;

        var pnlUser = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.Transparent };

        _lblAvatar = new Label
        {
            Text = "NV",
            Font = OwnFont(AppTheme.Typography.SemiBold(8.5F)),
            ForeColor = TealPrimary,
            BackColor = TealLightBg,
            Size = new Size(42, 42),
            Location = new Point(10, 17),
            TextAlign = ContentAlignment.MiddleCenter
        };
        _lblAvatar.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(InkBorder, 1.5f);
            e.Graphics.DrawEllipse(pen, 1, 1, _lblAvatar.Width - 3, _lblAvatar.Height - 3);
        };

        _lblUserName = new Label
        {
            Text = "Nhân viên",
            Font = OwnFont(AppTheme.Typography.SemiBold(8.5F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Location = new Point(62, 16),
            AutoSize = true
        };

        _lblRoleBadge = new Label
        {
            Text = "Nhân viên",
            Font = OwnFont(AppTheme.Typography.Regular(7.5F)),
            ForeColor = TealPrimary,
            BackColor = RoleBadgeBackground,
            Size = new Size(90, 18),
            Location = new Point(62, 38),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnLogout = new Button
        {
            Text = "➔",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            Size = new Size(36, 36),
            Location = new Point(245, 20),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfacePaper,
            Cursor = Cursors.Hand
        };
        btnLogout.FlatAppearance.BorderColor = InkBorder;

        pnlUser.Controls.AddRange(new Control[] { _lblAvatar, _lblUserName, _lblRoleBadge, btnLogout });
        topBar.Controls.AddRange(new Control[] { pnlLogo, lblBrand, btnTabTables, redTabIndicator, btnTabHistory, pnlUser, line });

        return topBar;
    }
}
