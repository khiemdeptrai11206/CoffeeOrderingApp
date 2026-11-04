using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Views.POS;

public partial class OpenTablePage : Form
{
    // Bảng màu Saigon Sidewalk
    private static readonly Color TealPrimary = Color.FromArgb(31, 111, 107);   // #1F6F6B
    private static readonly Color TealLightBg = Color.FromArgb(220, 238, 233); // #DCEEE9
    private static readonly Color RedAccent = Color.FromArgb(200, 69, 45);     // #C8452D
    private static readonly Color CreamBg = Color.FromArgb(245, 240, 228);       // #F5F0E4
    private static readonly Color SurfacePaper = Color.FromArgb(255, 252, 245);   // #FFFCF5
    private static readonly Color InkBorder = Color.FromArgb(27, 27, 27);         // #1B1B1B
    private static readonly Color TextMuted = Color.FromArgb(129, 118, 110);
    private static readonly Color GreenStatusBg = Color.FromArgb(220, 242, 230);
    private static readonly Color GreenStatusText = Color.FromArgb(38, 130, 80);

    // Fonts
    private readonly Font _titleFont = new("Georgia", 25F, FontStyle.Bold);
    private readonly Font _cardHeaderFont = new("Georgia", 18F, FontStyle.Bold);
    private readonly Font _labelFont = new("Segoe UI", 9.5F, FontStyle.Bold);
    private readonly Font _subFont = new("Segoe UI", 9F, FontStyle.Regular);

    private readonly TableModel _table;
    private int _guestCount;

    private Panel _pnlWrapper = null!;
    private Label _lblGuestCount = null!;
    private TextBox _txtNote = null!;

    public event EventHandler? BackRequested;
    public event EventHandler<TableModel>? TableOpened;

    public OpenTablePage(TableModel? table = null)
    {
        InitializeComponent();

        _table = table ?? new TableModel("B01", 4, TableStatus.Available);
        _guestCount = Math.Max(1, _table.GuestCount > 0 ? _table.GuestCount : 2);

        Text = $"CoffeeOrderingApp - Mở bàn {_table.Id}";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = CreamBg;
        DoubleBuffered = true;

        BuildLayout();
    }

    private void BuildLayout()
    {
        Controls.Clear();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = CreamBg
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        // Top Header
        root.Controls.Add(BuildTopBar(), 0, 0);

        // Khung chứa cuộn chính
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

        // Sự kiện tự động căn giữa Wrapper khi thay đổi kích thước Form
        pnlMainContent.Resize += (s, e) => CenterWrapper(pnlMainContent);
        CenterWrapper(pnlMainContent);

        root.Controls.Add(pnlMainContent, 0, 1);
    }
    
    private void CenterWrapper(Panel parent)
    {
        if (_pnlWrapper == null || parent == null) return;
        int x = Math.Max(30, (parent.ClientSize.Width - _pnlWrapper.Width) / 2);
        int y = 35;
        _pnlWrapper.Location = new Point(x, y);
    }

    private Panel BuildPageHeader()
    {
        var pnl = new Panel { Size = new Size(900, 72), BackColor = Color.Transparent };

        // Nút ô vuông
        var btnSquareBack = new Button
        {
            Text = "←",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(46, 46),
            Location = new Point(0, 4),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSquareBack.FlatAppearance.BorderColor = InkBorder;
        btnSquareBack.FlatAppearance.BorderSize = 2;
        btnSquareBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);

        var lblTitle = new Label
        {
            Text = "Bàn này còn trống nha",
            Font = _titleFont,
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 0)
        };

        var lblSub = new Label
        {
            Text = $"Bàn {_table.Id} · Mời anh/chị chọn số người",
            Font = _subFont,
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(64, 43)
        };

