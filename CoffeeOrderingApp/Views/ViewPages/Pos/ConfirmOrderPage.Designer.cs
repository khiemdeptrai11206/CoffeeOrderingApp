#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;
using static CoffeeOrderingApp.Utils.AppTheme.Colors;

namespace CoffeeOrderingApp.Views.POS;

partial class ConfirmOrderPage
{
    private IContainer? components = null;

    private Button _btnBack = null!;
    private Button _btnSaveAndSend = null!;
    private FlowLayoutPanel _flpItems = null!;

    // Cac nhan hien thi du lieu dong
    private Label _lblItemCount = null!;
    private Label _lblTableValue = null!;
    private Label _lblGuestValue = null!;
    private Label _lblStaffValue = null!;
    private Label _lblTimeValue = null!;
    private Label _lblTotalValue = null!;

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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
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

        var pnlDetailsCard = CreateCard();
        pnlDetailsCard.Dock = DockStyle.Fill;
        pnlDetailsCard.Margin = new Padding(0, 0, 16, 12);
        pnlDetailsCard.Padding = new Padding(24, 14, 32, 16);
        BuildOrderDetailsCard(pnlDetailsCard);

        var pnlSummaryCard = CreateCard();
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

    private static Panel CreateCard() => new()
    {
        BackColor = SurfacePaper,
        BorderStyle = BorderStyle.FixedSingle
    };

    // ==================== HEADER ====================
    private Panel BuildPageHeader()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };

        _btnBack = new Button
        {
            Text = "\u2190",
            Font = AppTheme.Typography.SemiBold(13F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(44, 44),
            Location = new Point(0, 12),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        _btnBack.FlatAppearance.BorderColor = InkBorder;
        _btnBack.FlatAppearance.BorderSize = 2;

        var lblTitle = new Label
        {
            Text = "Xac nhan don hang",
            Font = AppTheme.Typography.Display(24F),
            ForeColor = InkBorder,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(62, 2)
        };

        var lblSub = new Label
        {
            Text = "Kiem tra lai truoc khi gui mon",
            Font = AppTheme.Typography.Regular(9.5F),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(66, 50)
        };

        pnl.Controls.AddRange(new Control[] { _btnBack, lblTitle, lblSub });
        return pnl;
    }

    // ==================== LEFT CARD: CHI TIET MON ====================
    private void BuildOrderDetailsCard(Panel card)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        var dividerTop = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Border
        };

        var lblHeader = new Label
        {
            Text = "Chi tiet mon",
            Font = AppTheme.Typography.Display(15F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            AutoSize = true,
            Location = new Point(0, 4)
        };

        _lblItemCount = new Label
        {
            Text = "0 mon",
            Font = AppTheme.Typography.Regular(10F),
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

        layout.Controls.Add(pnlHeader, 0, 0);
        layout.Controls.Add(_flpItems, 0, 1);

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
        int index, string name, string note, int quantity, string totalPrice, int width = 640, Action? onDelete = null)
    {
        var row = new Panel
        {
            Size = new Size(width, 92),
            BackColor = SurfacePaper,
            Margin = Padding.Empty
        };

        var badge = new Label
        {
            Text = index.ToString(),
            Font = AppTheme.Typography.SemiBold(9.5F),
            ForeColor = TealPrimary,
            BackColor = TealLightBg,
            Size = new Size(32, 32),
            Location = new Point(2, 26),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblName = new Label
        {
            Text = name,
            Font = AppTheme.Typography.SemiBold(10.5F),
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
            Font = AppTheme.Typography.Regular(9F),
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
            Font = AppTheme.Typography.SemiBold(9.5F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(40, 22),
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(0, 32)
        };

        var lblPrice = new Label
        {
            Text = totalPrice,
            Font = AppTheme.Typography.SemiBold(10.5F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Size = new Size(104, 22),
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(0, 32)
        };

        var btnDelete = CreateActionButton("Xóa", DeleteSoftBg, RedAccent);
        if (onDelete != null)
        {
            btnDelete.Click += (_, _) => onDelete();
        }

        var bottomDivider = new Panel
        {
            Location = new Point(0, 90),
            Size = new Size(width, 1),
            BackColor = Border
        };

        row.Controls.AddRange(new Control[]
        {
            badge, lblName, lblNote, lblQty, lblPrice, btnDelete, bottomDivider
        });

        void LayoutRow()
        {
            int w = row.Width;

            btnDelete.Location = new Point(Math.Max(0, w - 56), 31);

            lblPrice.Location = new Point(Math.Max(0, w - 166), 32);
            lblQty.Location = new Point(Math.Max(0, w - 210), 32);

            int textWidth = Math.Max(60, w - 260);
            lblName.Width = textWidth;
            lblNote.Width = textWidth;

            bottomDivider.Width = Math.Max(1, w - 1);
        }

        row.Resize += (_, _) => LayoutRow();
        LayoutRow();

        return row;
    }

    private static Button CreateActionButton(string text, Color backColor, Color foreColor)
    {
        var btn = new Button
        {
            Text = text,
            Font = AppTheme.Typography.SemiBold(8.5F),
            ForeColor = foreColor,
            BackColor = backColor,
            Size = new Size(50, 30),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Margin = Padding.Empty
        };
        btn.FlatAppearance.BorderColor = foreColor;
        btn.FlatAppearance.BorderSize = 1;
        return btn;
    }

    private void BuildOrderSummaryCard(Panel card)
    {
        var tbl = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10,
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
            Font = AppTheme.Typography.Display(15F),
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

        var pnlDivider = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SurfacePaper,
            Margin = Padding.Empty,
            Padding = new Padding(0, 12, 0, 0)
        };
        pnlDivider.Controls.Add(new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = Border
        });
        tbl.Controls.Add(pnlDivider, 0, 5);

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
            Font = AppTheme.Typography.Regular(11.5F),
            ForeColor = InkBorder,
            BackColor = SurfacePaper,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft
        };
        _lblTotalValue = new Label
        {
            Text = "0d",
            Font = AppTheme.Typography.SemiBold(19F),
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
            Font = AppTheme.Typography.SemiBold(10.5F),
            ForeColor = Surface,
            BackColor = TealPrimary,
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 0, 4)
        };
        _btnSaveAndSend.FlatAppearance.BorderColor = InkBorder;
        _btnSaveAndSend.FlatAppearance.BorderSize = 2;
        _btnSaveAndSend.FlatAppearance.MouseOverBackColor = TealHover;
        _btnSaveAndSend.FlatAppearance.MouseDownBackColor = TealPressed;
        tbl.Controls.Add(_btnSaveAndSend, 0, 8);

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
            Font = AppTheme.Typography.Regular(10F),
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
            Font = AppTheme.Typography.SemiBold(10F),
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
}
