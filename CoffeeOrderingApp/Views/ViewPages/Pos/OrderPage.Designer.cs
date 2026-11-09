
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public partial class OrderPage
{
    private Panel _pnlLeftContent = null!;
    private Panel _pnlRightSidebar = null!;
    
    // Header controls
    private Button _btnBack = null!;
    private Label _lblTitle = null!;
    private Label _lblSubTitle = null!;
    
    // Sidebar controls
    private FlowLayoutPanel _flpOrderItems = null!;
    private Label _lblSubtotal = null!;
    private Label _lblTotal = null!;
    private Button _btnCheckout = null!;
    private Button _btnClear = null!;

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        SuspendLayout();

        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(1100, 700);

        DoubleBuffered = true;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        Text = "CoffeeOrderingApp - Gọi món";

        ResumeLayout(false);
    }

    public void BuildLayout()
    {
        Controls.Clear();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.CreamBg
        };

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var topBar = BuildTopBar();
        root.Controls.Add(topBar, 0, 0);
        root.SetColumnSpan(topBar, 2);

        _pnlLeftContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.CreamBg,
            Padding = new Padding(30, 18, 25, 15)
        };

        BuildLeftContent();
        root.Controls.Add(_pnlLeftContent, 0, 1);

        _pnlRightSidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.SurfacePaper,
            Padding = new Padding(2, 0, 0, 0)
        };

        BuildRightSidebar();

        var verticalLine = new Panel
        {
            Dock = DockStyle.Left,
            Width = 2,
            BackColor = AppTheme.Colors.InkBorder
        };

        _pnlRightSidebar.Controls.Add(verticalLine);
        verticalLine.BringToFront();

        root.Controls.Add(_pnlRightSidebar, 1, 1);

        Controls.Add(root);
    }
    
    // LEFT CONTENT (DANH SÁCH MÓN ĂN)
    private void BuildLeftContent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = BuildPageHeader();
        var filters = BuildFilterBar();

        var flpProducts = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 10, 5, 10),
            BackColor = Color.Transparent
        };

        flpProducts.Controls.Add(
            BuildProductCard("CF", "Cà phê sữa đá", "25.000đ", Color.FromArgb(218, 196, 172)));

        flpProducts.Controls.Add(
            BuildProductCard("BX", "Bạc xỉu", "29.000đ", Color.FromArgb(245, 224, 194)));

        flpProducts.Controls.Add(
            BuildProductCard("ĐĐ", "Cà phê đen đá", "22.000đ", Color.FromArgb(160, 126, 100), Color.White));

        flpProducts.Controls.Add(
            BuildProductCard("CM", "Cà phê muối", "35.000đ", Color.FromArgb(230, 213, 198)));

        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(filters, 0, 1);
        layout.Controls.Add(flpProducts, 0, 2);

        _pnlLeftContent.Controls.Add(layout);
    }

    private Panel BuildPageHeader()
    {
        var pnl = new Panel 
        { 
            Dock = DockStyle.Fill, 
            Height = 90, 
            BackColor = Color.Transparent 
        };

        _btnBack = new Button
        {
            Text = "←",
            Font = AppTheme.Typography.SemiBold(14F),
            ForeColor = AppTheme.Colors.InkBorder,
            BackColor = AppTheme.Colors.SurfacePaper,
            Size = new Size(46, 46),
            Location = new Point(0, 10),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnBack.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        _lblTitle = new Label
        {
            Text = "Anh/chị gọi gì ạ?",
            Font = new Font("Georgia", 25F, FontStyle.Bold),
            ForeColor = AppTheme.Colors.InkBorder,
            AutoSize = true,
            Location = new Point(62, 5)
        };

        _lblSubTitle = new Label
        {
            Text = "Bàn B01 · Món ngon đang chờ được chọn",
            Font = AppTheme.Typography.Regular(9.5F),
            ForeColor = AppTheme.Colors.TextMuted,
            AutoSize = true,
            Location = new Point(66, 55)
        };

        pnl.Controls.AddRange(new Control[] { _btnBack, _lblTitle, _lblSubTitle });
        return pnl;
    }

    private Panel BuildFilterBar()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        var flpCategories = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 510,
            Height = 50,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = false,
            BackColor = Color.Transparent
        };

        flpCategories.Controls.Add(CreateCategoryButton("Cà phê", true));
        flpCategories.Controls.Add(CreateCategoryButton("Sinh tố", false));
        flpCategories.Controls.Add(CreateCategoryButton("Hướng dương", false));

        var txtSearch = new TextBox
        {
            Width = 220,
            Height = 38,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Font = AppTheme.Typography.Regular(10F),
            ForeColor = AppTheme.Colors.TextMuted,
            BackColor = AppTheme.Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle,
            Text = "⌕  Tìm món..."
        };

        void PositionSearch()
        {
            txtSearch.Location = new Point(pnl.ClientSize.Width - txtSearch.Width - 2, 10);
        }

        pnl.Resize += (s, e) => PositionSearch();

        pnl.Controls.Add(flpCategories);
        pnl.Controls.Add(txtSearch);

        PositionSearch();

        return pnl;
    }

    private Button CreateCategoryButton(string text, bool isActive)
    {
        var btn = new Button
        {
            Text = text,
            Font = AppTheme.Typography.SemiBold(9.5F),
            Size = new Size(110, 40),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 10, 0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 2;
        
        if (isActive)
        {
            btn.BackColor = AppTheme.Colors.RedAccent;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        }
        else
        {
            btn.BackColor = Color.White;
            btn.ForeColor = AppTheme.Colors.InkBorder;
            btn.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        }
        return btn;
    }

    private Panel BuildProductCard(
        string shortName,
        string name,
        string price,
        Color bgColor,
        Color? fgColor = null)
    {
        var card = new Panel
        {
            Size = new Size(400, 194),
            Margin = new Padding(0, 0, 10, 10),
            BackColor = Color.Transparent
        };

        // Shadow
        var shadow = new Panel
        {
            Location = new Point(6, 6),
            Size = new Size(394, 188),
            BackColor = AppTheme.Colors.InkBorder
        };

        // Main card
        var mainCard = new Panel
        {
            Location = Point.Empty,
            Size = new Size(394, 188),
            BackColor = AppTheme.Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Image / color section
        var topColor = new Panel
        {
            Dock = DockStyle.Top,
            Height = 115,
            BackColor = bgColor
        };

        topColor.Paint += (s, e) =>
        {
            TextRenderer.DrawText(
                e.Graphics,
                shortName,
                new Font("Georgia", 23F, FontStyle.Bold),
                topColor.ClientRectangle,
                fgColor ?? Color.FromArgb(125, 91, 65),
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter);
        };

        // Add button (Fix dứt điểm vị trí & căn giữa chuẩn pixel)
        var btnAdd = new Button
        {
            Text = "+",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = Color.White,
            Size = new Size(36, 36),
            Location = new Point(348, 69),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            UseCompatibleTextRendering = true,
            Padding = new Padding(1, 0, 0, 3)
        };

        btnAdd.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        btnAdd.FlatAppearance.BorderSize = 1;
        topColor.Controls.Add(btnAdd);

        // Product information
        var pnlInfo = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.SurfacePaper,
            Padding = new Padding(10, 8, 10, 5)
        };

        var lblName = new Label
        {
            Text = name,
            Font = new Font("Georgia", 11F, FontStyle.Bold),
            ForeColor = AppTheme.Colors.InkBorder,
            Location = new Point(5, 8),
            AutoSize = true
        };

        var lblPrice = new Label
        {
            Text = price,
            Font = AppTheme.Typography.SemiBold(10F),
            ForeColor = AppTheme.Colors.TealPrimary,
            Location = new Point(5, 32),
            AutoSize = true
        };

        pnlInfo.Controls.Add(lblName);
        pnlInfo.Controls.Add(lblPrice);

        mainCard.Controls.Add(pnlInfo);
        mainCard.Controls.Add(topColor);

        card.Controls.Add(shadow);
        card.Controls.Add(mainCard);

        mainCard.BringToFront();

        return card;
    }
    
    // RIGHT SIDEBAR (ĐƠN HÀNG)
    private void BuildRightSidebar()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(20, 10, 18, 0),
            BackColor = AppTheme.Colors.SurfacePaper
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));

        // Header
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Fill
        };

        var lblOrderTitle = new Label
        {
            Text = "Đơn hiện tại",
            Font = new Font("Georgia", 16F, FontStyle.Bold),
            Location = new Point(0, 12),
            AutoSize = true
        };

        var lblOrderSub = new Label
        {
            Text = "Bàn B01 · 3 món",
            Font = AppTheme.Typography.Regular(9F),
            ForeColor = AppTheme.Colors.TextMuted,
            Location = new Point(0, 48),
            AutoSize = true
        };

        _btnClear = new Button
        {
            Text = "🗑",
            Font = new Font("Segoe UI Emoji", 12F),
            Size = new Size(36, 36),
            BackColor = Color.FromArgb(250, 225, 218),
            ForeColor = AppTheme.Colors.RedAccent,
            FlatStyle = FlatStyle.Flat,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(300, 10),
            Cursor = Cursors.Hand
        };
        _btnClear.FlatAppearance.BorderSize = 0;

        pnlHeader.Controls.AddRange(new Control[]
        {
            lblOrderTitle, lblOrderSub, _btnClear
        });

        pnlHeader.Resize += (s, e) =>
        {
            _btnClear.Left = pnlHeader.ClientSize.Width - _btnClear.Width;
        };

        // Order items
        _flpOrderItems = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0),
            BackColor = Color.Transparent
        };

        _flpOrderItems.Controls.Add(BuildOrderItem("Cà phê sữa đá", "25.000đ", "CÀ", 2));
        _flpOrderItems.Controls.Add(BuildOrderItem("Bạc xỉu", "29.000đ", "BẠ", 1));

        // Footer
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.SurfacePaper
        };

        var txtNote = new TextBox
        {
            Text = "✎  Thêm ghi chú cho đơn...",
            Font = AppTheme.Typography.Regular(9F),
            ForeColor = AppTheme.Colors.TextMuted,
            BackColor = AppTheme.Colors.CreamBg,
            BorderStyle = BorderStyle.None,
            Location = new Point(0, 5),
            Height = 40,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblSubText = new Label
        {
            Text = "Tạm tính",
            Location = new Point(0, 65),
            AutoSize = true
        };

        _lblSubtotal = new Label
        {
            Text = "79.000đ",
            Font = AppTheme.Typography.SemiBold(10F),
            Location = new Point(180, 65),
            AutoSize = true
        };

        var lblTotalText = new Label
        {
            Text = "Tổng cộng",
            Font = AppTheme.Typography.Regular(12F),
            Location = new Point(0, 105),
            AutoSize = true
        };

        _lblTotal = new Label
        {
            Text = "79.000đ",
            Font = AppTheme.Typography.SemiBold(16F),
            ForeColor = AppTheme.Colors.TealPrimary,
            Location = new Point(160, 100),
            AutoSize = true
        };

        _btnCheckout = new Button
        {
            Text = "Kiểm tra đơn →",
            Font = AppTheme.Typography.SemiBold(11F),
            ForeColor = Color.White,
            BackColor = AppTheme.Colors.TealPrimary,
            Height = 52,
            Location = new Point(0, 145),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnCheckout.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        _btnCheckout.FlatAppearance.BorderSize = 2;

        pnlFooter.Controls.AddRange(new Control[]
        {
            txtNote, lblSubText, _lblSubtotal,
            lblTotalText, _lblTotal, _btnCheckout
        });

        pnlFooter.Resize += (s, e) =>
        {
            txtNote.Width = pnlFooter.ClientSize.Width;
            _lblSubtotal.Left = pnlFooter.ClientSize.Width - _lblSubtotal.Width;
            _lblTotal.Left = pnlFooter.ClientSize.Width - _lblTotal.Width;
            _btnCheckout.Width = pnlFooter.ClientSize.Width;
        };

        layout.Controls.Add(pnlHeader, 0, 0);
        layout.Controls.Add(_flpOrderItems, 0, 1);
        layout.Controls.Add(pnlFooter, 0, 2);

        _pnlRightSidebar.Controls.Add(layout);
    }

    private Panel BuildOrderItem(string name, string price, string shortName, int qty)
    {
        var pnl = new Panel { Width = 350, Height = 80, Margin = new Padding(0, 0, 0, 10) };
        
        // Icon đại diện tên món
        var pnlIcon = new Label
        {
            Text = shortName,
            Font = AppTheme.Typography.SemiBold(9.5F),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = AppTheme.Colors.TealLightBg,
            Size = new Size(46, 46),
            Location = new Point(0, 12),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblName = new Label 
        { 
            Text = name, 
            Font = AppTheme.Typography.SemiBold(10F), 
            ForeColor = AppTheme.Colors.InkBorder,
            Location = new Point(58, 14), 
            AutoSize = true 
        };

        var lblPrice = new Label 
        { 
            Text = price, 
            Font = AppTheme.Typography.Regular(9F), 
            ForeColor = AppTheme.Colors.TealPrimary, 
            Location = new Point(58, 38), 
            AutoSize = true 
        };

        // Bộ tăng/giảm số lượng 
        var pnlQty = new Panel 
        { 
            Size = new Size(96, 30), 
            Location = new Point(245, 20), 
            BackColor = Color.White, 
            BorderStyle = BorderStyle.FixedSingle 
        };

        var btnMinus = new Button 
        { 
            Text = "−", 
            Font = AppTheme.Typography.Regular(10F), 
            ForeColor = AppTheme.Colors.TextPrimary, 
            BackColor = Color.White, 
            Size = new Size(28, 28), 
            Location = new Point(0, 0), 
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnMinus.FlatAppearance.BorderSize = 0;

        var lblQty = new Label 
        { 
            Text = qty.ToString(), 
            Font = AppTheme.Typography.SemiBold(10F), 
            ForeColor = AppTheme.Colors.InkBorder, 
            Size = new Size(38, 28), 
            Location = new Point(28, 0), 
            TextAlign = ContentAlignment.MiddleCenter 
        };

        var btnPlus = new Button 
        { 
            Text = "+", 
            Font = AppTheme.Typography.Regular(10F), 
            ForeColor = AppTheme.Colors.TealPrimary, 
            BackColor = Color.White, 
            Size = new Size(28, 28), 
            Location = new Point(66, 0), 
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnPlus.FlatAppearance.BorderSize = 0;

        pnlQty.Controls.AddRange(new Control[] { btnMinus, lblQty, btnPlus });

        // Vạch kẻ nét đứt (Dash Line)
        var dash = new Panel 
        { 
            Location = new Point(0, 78), 
            Size = new Size(350, 2) 
        };
        dash.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.LightGray, 1.5f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawLine(pen, 0, 1, dash.Width, 1);
        };

        pnl.Controls.AddRange(new Control[] { pnlIcon, lblName, lblPrice, pnlQty, dash });
        return pnl;
    }

    // TOP BAR
    private Control BuildTopBar()
    {
        var topBar = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Colors.SurfacePaper };
        var line = new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = AppTheme.Colors.InkBorder };

        var pnlLogo = new Panel { Size = new Size(50, 50), Location = new Point(34, 16), BackColor = AppTheme.Colors.TealPrimary };
        pnlLogo.Paint += (s, e) =>
        {
            using var pen = new Pen(AppTheme.Colors.InkBorder, 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlLogo.Width - 1, pnlLogo.Height - 1);
            TextRenderer.DrawText(e.Graphics, "☕", new Font("Segoe UI Emoji", 12F), pnlLogo.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var lblBrand = new Label { Text = "CoffeeOrderingApp", Font = AppTheme.Typography.SemiBold(AppTheme.Typography.Medium), ForeColor = AppTheme.Colors.TealPrimary, AutoSize = true, Location = new Point(95, 29) };

        var btnTabTables = new Button { Text = "⊞  Sơ đồ bàn", Font = AppTheme.Typography.SemiBold(9.5F), ForeColor = AppTheme.Colors.RedAccent, BackColor = Color.Transparent, FlatStyle = FlatStyle.Flat, Location = new Point(320, 18), Size = new Size(130, 48), Cursor = Cursors.Hand };
        btnTabTables.FlatAppearance.BorderSize = 0;
        var redTabIndicator = new Panel { Location = new Point(328, 76), Size = new Size(110, 4), BackColor = AppTheme.Colors.RedAccent };

        var btnTabHistory = new Button { Text = "📋  Đơn của tôi", Font = AppTheme.Typography.Regular(9.5F), ForeColor = AppTheme.Colors.TextMuted, FlatStyle = FlatStyle.Flat, Location = new Point(460, 18), Size = new Size(145, 48), Cursor = Cursors.Hand };
        btnTabHistory.FlatAppearance.BorderSize = 0;

        var pnlUser = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.Transparent };
        var avatarCircle = new Label { Text = "NM", Font = AppTheme.Typography.SemiBold(8.5F), ForeColor = AppTheme.Colors.TealPrimary, BackColor = AppTheme.Colors.TealLightBg, Size = new Size(44, 44), Location = new Point(10, 17), TextAlign = ContentAlignment.MiddleCenter };
        avatarCircle.Paint += (s, e) => 
        { 
            using var pen = new Pen(AppTheme.Colors.InkBorder, 1.5f); 
            e.Graphics.DrawEllipse(pen, 1, 1, avatarCircle.Width - 3, avatarCircle.Height - 3); 
        };
        var lblUser = new Label { Text = "Nguyễn Ngọc Mai", Font = AppTheme.Typography.SemiBold(8.5F), ForeColor = AppTheme.Colors.InkBorder, Location = new Point(66, 17), AutoSize = true };
        var lblRoleBadge = new Label { Text = "Thành viên Bạc", Font = AppTheme.Typography.Regular(7.5F), ForeColor = AppTheme.Colors.TealPrimary, BackColor = Color.FromArgb(220, 235, 230), Size = new Size(90, 18), Location = new Point(66, 39), TextAlign = ContentAlignment.MiddleCenter };
        var btnLogout = new Button { Text = "➔", Font = AppTheme.Typography.SemiBold(10F), Size = new Size(36, 36), Location = new Point(250, 22), FlatStyle = FlatStyle.Flat, BackColor = AppTheme.Colors.SurfacePaper, Cursor = Cursors.Hand };
        btnLogout.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;

        pnlUser.Controls.AddRange(new Control[] { avatarCircle, lblUser, lblRoleBadge, btnLogout });
        topBar.Controls.AddRange(new Control[] { pnlLogo, lblBrand, btnTabTables, redTabIndicator, btnTabHistory, pnlUser, line });

        return topBar;
    }
}