        pnl.Controls.AddRange(new Control[] { btnSquareBack, lblTitle, lblSub });
        return pnl;
    }

    private Control BuildTopBar()
    {
        var topBar = new Panel { Dock = DockStyle.Fill, BackColor = SurfacePaper };
        var line = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = InkBorder };

        // Logo thương hiệu
        var pnlLogo = new Panel { Size = new Size(50, 50), Location = new Point(34, 16), BackColor = TealPrimary };
        pnlLogo.Paint += (s, e) =>
        {
            using var pen = new Pen(InkBorder, 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlLogo.Width - 1, pnlLogo.Height - 1);
            TextRenderer.DrawText(e.Graphics, "☕", new Font("Segoe UI Emoji", 12F), pnlLogo.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var lblBrand = new Label
        {
            Text = "CoffeeOrderingApp",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = TealPrimary,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(95, 29)
        };

        // Tabs giữa
        var btnTabTables = new Button
        {
            Text = "⊞  Sơ đồ bàn",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = RedAccent,
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(320, 18),
            Size = new Size(130, 48),
            Cursor = Cursors.Hand
        };
        btnTabTables.FlatAppearance.BorderSize = 0;

        // Vạch đỏ dưới Tab Sơ đồ bàn
        var redTabIndicator = new Panel { Location = new Point(328, 76), Size = new Size(147, 4), BackColor = RedAccent };

        var btnTabHistory = new Button
        {
            Text = "📋  Đơn của tôi",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(490, 18),
            Size = new Size(145, 48),
            Cursor = Cursors.Hand
        };
        btnTabHistory.FlatAppearance.BorderSize = 0;

        // User Pill góc phải
        var pnlUser = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.Transparent };

        var avatarCircle = new Label
        {
            Text = "NM",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = TealPrimary,
            BackColor = TealLightBg,
            Size = new Size(44, 44),
            Location = new Point(10, 17),
            TextAlign = ContentAlignment.MiddleCenter
        };
        avatarCircle.Paint += (s, e) =>
        {
            using var pen = new Pen(InkBorder, 1.5f);
            e.Graphics.DrawEllipse(pen, 1, 1, avatarCircle.Width - 3, avatarCircle.Height - 3);
        };

        var lblUser = new Label
        {
            Text = "Nguyễn Ngọc Mai",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Location = new Point(66, 17),
            AutoSize = true
        };

        var lblRoleBadge = new Label
        {
            Text = "Thành viên Bạc",
            Font = new Font("Segoe UI", 7.5F),
            ForeColor = TealPrimary,
            BackColor = Color.FromArgb(220, 235, 230),
            Size = new Size(90, 18),
            Location = new Point(66, 39),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnLogout = new Button
        {
            Text = "➔",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Size = new Size(36, 36),
            Location = new Point(250, 22),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfacePaper,
            Cursor = Cursors.Hand
        };
        btnLogout.FlatAppearance.BorderColor = InkBorder;
        btnLogout.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);

        pnlUser.Controls.AddRange(new Control[] { avatarCircle, lblUser, lblRoleBadge, btnLogout });
        topBar.Controls.AddRange(new Control[] { pnlLogo, lblBrand, btnTabTables, redTabIndicator, btnTabHistory, pnlUser, line });

        return topBar;
    }

    private Panel BuildOpenCard()
    {
        var card = new Panel
        {
            Size = new Size(768, 584),
            BackColor = SurfacePaper
        };

        // Hiệu ứng bóng đổ nét Retro 
        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Đổ bóng đen bên dưới & bên phải
            using var shadowBrush = new SolidBrush(InkBorder);
            g.FillRectangle(shadowBrush, 8, 8, card.Width - 8, card.Height - 8);

            // Mặt giấy chính
            using var paperBrush = new SolidBrush(SurfacePaper);
            g.FillRectangle(paperBrush, 0, 0, card.Width - 8, card.Height - 8);

            // Khung viền
            using var borderPen = new Pen(InkBorder, 2);
            g.DrawRectangle(borderPen, 1, 1, card.Width - 10, card.Height - 10);
        };

        // Icon bàn vuông góc bo tròn nhẹ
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
            // Mặt bàn
            e.Graphics.DrawLine(pen, cx - 18, 32, cx + 18, 32);
            e.Graphics.DrawLine(pen, cx - 18, 32, cx - 18, 40);
            e.Graphics.DrawLine(pen, cx + 18, 32, cx + 18, 40);
            // Chân bàn
            e.Graphics.DrawLine(pen, cx - 13, 40, cx - 13, 60);
            e.Graphics.DrawLine(pen, cx + 13, 40, cx + 13, 60);
        };

        // Mã bàn
        var lblTableName = new Label
        {
            Text = $"Bàn {_table.Id}",
            Font = _cardHeaderFont,
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 34),
            Location = new Point(0, 136),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Status Pill
        var lblStatusPill = new Label
        {
            Text = "Đang trống",
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = GreenStatusText,
            BackColor = GreenStatusBg,
            Size = new Size(96, 28),
            Location = new Point((760 - 96) / 2, 174),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Số lượng khách (Căn giữa)
        var lblGuestTitle = new Label
        {
            Text = "Số lượng khách",
            Font = _labelFont,
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            Size = new Size(760, 24),
            Location = new Point(0, 236),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblGuestDesc = new Label
        {
            Text = "Giúp chúng tôi sắp xếp phục vụ tốt hơn",
            Font = _subFont,
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            Size = new Size(760, 22),
            Location = new Point(0, 260),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // Thanh Stepper
        var pnlStepper = BuildStepperControl();
        pnlStepper.Location = new Point((760 - pnlStepper.Width) / 2, 310);

        // Ghi chú
        var lblNoteTitle = new Label
        {
            Text = "Ghi chú (không bắt buộc)",
            Font = _labelFont,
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
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = InkBorder,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Ví dụ: Khách cần ghế trẻ em..."
        };

        // Nút chính Full Width: Mở bàn và gọi món 
        var btnConfirm = new Button
        {
            Text = "Mở bàn và gọi món ➔",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = TealPrimary,
            Size = new Size(555, 58),
            Location = new Point(100, 488),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        btnConfirm.FlatAppearance.BorderColor = InkBorder;
        btnConfirm.FlatAppearance.BorderSize = 2;
        btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 125, 120);
        btnConfirm.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 91, 87);
        btnConfirm.Click += OnConfirmOpenTable;

        // Bóng đổ lệch 
        var pnlButtonShadow = new Panel
        {
            Location = new Point(106, 494),
            Size = new Size(555, 58),
            BackColor = InkBorder
        };

        card.Controls.AddRange(new Control[]
        {
            pnlIcon, lblTableName, lblStatusPill,
            lblGuestTitle, lblGuestDesc, pnlStepper,
            lblNoteTitle, _txtNote, pnlButtonShadow, btnConfirm
        });
        
        pnlButtonShadow.SendToBack();
        btnConfirm.BringToFront();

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

        var btnMinus = new Button
        {
            Text = "−",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = InkBorder,
            BackColor = TealLightBg,
            Size = new Size(46, 48),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnMinus.FlatAppearance.BorderSize = 1;
        btnMinus.FlatAppearance.BorderColor = InkBorder;
        btnMinus.Click += (s, e) =>
        {
            if (_guestCount > 1)
            {
                _guestCount--;
                _lblGuestCount.Text = _guestCount.ToString();
            }
        };

        _lblGuestCount = new Label
        {
            Text = _guestCount.ToString(),
            Font = new Font("Georgia", 13F, FontStyle.Bold),
            ForeColor = InkBorder,
            BackColor = Color.White,
            Size = new Size(88, 48),
            Location = new Point(46, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        var btnPlus = new Button
        {
            Text = "+",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = InkBorder,
            BackColor = TealLightBg,
            Size = new Size(46, 48),
            Location = new Point(134, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnPlus.FlatAppearance.BorderSize = 1;
        btnPlus.FlatAppearance.BorderColor = InkBorder;
        btnPlus.Click += (s, e) =>
        {
            _guestCount++;
            _lblGuestCount.Text = _guestCount.ToString();
        };

        pnl.Controls.AddRange(new Control[] { btnMinus, _lblGuestCount, btnPlus });
        return pnl;
    }

    private Panel BuildTipBox()
    {
        var pnl = new Panel
        {
            Size = new Size(320, 115),
            BackColor = Color.FromArgb(231, 216, 184) // Màu nền giấy kem ấm đúng mẫu Figma
        };

        // Vẽ viền đứt nét & Icon cốc cà phê tỏa khói (Teal line-art)
        pnl.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Viền đứt nét màu đen nhám
            using var borderPen = new Pen(InkBorder, 1.5f) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(borderPen, 1, 1, pnl.Width - 3, pnl.Height - 3);

            // 2. Vẽ Icon Cốc Cà Phê có Khói bằng nét vẽ Teal
            using var tealPen = new Pen(TealPrimary, 2f);

            // Thân & Miệng cốc
            g.DrawArc(tealPen, 18, 28, 18, 14, 0, 180); // Đáy cốc
            g.DrawLine(tealPen, 18, 27, 18, 34);
            g.DrawLine(tealPen, 36, 27, 36, 34);
            g.DrawLine(tealPen, 16, 27, 38, 27);       // Vành miệng cốc

            // Quai cốc
            g.DrawArc(tealPen, 34, 28, 7, 8, -90, 180);

            // 2 Làn khói uốn lượn
            g.DrawArc(tealPen, 21, 19, 5, 6, 90, 180);
            g.DrawArc(tealPen, 28, 19, 5, 6, 90, 180);
        };

        // Tiêu đề "Mẹo nhỏ"
        var lblTipTitle = new Label
        {
            Text = "Mẹo nhỏ",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = TealPrimary,
            Location = new Point(52, 22),
            AutoSize = true,
            BackColor = Color.Transparent
        };

        // Nội dung mô tả
        var lblTipText = new Label
        {
            Text = "Bạn có thể cập nhật số khách bất cứ lúc nào trong chi tiết bàn.",
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = Color.FromArgb(105, 95, 85),
            Location = new Point(52, 46),
            Size = new Size(248, 52),
            BackColor = Color.Transparent
        };

        pnl.Controls.AddRange(new Control[] { lblTipTitle, lblTipText });
        return pnl;
    }

    private void OnConfirmOpenTable(object? sender, EventArgs e)
    {
        _table.Status = TableStatus.Occupied;
        _table.GuestCount = _guestCount;
        _table.OccupiedAt = DateTime.Now;

        MessageBox.Show($"Mở bàn {_table.Id} thành công cho {_guestCount} khách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        TableOpened?.Invoke(this, _table);
    }
}