using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CoffeeOrderingApp.Views.POS;

public static class Ui
{
    public static readonly Color Teal = Color.FromArgb(31, 111, 107);        // #1f6f6b
    public static readonly Color Red = Color.FromArgb(200, 69, 45);          // #c8452d
    public static readonly Color Mustard = Color.FromArgb(227, 167, 47);     // #e3a72f
    public static readonly Color Ink = Color.FromArgb(27, 27, 27);           // #1b1b1b
    public static readonly Color Paper = Color.FromArgb(255, 250, 240);      // #fffaf0
    public static readonly Color Page = Color.FromArgb(244, 235, 217);       // #f4ebd9
    public static readonly Color FloorCream = Color.FromArgb(239, 227, 202); // #efe3ca
    public static readonly Color FloorTealTint = Color.FromArgb(225, 219, 195);
    public static readonly Color FloorRedTint = Color.FromArgb(237, 218, 193);
    public static readonly Color TabTrack = Color.FromArgb(232, 217, 190);   // #e8d9be
    public static readonly Color TealSoft = Color.FromArgb(215, 231, 223);   // #d7e7df
    public static readonly Color Muted = Color.FromArgb(129, 118, 110);      // #81766e

    private static readonly Lazy<HashSet<string>> Installed = new(() =>
    {
        using var fc = new InstalledFontCollection();
        return new HashSet<string>(fc.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
    });

    private static string Pick(string preferred, string fallback) =>
        Installed.Value.Contains(preferred) ? preferred : fallback;

    public static string DisplayFamily => Pick("Playfair Display", "Georgia");

    public static string BodyFamily => Pick("Be Vietnam Pro", "Segoe UI");

    public static Font Display(float pt, FontStyle style = FontStyle.Bold) =>
        new(DisplayFamily, pt, style, GraphicsUnit.Point);

    public static Font Body(float pt, FontStyle style = FontStyle.Regular) =>
        new(BodyFamily, pt, style, GraphicsUnit.Point);

    public static void Quality(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
    }

    private static StringFormat MakeFormat(StringAlignment h, StringAlignment v)
    {
        var sf = (StringFormat)StringFormat.GenericTypographic.Clone();
        sf.Alignment = h;
        sf.LineAlignment = v;
        sf.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
        sf.Trimming = StringTrimming.None;
        return sf;
    }

    public static void Text(Graphics g, string s, Font f, Color c, RectangleF r,
        StringAlignment h = StringAlignment.Near, StringAlignment v = StringAlignment.Center)
    {
        using var sf = MakeFormat(h, v);
        using var b = new SolidBrush(c);
        g.DrawString(s, f, b, r, sf);
    }

    public static float Measure(Graphics g, string s, Font f)
    {
        using var sf = MakeFormat(StringAlignment.Near, StringAlignment.Near);
        return g.MeasureString(s, f, PointF.Empty, sf).Width;
    }

    public static float MeasureSpaced(Graphics g, string s, Font f, float spacing)
    {
        float w = 0;
        foreach (char ch in s) w += Measure(g, ch.ToString(), f) + spacing;
        return Math.Max(0, w - spacing);
    }

    public static void DrawSpaced(Graphics g, string s, Font f, Color c, float x, float cy, float spacing)
    {
        float lh = f.GetHeight(g);
        foreach (char ch in s)
        {
            string t = ch.ToString();
            float w = Measure(g, t, f);
            Text(g, t, f, c, new RectangleF(x, cy - lh / 2f, w + 6f, lh));
            x += w + spacing;
        }
    }

    public static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        var p = new GraphicsPath();
        if (radius <= 0.5f)
        {
            p.AddRectangle(r);
            return p;
        }
        float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void Fill(Graphics g, RectangleF r, Color c, float radius = 0)
    {
        using var b = new SolidBrush(c);
        using var p = RoundRect(r, radius);
        g.FillPath(b, p);
    }

    public static void Box(Graphics g, RectangleF body, Color fill, float borderW, float shadow, float radius = 0)
    {
        if (shadow > 0)
        {
            var sr = body;
            sr.Offset(shadow, shadow);
            Fill(g, sr, Ink, radius);
        }
        Fill(g, body, fill, radius);
        if (borderW > 0)
        {
            var inner = RectangleF.Inflate(body, -borderW / 2f, -borderW / 2f);
            using var pen = new Pen(Ink, borderW) { LineJoin = LineJoin.Miter };
            using var p = RoundRect(inner, Math.Max(0, radius - borderW / 2f));
            g.DrawPath(pen, p);
        }
    }
}
