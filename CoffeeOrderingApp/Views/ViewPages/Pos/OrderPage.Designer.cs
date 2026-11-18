#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public partial class OrderPage
{
    private Panel _pnlLeftContent = null!;
    private Panel _pnlRightSidebar = null!;

    private FlowLayoutPanel _flpCategories = null!;
    private FlowLayoutPanel _flpProducts = null!;
    private TextBox _txtSearch = null!;

    // Header controls
    private Button _btnBack = null!;
    private Label _lblTitle = null!;

    // Sidebar controls
    private Label _lblOrderSubtitle = null!;
    private FlowLayoutPanel _flpOrderItems = null!;
    private Label _lblSubtotal = null!;
    private Label _lblTotal = null!;
    private Button _btnCheckout = null!;
    private Button _btnClear = null!;
    private TextBox _txtNote = null!;

    private static Font ThemeFont(float size, bool bold = false) =>
        bold ? AppTheme.Typography.SemiBold(size) : AppTheme.Typography.Regular(size);

    private void InitializeComponent()
    {
        SuspendLayout();
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        ResumeLayout(false);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.CreamBg
        };

        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _pnlLeftContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.CreamBg,
            Padding = new Padding(30, 18, 25, 15)
        };

        BuildLeftContent();
        root.Controls.Add(_pnlLeftContent, 0, 0);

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

        root.Controls.Add(_pnlRightSidebar, 1, 0);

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

        _flpProducts = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(0, 10, 5, 10),
            BackColor = Color.Transparent
        };

        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(filters, 0, 1);
        layout.Controls.Add(_flpProducts, 0, 2);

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
            Font = ThemeFont(14F, bold: true),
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
            Font = ThemeFont(25F, bold: true),
            ForeColor = AppTheme.Colors.InkBorder,
            AutoSize = true,
            Location = new Point(62, 5)
        };
        
        pnl.Controls.AddRange(new Control[] { _btnBack, _lblTitle });

        
        return pnl;
    }

    private Panel BuildFilterBar()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };

        _flpCategories = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 510,
            AutoScroll = true,
            Height = 50,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _txtSearch = new TextBox
        {
            Width = 220,
            Height = 38,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Font = ThemeFont(10F),
            ForeColor = AppTheme.Colors.TextMuted,
            BackColor = AppTheme.Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Tìm món..."
        };

        void PositionSearch()
        {
            _txtSearch.Location = new Point(
                pnl.ClientSize.Width - _txtSearch.Width - 2, 10);
            _flpCategories.Width = Math.Max(0, _txtSearch.Left - 10);
        }

        pnl.Resize += (s, e) => PositionSearch();

        pnl.Controls.Add(_flpCategories);
        pnl.Controls.Add(_txtSearch);

        PositionSearch();

        return pnl;
    }

    private Button CreateCategoryButton(string text, bool isActive)
    {
        var btn = new Button
        {
            Text = text,
            Font = ThemeFont(9.5F, bold: true),
            Size = new Size(110, 40),
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, 10, 0),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 2;

        if (isActive)
        {
            btn.BackColor = AppTheme.Colors.RedAccent;
            btn.ForeColor = AppTheme.Colors.Surface;
            btn.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        }
        else
        {
            btn.BackColor = AppTheme.Colors.Surface;
            btn.ForeColor = AppTheme.Colors.InkBorder;
            btn.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        }
        return btn;
    }

    private Panel BuildProductCard(
        string shortName,
        string name,
        string price,
        Image? productImage,
        Action addProduct)
    {
        var card = new Panel
        {
            Size = new Size(400, 390),
            Margin = new Padding(0, 0, 10, 12),
            BackColor = Color.Transparent
        };

        // Main card
        var mainCard = new Panel
        {
            Location = Point.Empty,
            Size = new Size(394, 384),
            BackColor = AppTheme.Colors.SurfacePaper,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Image / color section (tăng chiều cao lên 310px gần chuẩn tỉ lệ 1:1 với chiều rộng 394px để không bị cắt mất đầu ly nước)
        var topColor = new Panel
        {
            Dock = DockStyle.Top,
            Height = 310,
            BackColor = productImage != null ? AppTheme.Colors.CreamBg : AppTheme.Colors.RedAccent
        };

        if (productImage != null)
        {
            topColor.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                int destW = topColor.ClientSize.Width;
                int destH = topColor.ClientSize.Height;
                if (destW <= 0 || destH <= 0) return;

                // Vẽ ảnh kiểu Center-Crop (Cover) để phủ kín khung ảnh hoặc Zoom mượt
                float scale = Math.Max((float)destW / productImage.Width, (float)destH / productImage.Height);
                int drawW = (int)Math.Ceiling(productImage.Width * scale);
                int drawH = (int)Math.Ceiling(productImage.Height * scale);
                int drawX = (destW - drawW) / 2;
                int drawY = (destH - drawH) / 2;

                g.DrawImage(productImage, new Rectangle(drawX, drawY, drawW, drawH));
            };
        }
        else
        {
            var lblInitials = new Label
            {
                Text = shortName,
                Font = ThemeFont(22F, bold: true),
                ForeColor = AppTheme.Colors.Surface,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            topColor.Controls.Add(lblInitials);
        }

        // Add button
        var btnAdd = new Button
        {
            Text = "+",
            Font = ThemeFont(16F, bold: true),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = AppTheme.Colors.Surface,
            Size = new Size(36, 36),
            Location = new Point(348, 264),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,

            UseCompatibleTextRendering = true,
            Padding = new Padding(1, 0, 0, 3)
        };

        btnAdd.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        btnAdd.FlatAppearance.BorderSize = 1;
        btnAdd.Click += (_, _) => addProduct();
        topColor.Controls.Add(btnAdd);
        btnAdd.BringToFront();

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
            Font = ThemeFont(11F, bold: true),
            ForeColor = AppTheme.Colors.InkBorder,
            Location = new Point(5, 8),
            AutoSize = true
        };

        var lblPrice = new Label
        {
            Text = price,
            Font = ThemeFont(10F, bold: true),
            ForeColor = AppTheme.Colors.TealPrimary,
            Location = new Point(5, 34),
            AutoSize = true
        };

        pnlInfo.Controls.Add(lblName);
        pnlInfo.Controls.Add(lblPrice);

        mainCard.Controls.Add(pnlInfo);
        mainCard.Controls.Add(topColor);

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
            Font = ThemeFont(16F, bold: true),
            Location = new Point(0, 10),
            AutoSize = true
        };

        _lblOrderSubtitle = new Label
        {
            Text = "0 món đã chọn",
            Font = ThemeFont(9F),
            ForeColor = AppTheme.Colors.TextMuted,
            Location = new Point(2, 48),
            AutoSize = true
        };

        _btnClear = new Button
        {
            Text = "🗑",
            Size = new Size(36, 36),
            BackColor = AppTheme.Colors.PrimaryLight,
            ForeColor = AppTheme.Colors.RedAccent,
            FlatStyle = FlatStyle.Flat,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(300, 10),
            Cursor = Cursors.Hand
        };

        _btnClear.FlatAppearance.BorderSize = 0;

        pnlHeader.Controls.AddRange(new Control[]
        {
            lblOrderTitle, _lblOrderSubtitle, _btnClear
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

        // Footer
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppTheme.Colors.SurfacePaper
        };

        _txtNote = new TextBox
        {
            PlaceholderText = "Thêm ghi chú cho đơn...",
            Font = ThemeFont(9F),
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
            Text = "0 đ",
            Font = ThemeFont(10F, bold: true),
            Location = new Point(180, 65),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        var lblTotalText = new Label
        {
            Text = "Tổng cộng",
            Font = ThemeFont(12F),
            Location = new Point(0, 105),
            AutoSize = true
        };

        _lblTotal = new Label
        {
            Text = "0 đ",
            Font = ThemeFont(16F, bold: true),
            ForeColor = AppTheme.Colors.TealPrimary,
            Location = new Point(160, 100),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        _btnCheckout = new Button
        {
            Text = "Kiểm tra đơn →",
            Font = ThemeFont(11F, bold: true),
            ForeColor = AppTheme.Colors.Surface,
            BackColor = AppTheme.Colors.TealPrimary,
            Height = 52,
            Location = new Point(0, 145),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        _btnCheckout.FlatAppearance.BorderColor =
            AppTheme.Colors.InkBorder;

        _btnCheckout.FlatAppearance.BorderSize = 2;

        pnlFooter.Controls.AddRange(new Control[]
        {
            _txtNote, lblSubText, _lblSubtotal,
            lblTotalText, _lblTotal, _btnCheckout
        });

        void PositionFooter()
        {
            _txtNote.Width = pnlFooter.ClientSize.Width;
            _lblSubtotal.Left = pnlFooter.ClientSize.Width - _lblSubtotal.Width;
            _lblTotal.Left = pnlFooter.ClientSize.Width - _lblTotal.Width;
            _btnCheckout.Width = pnlFooter.ClientSize.Width;
        }

        pnlFooter.Resize += (_, _) => PositionFooter();
        _lblSubtotal.SizeChanged += (_, _) => PositionFooter();
        _lblTotal.SizeChanged += (_, _) => PositionFooter();
        PositionFooter();

        layout.Controls.Add(pnlHeader, 0, 0);
        layout.Controls.Add(_flpOrderItems, 0, 1);
        layout.Controls.Add(pnlFooter, 0, 2);

        _pnlRightSidebar.Controls.Add(layout);
    }

    private Panel BuildOrderItem(
        string name, string price, string shortName, Image? productImage, int qty, Action decrease, Action increase)
    {
        var pnl = new Panel { Height = 80, Margin = new Padding(0, 0, 0, 10) };

        // Icon / ảnh thu nhỏ đại diện món
        Control pnlIcon;
        if (productImage != null)
        {
            var pic = new Panel
            {
                Size = new Size(46, 46),
                Location = new Point(0, 12),
                BackColor = AppTheme.Colors.TealLightBg,
                BorderStyle = BorderStyle.FixedSingle
            };
            pic.Paint += (s, e) =>
            {
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                int w = pic.ClientSize.Width;
                int h = pic.ClientSize.Height;
                if (w > 0 && h > 0)
                {
                    e.Graphics.DrawImage(productImage, new Rectangle(0, 0, w, h));
                }
            };
            pnlIcon = pic;
        }
        else
        {
            pnlIcon = new Label
            {
                Text = shortName,
                Font = ThemeFont(9.5F, bold: true),
                ForeColor = AppTheme.Colors.TealPrimary,
                BackColor = AppTheme.Colors.TealLightBg,
                Size = new Size(46, 46),
                Location = new Point(0, 12),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        var lblName = new Label
        {
            Text = name,
            Font = ThemeFont(10F, bold: true),
            ForeColor = AppTheme.Colors.InkBorder,
            Location = new Point(58, 14),
            Height = 22,
            AutoEllipsis = true
        };

        var lblPrice = new Label
        {
            Text = price,
            Font = ThemeFont(9F),
            ForeColor = AppTheme.Colors.TealPrimary,
            Location = new Point(58, 38),
            AutoSize = true
        };

        // Bộ tăng/giảm số lượng
        var pnlQty = new Panel
        {
            Size = new Size(96, 30),
            BackColor = AppTheme.Colors.Surface,
            BorderStyle = BorderStyle.FixedSingle
        };

        var btnMinus = new Button
        {
            Text = "−",
            Font = ThemeFont(10F),
            ForeColor = AppTheme.Colors.TextPrimary,
            BackColor = AppTheme.Colors.Surface,
            Size = new Size(28, 28),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnMinus.FlatAppearance.BorderSize = 0;
        btnMinus.Click += (_, _) => decrease();

        var lblQty = new Label
        {
            Text = qty.ToString(),
            Font = ThemeFont(10F, bold: true),
            ForeColor = AppTheme.Colors.InkBorder,
            Size = new Size(38, 28),
            Location = new Point(28, 0),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnPlus = new Button
        {
            Text = "+",
            Font = ThemeFont(10F),
            ForeColor = AppTheme.Colors.TealPrimary,
            BackColor = AppTheme.Colors.Surface,
            Size = new Size(28, 28),
            Location = new Point(66, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnPlus.FlatAppearance.BorderSize = 0;
        btnPlus.Click += (_, _) => increase();

        pnlQty.Controls.AddRange(new Control[] { btnMinus, lblQty, btnPlus });

        var dash = new Panel
        {
            Location = new Point(0, 78),
            Size = new Size(350, 2)
        };

        dash.Paint += (s, e) =>
        {
            using var pen = new Pen(AppTheme.Colors.Border, 1.5f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawLine(pen, 0, 1, dash.Width, 1);
        };

        pnl.Controls.AddRange(new Control[] { pnlIcon, lblName, lblPrice, pnlQty, dash });

        void PositionRow()
        {
            pnl.Width = Math.Max(1, _flpOrderItems.ClientSize.Width -
                _flpOrderItems.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
            pnlQty.Location = new Point(Math.Max(0, pnl.Width - pnlQty.Width), 20);
            lblName.Width = Math.Max(0, pnlQty.Left - lblName.Left - 5);
            dash.Width = pnl.Width;
        }

        _flpOrderItems.SizeChanged += ResizeRow;
        pnl.Disposed += (_, _) => _flpOrderItems.SizeChanged -= ResizeRow;
        PositionRow();
        return pnl;

        void ResizeRow(object? sender, EventArgs e) => PositionRow();
    }
}
