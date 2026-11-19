using System.Drawing.Drawing2D;
using System.Globalization;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.Admin.Controls;

// Chỉ control biểu đồ tự vẽ; trang Dashboard dùng các control WinForms chuẩn.
public sealed class RevenueChart : Control
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private decimal[] _hourlyRevenue = new decimal[24];
    private string? _message = "Chưa có doanh thu hôm nay";

    public RevenueChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = AppTheme.Colors.SurfacePaper;
        AccessibleName = "Biểu đồ doanh thu theo 24 giờ";
    }

    public void SetRevenue(IReadOnlyList<decimal> values)
    {
        // Sao chép dữ liệu; cố định 24 giờ, không để cột âm vượt vùng biểu đồ.
        _hourlyRevenue = new decimal[24];
        for (int i = 0; i < Math.Min(24, values.Count); i++)
            _hourlyRevenue[i] = Math.Max(0m, values[i]);
        _message = _hourlyRevenue.All(v => v == 0) ? "Chưa có doanh thu hôm nay" : null;
        AccessibleDescription = _message ?? "Doanh thu hôm nay: "
            + string.Join("; ", _hourlyRevenue.Select((v, i) => $"{i:00}:00 {v.ToString("N0", Vietnamese)}đ"));
        Invalidate();
    }

    public void SetMessage(string message)
    {
        _hourlyRevenue = new decimal[24];
        _message = message;
        AccessibleDescription = message;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float scale = DeviceDpi / 96f;
        decimal maximum = Math.Max(1000m, _hourlyRevenue.Max());
        decimal unit = maximum >= 1_000_000_000m ? 1_000_000_000m
            : maximum >= 1_000_000m ? 1_000_000m : 1000m;
        string unitText = unit == 1_000_000_000m ? "Tỷ đ" : unit == 1_000_000m ? "Triệu đ" : "Nghìn đ";
        string topTick = (maximum / unit).ToString("0.##", Vietnamese);
        float left = Math.Max(52 * scale, TextRenderer.MeasureText(topTick, Font).Width + 12 * scale);
        float lineHeight = Font.GetHeight(g);
        var plot = new RectangleF(left, lineHeight + 16 * scale,
            Width - left - 20 * scale, Height - lineHeight * 3 - 32 * scale);
        if (plot.Width < 24 * scale || plot.Height < 20 * scale) return;

        using var grid = new Pen(Color.FromArgb(237, 240, 238));
        using var muted = new SolidBrush(AppTheme.Colors.TextMuted);
        using var bar = new SolidBrush(AppTheme.Colors.TealPrimary);
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(unitText, Font, muted, new PointF(0, 0));
        for (int i = 0; i <= 4; i++)
        {
            float y = plot.Top + plot.Height * i / 4;
            g.DrawLine(grid, plot.Left, y, plot.Right, y);
            string label = (maximum / unit * (4 - i) / 4).ToString("0.##", Vietnamese);
            g.DrawString(label, Font, muted,
                new RectangleF(0, y - lineHeight / 2, left - 8 * scale, lineHeight + 2), right);
        }
        float slot = plot.Width / 24;
        float width = Math.Min(36 * scale, slot * .6f);
        int labelStep = plot.Width < 480 * scale ? 6 : 3;
        for (int i = 0; i < 24; i++)
        {
            float height = plot.Height * (float)(_hourlyRevenue[i] / maximum);
            float x = plot.Left + slot * (i + .5f);
            g.FillRectangle(bar, x - width / 2, plot.Bottom - height, width, height);
            if (i % labelStep == 0)
                g.DrawString($"{i:00}:00", Font, muted,
                    new RectangleF(x - 28 * scale, plot.Bottom + 8 * scale, 56 * scale, lineHeight + 4 * scale), center);
        }
        if (_message != null) g.DrawString(_message, Font, muted, plot, center);
    }
}
