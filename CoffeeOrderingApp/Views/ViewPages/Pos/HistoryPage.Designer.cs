using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.POS;

public partial class HistoryPage
{
    private const int HeaderHeight = 46;
    private const int RowHeight = 53;

    private static readonly string[] Headers =
        { "Mã hóa đơn", "Ngày & giờ", "Bàn", "Tổng tiền", "Thanh toán", "" };

    private static readonly string[][] SampleOrders =
    {
        new[] { "#MM-1048", "20/05/2025 · 14:50", "B01", "71.000đ", "Tiền mặt", "" },
        new[] { "#MM-1047", "20/05/2025 · 14:35", "B07", "128.000đ", "Chuyển khoản", "" },
        new[] { "#MM-1046", "19/05/2025 · 13:58", "B04", "96.000đ", "Thẻ", "" },
        new[] { "#MM-1045", "18/05/2025 · 13:42", "B02", "54.000đ", "Tiền mặt", "" },
        new[] { "#MM-1044", "17/05/2025 · 12:20", "B11", "215.000đ", "Chuyển khoản", "" }
    };

    private static readonly int OrderTableHeight = HeaderHeight + SampleOrders.Length * RowHeight + 8;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = AppTheme.Colors.PageCream;

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(44, 28, 44, 24),
            BackColor = AppTheme.Colors.PageCream
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 1,
            RowCount = 4,
            Height = 48 + 38 + 82 + OrderTableHeight,
            Margin = Padding.Empty,
            BackColor = AppTheme.Colors.PageCream
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, OrderTableHeight));

        layout.Controls.Add(CreateLabel("Đơn của tôi", AppTheme.Typography.Display(26F), AppTheme.Colors.InkBorder), 0, 0);
        layout.Controls.Add(CreateLabel("Xem lại những lần bạn đã ghé quán",
            AppTheme.Typography.Regular(10.5F), AppTheme.Colors.TextMuted), 0, 1);
        layout.Controls.Add(BuildFilters(), 0, 2);
        layout.Controls.Add(BuildOrderTable(), 0, 3);

        content.Controls.Add(layout);
        Controls.Add(content);

        ResumeLayout(true);
    }

    private Control BuildFilters()
    {
        var filters = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = false
        };
        var inputFont = AppTheme.Typography.Regular(10F);
        var period = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top,
            Font = inputFont,
            BackColor = AppTheme.Colors.PaperCream,
            ForeColor = AppTheme.Colors.TextMuted
        };
        period.Items.Add("Tất cả");
        period.SelectedIndex = 0;

        var periodBox = new Panel
        {
            Size = new Size(164, 44),
            BackColor = AppTheme.Colors.PaperCream,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(36, 8, 8, 0),
            Margin = new Padding(0, 0, 12, 0)
        };
        periodBox.Controls.Add(period);
        periodBox.Paint += (_, e) =>
        {
            AppTheme.Drawing.Quality(e.Graphics);
            using var pen = new Pen(AppTheme.Colors.TextMuted, 1.5F);
            e.Graphics.DrawRectangle(pen, 13, 14, 15, 14);
            e.Graphics.DrawLine(pen, 13, 19, 28, 19);
            e.Graphics.DrawLine(pen, 17, 12, 17, 17);
            e.Graphics.DrawLine(pen, 24, 12, 24, 17);
        };

        var searchBox = new Panel
        {
            Size = new Size(365, 44),
            BackColor = AppTheme.Colors.PaperCream,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(35, 11, 12, 0),
            Margin = new Padding(0, 0, 12, 0)
        };
        searchBox.Controls.Add(new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Tìm mã hóa đơn, tên bàn...",
            BorderStyle = BorderStyle.None,
            BackColor = AppTheme.Colors.PaperCream,
            ForeColor = AppTheme.Colors.InkBorder,
            Font = inputFont
        });

        searchBox.Paint += (_, e) =>
        {
            AppTheme.Drawing.Quality(e.Graphics);
            using var pen = new Pen(AppTheme.Colors.TextMuted, 1.5F);
            e.Graphics.DrawEllipse(pen, 13, 13, 11, 11);
            e.Graphics.DrawLine(pen, 22, 22, 27, 27);
        };

        var filter = new Button
        {
            Text = "Lọc đơn hàng",
            Size = new Size(154, 51),
            Margin = Padding.Empty,
            Font = AppTheme.Typography.SemiBold(10.5F),
            BackColor = AppTheme.Colors.PageCream,
            ForeColor = AppTheme.Colors.InkBorder,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        filter.FlatAppearance.BorderSize = 2;
        filter.FlatAppearance.BorderColor = AppTheme.Colors.InkBorder;
        filter.FlatAppearance.MouseOverBackColor = AppTheme.Colors.PageCream;
        filter.FlatAppearance.MouseDownBackColor = AppTheme.Colors.PageCream;
        filters.Controls.AddRange(new Control[] { periodBox, searchBox, filter });
        return filters;
    }

    private Control BuildOrderTable()
    {
        var frame = new Panel
        {
            Dock = DockStyle.Top,
            Height = OrderTableHeight,
            Padding = new Padding(2, 2, 8, 8),
            Margin = Padding.Empty,
            BackColor = AppTheme.Colors.PageCream
        };
        frame.Paint += (_, e) =>
        {
            AppTheme.Drawing.Quality(e.Graphics);
            if (frame.ClientSize.Width > 8 && frame.ClientSize.Height > 8)
            {
                AppTheme.Drawing.Box(e.Graphics, new RectangleF(0, 0, frame.ClientSize.Width - 6,
                    frame.ClientSize.Height - 6), AppTheme.Colors.PaperCream, 2, 6, 4);
            }
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            ColumnCount = Headers.Length,
            RowCount = SampleOrders.Length + 1,
            BackColor = AppTheme.Colors.PaperCream
        };
        foreach (float width in new[] { 19.5F, 25.5F, 10.5F, 17.5F, 20F, 7F })
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));

        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, HeaderHeight));
        foreach (var _ in SampleOrders)
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / SampleOrders.Length));

        var headerFont = AppTheme.Typography.SemiBold(8.5F);
        var regularFont = AppTheme.Typography.Regular(10F);
        var boldFont = AppTheme.Typography.SemiBold(10F);

        for (int column = 0; column < Headers.Length; column++)
        {
            var heading = CreateCell(Headers[column], headerFont, AppTheme.Colors.TextMuted);
            heading.BackColor = AppTheme.Colors.FloorCream;
            grid.Controls.Add(heading, column, 0);
        }

        for (int row = 0; row < SampleOrders.Length; row++)
        {
            for (int column = 0; column < Headers.Length - 1; column++)
            {
                var font = column is 0 or 3 ? boldFont : regularFont;
                var color = column == 0 ? AppTheme.Colors.TealPrimary : AppTheme.Colors.InkBorder;
                grid.Controls.Add(CreateCell(SampleOrders[row][column], font, color), column, row + 1);
            }

            var eye = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            eye.Paint += (_, e) => DrawEye(e.Graphics, eye.ClientSize);
            grid.Controls.Add(eye, Headers.Length - 1, row + 1);
        }

        frame.Controls.Add(grid);
        return frame;
    }

    private static Label CreateLabel(string text, Font font, Color color) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        Dock = DockStyle.Fill,
        Margin = Padding.Empty,
        TextAlign = ContentAlignment.MiddleLeft,
        AutoEllipsis = true
    };

    private static Label CreateCell(string text, Font font, Color color)
    {
        var cell = CreateLabel(text, font, color);
        cell.Padding = new Padding(18, 0, 4, 0);
        cell.Paint += (_, e) => DrawRowRule(e.Graphics, cell.ClientSize);
        return cell;
    }

    private static void DrawRowRule(Graphics graphics, Size size)
    {
        using var pen = new Pen(AppTheme.Colors.InkBorder) { DashStyle = DashStyle.Dot };
        graphics.DrawLine(pen, 0, size.Height - 1, size.Width, size.Height - 1);
    }

    private static void DrawEye(Graphics graphics, Size size)
    {
        DrawRowRule(graphics, size);
        AppTheme.Drawing.Quality(graphics);
        using var pen = new Pen(AppTheme.Colors.TealPrimary, 1.5F);
        float x = size.Width / 2F, y = size.Height / 2F;
        using var path = new GraphicsPath();
        path.AddBezier(x - 9, y, x - 4, y - 8, x + 4, y - 8, x + 9, y);
        path.AddBezier(x + 9, y, x + 4, y + 8, x - 4, y + 8, x - 9, y);
        path.CloseFigure();
        graphics.DrawPath(pen, path);
        graphics.DrawEllipse(pen, x - 2.5F, y - 2.5F, 5, 5);
    }

}
