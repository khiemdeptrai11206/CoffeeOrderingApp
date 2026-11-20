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

    private void InitializeComponent()
    {
        SuspendLayout();
        BackColor = CreamBg;
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        BuildLayout();
        ResumeLayout(true);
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

        _pnlWrapper = new Panel
        {
            Size = new Size(1110, 700),
            BackColor = Color.Transparent
        };

        var pnlPageHeader = BuildPageHeader();
        pnlPageHeader.Location = new Point(0, 0);

        var pnlCard = BuildOpenCard();
        pnlCard.Location = new Point(0, 88);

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
        var pnl = new Panel { 
            Size = new Size(900, 72),
            BackColor = Color.Transparent
        };

        _btnBack = new Button
        {
            Text = "←",
            Font = AppTheme.Typography.SemiBold(14F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(46, 46),
            Location = new Point(0, 4),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnBack.FlatAppearance.BorderColor = InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        _lblSub = new Label
        {
            Text = string.Empty,
            Font = AppTheme.Typography.Regular(9.5F),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            Location = new Point(58, 10),
            Size = new Size(600, 30),
            TextAlign = ContentAlignment.MiddleLeft
        };

        pnl.Controls.Add(_btnBack);
        pnl.Controls.Add(_lblSub);
        return pnl;
    }

    private Panel BuildOpenCard()
    {
        var card = new Panel
        {
            Size = new Size(768, 584),
            BackColor = SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle
        };

        var pnlIcon = new Panel
        {
            Size = new Size(88, 88),
            Location = new Point((760 - 88) / 2, 32),
            BackColor = TealLightBg,
            BorderStyle = BorderStyle.FixedSingle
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
            Font = AppTheme.Typography.Display(18F),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 34),
            Location = new Point(0, 136),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblStatusPill = new Label
        {
            Text = "Đang trống",
            Font = AppTheme.Typography.SemiBold(8F),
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
            Font = AppTheme.Typography.SemiBold(9.5F),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 24),
            Location = new Point(0, 236),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblGuestDesc = new Label
        {
            Text = "Giúp chúng tôi sắp xếp phục vụ tốt hơn",
            Font = AppTheme.Typography.Regular(9F),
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
            Font = AppTheme.Typography.SemiBold(9.5F),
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
            Font = AppTheme.Typography.Regular(9.5F),
            ForeColor = InkBorder,
            BackColor = Surface,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Ví dụ: Khách cần ghế trẻ em..."
        };

        _btnConfirm = new Button
        {
            Text = "Mở bàn và gọi món ➔",
            Font = AppTheme.Typography.SemiBold(10F),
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
        

        card.Controls.AddRange(new Control[]
        {
            pnlIcon, _lblTableName, lblStatusPill,
            lblGuestTitle, lblGuestDesc, pnlStepper,
            lblNoteTitle, _txtNote, _btnConfirm
        });
        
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

        _btnMinus = new Button
        {
            Text = "−",
            Font = AppTheme.Typography.SemiBold(12F),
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
            Font = AppTheme.Typography.Display(13F),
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
            Font = AppTheme.Typography.SemiBold(12F),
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

        var lblTipTitle = new Label
        {
            Text = "Mẹo nhỏ",
            Font = AppTheme.Typography.SemiBold(10F),
            ForeColor = TealPrimary,
            Location = new Point(20, 22),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        var lblTipText = new Label
        {
            Text = "Bạn có thể cập nhật số khách bất cứ lúc nào trong chi tiết bàn.",
            Font = AppTheme.Typography.Regular(9F),
            ForeColor = TipText,
            Location = new Point(20, 46),
            Size = new Size(248, 52),
            BackColor = Color.Transparent
        };

        pnl.Controls.AddRange(new Control[] { lblTipTitle, lblTipText });
        return pnl;
    }
}
