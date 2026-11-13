using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using static CoffeeOrderingApp.Utils.AppTheme.Colors;

namespace CoffeeOrderingApp.Views.POS;

partial class OpenTablePage
{
    private Panel _pnlWrapper = null;
    private Label _lblTableName = null;
    private Label _lblSub = null;
    private Label _lblGuestCount = null!;
    private TextBox _txtNote = null!;
    private Button _btnMinus = null!;
    private Button _btnPlus = null!;
    private Button _btnConfirm = null!;
    private Button _btnBack = null!;
    // _btnClosePage đã xoá (không còn TopBar riêng)
    private readonly List<Font> _ownedFonts = new();

    private void InitializeComponent()
    {
        SuspendLayout();
        BackColor = CreamBg;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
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
            foreach (var font in _ownedFonts)
                font.Dispose();

            _ownedFonts.Clear();
        }
    }

    private void BuildLayout()
    {
        // Khung chứa cuộn chính (không còn TopBar)
        var pnlMainContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CreamBg,
            AutoScroll = true
        };

        // Khung Wrapper chứa toàn bộ (Header + Card + TipBox)
        _pnlWrapper = new Panel
        {
            Size = new Size(1110, 670),
            BackColor = Color.Transparent
        };

        // Header
        var pnlPageHeader = BuildPageHeader();
        pnlPageHeader.Location = new Point(0, 0);

        // Card chính mở bàn
        var pnlCard = BuildOpenCard();
        pnlCard.Location = new Point(0, 88);

        // TipBox bên phải
        var pnlTipBox = BuildTipBox();
        pnlTipBox.Location = new Point(784, 88);

        _pnlWrapper.Controls.AddRange(new Control[] { pnlPageHeader, pnlCard, pnlTipBox });
        pnlMainContent.Controls.Add(_pnlWrapper);

        pnlMainContent.Resize += (s, e) => CenterWrapper(pnlMainContent);
        CenterWrapper(pnlMainContent);

        Controls.Add(pnlMainContent);
    }

    private void CenterWrapper(Panel parent)
    {
        int x = Math.Max(30, (parent.ClientSize.Width - _pnlWrapper.Width) / 2);
        _pnlWrapper.Location = new Point(x, 35);
    }

    private Panel BuildPageHeader()
    {
        var pnl = new Panel { Size = new Size(900, 72), BackColor = Color.Transparent };

        _btnBack = new Button
        {
            Text = "←",
            Font = OwnFont(AppTheme.Typography.SemiBold(14F)),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(46, 46),
            Location = new Point(0, 4),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnBack.FlatAppearance.BorderColor = InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        var lblTitle = new Label
        {
            Text = "Bàn này còn trống nha",
            Font = OwnFont(AppTheme.Typography.Display(25F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 0)
        };

        _lblSub = new Label
        {
            Text = "Mời anh/chị chọn số người",
            Font = OwnFont(AppTheme.Typography.Regular(9F)),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(64, 43)
        };

        pnl.Controls.AddRange(new Control[] { _btnBack, lblTitle, _lblSub });
        return pnl;
    }

    private Panel BuildOpenCard()
    {
        var card = new Panel
        {
            Size = new Size(768, 584),
            BackColor = SurfacePaper
        };

        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var shadowBrush = new SolidBrush(InkBorder);
            g.FillRectangle(shadowBrush, 8, 8, card.Width - 8, card.Height - 8);

            using var paperBrush = new SolidBrush(SurfacePaper);
            g.FillRectangle(paperBrush, 0, 0, card.Width - 8, card.Height - 8);

            using var borderPen = new Pen(InkBorder, 2);
            g.DrawRectangle(borderPen, 1, 1, card.Width - 10, card.Height - 10);
        };

        var pnlIcon = new Panel
        {
            Size = new Size(88, 88),
            Location = new Point((760 - 88) / 2, 32),
            BackColor = TealLightBg
        };
        pnlIcon.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(TealPrimary, 3);
            int cx = pnlIcon.Width / 2;
            e.Graphics.DrawLine(pen, cx - 18, 32, cx + 18, 32);
            e.Graphics.DrawLine(pen, cx - 18, 32, cx - 18, 40);
            e.Graphics.DrawLine(pen, cx + 18, 32, cx + 18, 40);
            e.Graphics.DrawLine(pen, cx - 13, 40, cx - 13, 60);
            e.Graphics.DrawLine(pen, cx + 13, 40, cx + 13, 60);
        };

        _lblTableName = new Label
        {
            Text = "Bàn",
            Font = OwnFont(AppTheme.Typography.Display(18F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 34),
            Location = new Point(0, 136),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblStatusPill = new Label
        {
            Text = "Đang trống",
            Font = OwnFont(AppTheme.Typography.SemiBold(8F)),
            ForeColor = GreenStatusText,
            BackColor = GreenStatusBg,
            Size = new Size(96, 28),
            Location = new Point((760 - 96) / 2, 174),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblGuestTitle = new Label
        {
            Text = "Số lượng khách",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 24),
            Location = new Point(0, 236),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblGuestDesc = new Label
        {
            Text = "Giúp chúng tôi sắp xếp phục vụ tốt hơn",
            Font = OwnFont(AppTheme.Typography.Regular(9F)),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            Size = new Size(760, 22),
            Location = new Point(0, 260),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var pnlStepper = BuildStepperControl();
        pnlStepper.Location = new Point((760 - pnlStepper.Width) / 2, 310);

        var lblNoteTitle = new Label
        {
            Text = "Ghi chú (không bắt buộc)",
            Font = OwnFont(AppTheme.Typography.SemiBold(9.5F)),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Location = new Point(100, 382),
            AutoSize = true
        };

        _txtNote = new TextBox
        {
            Location = new Point(100, 410),
            Size = new Size(555, 52),
            Multiline = true,
            Font = OwnFont(AppTheme.Typography.Regular(9.5F)),
            ForeColor = InkBorder,
            BackColor = Surface,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Ví dụ: Khách cần ghế trẻ em..."
        };

        _btnConfirm = new Button
        {
            Text = "Mở bàn và gọi món ➔",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = Surface,
            BackColor = TealPrimary,
            Size = new Size(555, 58),
            Location = new Point(100, 488),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        _btnConfirm.FlatAppearance.BorderColor = InkBorder;
        _btnConfirm.FlatAppearance.BorderSize = 2;
        _btnConfirm.FlatAppearance.MouseOverBackColor = TealHover;
        _btnConfirm.FlatAppearance.MouseDownBackColor = TealPressed;

        var pnlButtonShadow = new Panel
        {
            Location = new Point(106, 494),
            Size = new Size(555, 58),
            BackColor = InkBorder
        };

        card.Controls.AddRange(new Control[]
        {
            pnlIcon, _lblTableName, lblStatusPill,
            lblGuestTitle, lblGuestDesc, pnlStepper,
            lblNoteTitle, _txtNote, pnlButtonShadow, _btnConfirm
        });

        pnlButtonShadow.SendToBack();
        _btnConfirm.BringToFront();

        return card;
    }

    private Panel BuildStepperControl()
    {
        var pnl = new Panel
        {
            Size = new Size(180, 50),
            BackColor = SurfacePaper
        };

        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(InkBorder, 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        };

        _btnMinus = new Button
        {
            Text = "−",
            Font = OwnFont(AppTheme.Typography.SemiBold(12F)),
            ForeColor = InkBorder,
            BackColor = TealLightBg,
            Size = new Size(46, 48),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnMinus.FlatAppearance.BorderSize = 1;
        _btnMinus.FlatAppearance.BorderColor = InkBorder;

        _lblGuestCount = new Label
        {
            Text = "2",
            Font = OwnFont(AppTheme.Typography.Display(13F)),
            ForeColor = InkBorder,
            BackColor = Surface,
            Size = new Size(88, 48),
            Location = new Point(46, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        _btnPlus = new Button
        {
            Text = "+",
            Font = OwnFont(AppTheme.Typography.SemiBold(12F)),
            ForeColor = InkBorder,
            BackColor = TealLightBg,
            Size = new Size(46, 48),
            Location = new Point(134, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnPlus.FlatAppearance.BorderSize = 1;
        _btnPlus.FlatAppearance.BorderColor = InkBorder;

        pnl.Controls.AddRange(new Control[] { _btnMinus, _lblGuestCount, _btnPlus });
        return pnl;
    }

    private Panel BuildTipBox()
    {
        var pnl = new Panel
        {
            Size = new Size(320, 115),
            BackColor = TipBackground
        };

        pnl.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var borderPen = new Pen(InkBorder, 1.5f) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(borderPen, 1, 1, pnl.Width - 3, pnl.Height - 3);

            using var tealPen = new Pen(TealPrimary, 2f);

            // Thân & Miệng cốc
            g.DrawArc(tealPen, 18, 28, 18, 14, 0, 180);
            g.DrawLine(tealPen, 18, 27, 18, 34);
            g.DrawLine(tealPen, 36, 27, 36, 34);
            g.DrawLine(tealPen, 16, 27, 38, 27);

            // Quai cốc
            g.DrawArc(tealPen, 34, 28, 7, 8, -90, 180);

            // 2 Làn khói uốn lượn
            g.DrawArc(tealPen, 21, 19, 5, 6, 90, 180);
            g.DrawArc(tealPen, 28, 19, 5, 6, 90, 180);
        };

        var lblTipTitle = new Label
        {
            Text = "Mẹo nhỏ",
            Font = OwnFont(AppTheme.Typography.SemiBold(10F)),
            ForeColor = TealPrimary,
            Location = new Point(52, 22),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        var lblTipText = new Label
        {
            Text = "Bạn có thể cập nhật số khách bất cứ lúc nào trong chi tiết bàn.",
            Font = OwnFont(AppTheme.Typography.Regular(9F)),
            ForeColor = TipText,
            Location = new Point(52, 46),
            Size = new Size(248, 52),
            BackColor = Color.Transparent
        };

        pnl.Controls.AddRange(new Control[] { lblTipTitle, lblTipText });
        return pnl;
    }
}
