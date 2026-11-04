using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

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

    // ---- Text ---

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

public enum IconKind { None, Coffee, Grid, Receipt, Logout, Swap, Merge, Clock, ArrowRight }

public static class Icons
{
    public static void Draw(Graphics g, IconKind kind, RectangleF box, Color color, float stroke = 1.8f)
    {
        if (kind == IconKind.None) return;

        var state = g.Save();
        float sc = Math.Min(box.Width, box.Height) / 24f;
        g.TranslateTransform(box.X + (box.Width - 24f * sc) / 2f, box.Y + (box.Height - 24f * sc) / 2f);
        g.ScaleTransform(sc, sc);

        using var pen = new Pen(color, stroke)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        switch (kind)
        {
            case IconKind.Coffee:
                using (var p = new GraphicsPath())
                {
                    p.AddLine(4, 8, 16, 8);
                    p.AddLine(16, 8, 16, 13);
                    p.AddArc(6, 8, 10, 10, 0, 90);
                    p.AddLine(11, 18, 9, 18);
                    p.AddArc(4, 8, 10, 10, 90, 90);
                    p.CloseFigure();
                    g.DrawPath(pen, p);
                }
                g.DrawLine(pen, 16, 10, 17.5f, 10);
                g.DrawArc(pen, 15f, 10f, 5f, 5f, -90, 180);
                g.DrawLine(pen, 17.5f, 15, 16, 15);
                g.DrawBezier(pen, 6, 3, 6, 4, 7, 4, 7, 5);
                g.DrawBezier(pen, 7, 5, 7, 6, 6, 6, 6, 7);
                g.DrawBezier(pen, 10, 3, 10, 4, 11, 4, 11, 5);
                g.DrawBezier(pen, 11, 5, 11, 6, 10, 6, 10, 7);
                break;

            case IconKind.Grid:
                foreach (var (x, y) in new[] { (3f, 3f), (14f, 3f), (3f, 14f), (14f, 14f) })
                {
                    using var p = Ui.RoundRect(new RectangleF(x, y, 7, 7), 1.2f);
                    g.DrawPath(pen, p);
                }
                break;

            case IconKind.Receipt:
                g.DrawLines(pen, new PointF[]
                {
                    new(6, 3), new(18, 3), new(18, 22), new(15, 20), new(12, 22), new(9, 20), new(6, 22), new(6, 3)
                });
                g.DrawLine(pen, 9, 8, 15, 8);
                g.DrawLine(pen, 9, 12, 15, 12);
                g.DrawLine(pen, 9, 16, 12, 16);
                break;

            case IconKind.Logout:
                g.DrawLines(pen, new PointF[] { new(10, 17), new(15, 12), new(10, 7) });
                g.DrawLine(pen, 15, 12, 3, 12);
                g.DrawLines(pen, new PointF[] { new(14, 3), new(20, 3), new(20, 21), new(14, 21) });
                break;

            case IconKind.Swap:
                g.DrawLines(pen, new PointF[] { new(7, 7), new(19, 7), new(16, 4) });
                g.DrawLines(pen, new PointF[] { new(17, 17), new(5, 17), new(8, 20) });
                g.DrawLine(pen, 19, 7, 16, 10);
                g.DrawLine(pen, 5, 17, 8, 14);
                break;

            case IconKind.Merge:
                g.DrawLine(pen, 4, 4, 4, 9);
                g.DrawBezier(pen, 4, 9, 4, 13, 7, 14, 12, 14);
                g.DrawLine(pen, 12, 14, 20, 14);
                g.DrawLines(pen, new PointF[] { new(17, 11), new(20, 14), new(17, 17) });
                g.DrawLine(pen, 4, 20, 4, 19);
                g.DrawBezier(pen, 4, 19, 4, 15, 7, 14, 12, 14);
                break;

            case IconKind.Clock:
                g.DrawEllipse(pen, 3f, 3f, 18f, 18f);
                g.DrawLines(pen, new PointF[] { new(12, 7), new(12, 13), new(16, 15) });
                break;

            case IconKind.ArrowRight:
                g.DrawLine(pen, 3, 12, 15, 12);
                g.DrawLines(pen, new PointF[] { new(9, 18), new(15, 12), new(9, 6) });
                break;
        }

        g.Restore(state);
    }
}

public abstract class RetroControl : Control
{
    protected RetroControl()
    {
        SetStyle(ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
    }
    
    protected float K => Math.Max(0.5f, DeviceDpi / 96f);

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }
}

public class RetroButton : RetroControl
{
    private bool _hover, _pressed;
    private IconKind _icon = IconKind.None;

    public RetroButton()
    {
        Cursor = Cursors.Hand;
        Size = new Size(150, 52);
        Font = Ui.Body(10.5F, FontStyle.Bold);
        BackColor = Ui.Page;
    }

    [DefaultValue(IconKind.None)]
    public IconKind Icon
    {
        get => _icon;
        set { _icon = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(BackColor);

        float k = K, shadow = 4 * k, border = 2 * k;
        float d = _pressed ? shadow : _hover ? k : 0f;
        var body = new RectangleF(d, d, Width - shadow, Height - shadow);

        // bóng cố định, thân nút dịch chuyển khi hover/nhấn (giống hiệu ứng CSS)
        Ui.Fill(g, new RectangleF(shadow, shadow, Width - shadow, Height - shadow), Ui.Ink, 3 * k);
        Ui.Box(g, body, Ui.Page, border, 0, 3 * k);

        float iconSize = Icon == IconKind.None ? 0 : 20 * k;
        float gap = Icon == IconKind.None ? 0 : 9 * k;
        float textW = Ui.Measure(g, Text, Font);
        float total = iconSize + gap + textW;
        float x = body.X + (body.Width - total) / 2f;

        if (Icon != IconKind.None)
        {
            Icons.Draw(g, Icon, new RectangleF(x, body.Y + (body.Height - iconSize) / 2f, iconSize, iconSize), Ui.Ink, 1.9f);
        }
        Ui.Text(g, Text, Font, Ui.Ink, new RectangleF(x + iconSize + gap, body.Y, textW + 6 * k, body.Height));
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = _pressed = false; Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
}

//  Thanh điều hướng trên cùng
public class TopNavBar : RetroControl
{
    public event EventHandler? LogoutClicked;

    private readonly Font _brandFont = Ui.Body(14F, FontStyle.Bold);
    private readonly Font _navFont = Ui.Body(11F);
    private readonly Font _nameFont = Ui.Body(10.5F, FontStyle.Bold);
    private readonly Font _roleFont = Ui.Body(8F);
    private readonly Font _initialsFont = Ui.Body(10F, FontStyle.Bold);

    private RectangleF _logoutRect, _historyRect;
    private bool _hoverLogout, _hoverHistory;

    private string _brand = "CoffeeOrderingApp";
    private string _userName = "Anh Nam";
    private string _userRole = "Thu ngân";
    private string _initials = "AN";

    public TopNavBar()
    {
        Height = 76;
        BackColor = Ui.Paper;
    }

    [DefaultValue("CoffeeOrderingApp")]
    public string BrandText { get => _brand; set { _brand = value; Invalidate(); } }

    [DefaultValue("Anh Nam")]
    public string UserName { get => _userName; set { _userName = value; Invalidate(); } }

    [DefaultValue("Thu ngân")]
    public string UserRole { get => _userRole; set { _userRole = value; Invalidate(); } }

    [DefaultValue("AN")]
    public string UserInitials { get => _initials; set { _initials = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(Ui.Paper);

        float k = K, W = Width, line = 2 * k, h = Height - line;
        Ui.Fill(g, new RectangleF(0, h, W, line), Ui.Ink);

        // --- Logo ---
        float logo = 44 * k;
        var lr = new RectangleF(28 * k, (h - logo - 3 * k) / 2f, logo, logo);
        Ui.Box(g, lr, Ui.Teal, 2 * k, 3 * k, 4 * k);
        Icons.Draw(g, IconKind.Coffee, RectangleF.Inflate(lr, -9 * k, -9 * k), Ui.Paper, 1.9f);

        float bx = lr.Right + 14 * k;
        float brandW = Ui.Measure(g, _brand, _brandFont);
        Ui.Text(g, _brand, _brandFont, Ui.Teal, new RectangleF(bx, 0, brandW + 8 * k, h));

        // --- Nav ---
        float x = bx + brandW + 66 * k;
        var tablesRect = DrawNav(g, "Sơ đồ bàn", IconKind.Grid, x, h, true, false);
        _historyRect = DrawNav(g, "Lịch sử đơn", IconKind.Receipt, tablesRect.Right + 8 * k, h, false, _hoverHistory);

        // --- User box ---
        float right = W - 28 * k, btn = 40 * k;
        _logoutRect = new RectangleF(right - btn, (h - btn) / 2f, btn, btn);
        if (_hoverLogout) Ui.Fill(g, _logoutRect, Ui.TealSoft, 6 * k);
        Icons.Draw(g, IconKind.Logout, RectangleF.Inflate(_logoutRect, -9 * k, -9 * k), Color.FromArgb(70, 64, 60), 1.8f);

        float nameW = Ui.Measure(g, _userName, _nameFont);
        float roleW = Ui.Measure(g, _userRole, _roleFont) + 16 * k;
        float blockW = Math.Max(nameW, roleW);
        float blockX = _logoutRect.X - 16 * k - blockW;
        float nameH = _nameFont.GetHeight(g);
        float pillH = _roleFont.GetHeight(g) + 4 * k;
        float top = (h - (nameH + 2 * k + pillH)) / 2f;

        Ui.Text(g, _userName, _nameFont, Ui.Ink, new RectangleF(blockX, top, blockW + 6 * k, nameH));
        var pill = new RectangleF(blockX, top + nameH + 2 * k, roleW, pillH);
        Ui.Fill(g, pill, Ui.TealSoft, pillH / 2f);
        Ui.Text(g, _userRole, _roleFont, Ui.Teal, pill, StringAlignment.Center);

        float av = 42 * k;
        var avatar = new RectangleF(blockX - 12 * k - av, (h - av) / 2f, av, av);
        using (var b = new SolidBrush(Ui.TealSoft)) g.FillEllipse(b, avatar);
        using (var pen = new Pen(Ui.Ink, 2 * k)) g.DrawEllipse(pen, RectangleF.Inflate(avatar, -k, -k));
        Ui.Text(g, _initials, _initialsFont, Ui.Teal, avatar, StringAlignment.Center);
    }

    private RectangleF DrawNav(Graphics g, string text, IconKind icon, float x, float h, bool active, bool hover)
    {
        float k = K, padX = 14 * k, iconSize = 20 * k, gap = 8 * k;
        float textW = Ui.Measure(g, text, _navFont);
        var r = new RectangleF(x, 0, padX * 2 + iconSize + gap + textW, h);
        Color c = active ? Ui.Red : hover ? Ui.Ink : Ui.Muted;

        if (active) Ui.Fill(g, new RectangleF(r.X, h - 3 * k, r.Width, 3 * k), Ui.Red);
        Icons.Draw(g, icon, new RectangleF(r.X + padX, (h - iconSize) / 2f, iconSize, iconSize), c, 1.8f);
        Ui.Text(g, text, _navFont, c, new RectangleF(r.X + padX + iconSize + gap, 0, textW + 8 * k, h));
        return r;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool l = _logoutRect.Contains(e.Location), hi = _historyRect.Contains(e.Location);
        if (l != _hoverLogout || hi != _hoverHistory)
        {
            _hoverLogout = l;
            _hoverHistory = hi;
            Cursor = l || hi ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverLogout = _hoverHistory = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left && _logoutRect.Contains(e.Location))
            LogoutClicked?.Invoke(this, EventArgs.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _brandFont.Dispose();
            _navFont.Dispose();
            _nameFont.Dispose();
            _roleFont.Dispose();
            _initialsFont.Dispose();
        }
        base.Dispose(disposing);
    }
}

//  Tab chọn tầng (Tầng 1 / Tầng 2 / Sân thượng)
public class FloorTabStrip : RetroControl
{
    public event EventHandler? SelectedIndexChanged;

    private readonly List<(string Title, string Sub)> _tabs = new();
    private readonly List<RectangleF> _rects = new();
    private readonly Font _titleFont = Ui.Body(10.5F, FontStyle.Bold);
    private readonly Font _subFont = Ui.Body(9F);
    private int _selected;
    private int _hover = -1;

    public FloorTabStrip()
    {
        Cursor = Cursors.Default;
        Size = new Size(520, 50);
        BackColor = Ui.Page;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _selected;
        set
        {
            if (value == _selected) return;
            _selected = value;
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SetTabs(IEnumerable<(string Title, string Sub)> tabs, int selected = 0)
    {
        _tabs.Clear();
        _tabs.AddRange(tabs);
        _selected = selected;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(BackColor);

        float k = K, border = 2 * k, pad = 4 * k, gap = 6 * k, padX = 16 * k;
        float x = border + pad, itemTop = border + pad, itemH = Height - 2 * (border + pad);

        _rects.Clear();
        var widths = new List<(float Title, float Sub)>();
        foreach (var (title, sub) in _tabs)
        {
            float tw = Ui.Measure(g, title, _titleFont), sw = Ui.Measure(g, sub, _subFont);
            widths.Add((tw, sw));
            float w = padX * 2 + tw + 8 * k + sw;
            _rects.Add(new RectangleF(x, itemTop, w, itemH));
            x += w + gap;
        }

        float total = (_rects.Count > 0 ? x - gap : x) + pad + border;
        Ui.Box(g, new RectangleF(0, 0, total, Height), Ui.TabTrack, border, 0, 2 * k);

        for (int i = 0; i < _tabs.Count; i++)
        {
            var r = _rects[i];
            bool active = i == _selected;
            if (active) Ui.Fill(g, r, Ui.Teal, k);

            Color main = active ? Color.White : i == _hover ? Ui.Ink : Ui.Muted;
            Color sub = active ? Color.FromArgb(166, 255, 255, 255) : Color.FromArgb(166, Ui.Muted);

            Ui.Text(g, _tabs[i].Title, _titleFont, main, new RectangleF(r.X + padX, r.Y, widths[i].Title + 8 * k, r.Height));
            Ui.Text(g, _tabs[i].Sub, _subFont, sub, new RectangleF(r.X + padX + widths[i].Title + 8 * k, r.Y, widths[i].Sub + 8 * k, r.Height));
        }
    }

    private int HitTest(Point p)
    {
        for (int i = 0; i < _rects.Count; i++)
            if (_rects[i].Contains(p)) return i;
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = HitTest(e.Location);
        if (i != _hover)
        {
            _hover = i;
            Cursor = i >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = -1;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = HitTest(e.Location);
        if (e.Button == MouseButtons.Left && i >= 0) SelectedIndex = i;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _titleFont.Dispose();
            _subFont.Dispose();
        }
        base.Dispose(disposing);
    }
}

//  Chú thích: Bàn trống / Đang phục vụ

public class LegendBox : RetroControl
{
    private readonly Font _labelFont = Ui.Body(10F);
    private readonly Font _numberFont = Ui.Body(10.5F, FontStyle.Bold);
    private int _free, _busy;

    public LegendBox()
    {
        Size = new Size(330, 50);
        BackColor = Ui.Page;
    }

    public void SetCounts(int free, int busy)
    {
        _free = free;
        _busy = busy;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(BackColor);

        float k = K, shadow = 3 * k, padX = 16 * k, dot = 10 * k, itemGap = 22 * k;
        var items = new (string Label, string Number, Color Color)[]
        {
            ("Bàn trống", _free.ToString(), Ui.Teal),
            ("Đang phục vụ", _busy.ToString(), Ui.Red)
        };

        float contentW = 0;
        foreach (var it in items)
            contentW += dot + 8 * k + Ui.Measure(g, it.Label, _labelFont) + 6 * k + Ui.Measure(g, it.Number, _numberFont);
        contentW += itemGap * (items.Length - 1);

        float bodyH = Height - 2 * shadow, bodyW = contentW + padX * 2;
        var body = new RectangleF(Width - shadow - bodyW, shadow, bodyW, bodyH);
        Ui.Box(g, body, Ui.Paper, 2 * k, shadow);

        float x = body.X + padX;
        foreach (var it in items)
        {
            var d = new RectangleF(x, body.Y + (bodyH - dot) / 2f, dot, dot);
            using (var b = new SolidBrush(it.Color)) g.FillEllipse(b, d);
            using (var pen = new Pen(Ui.Ink, k)) g.DrawEllipse(pen, RectangleF.Inflate(d, -k / 2f, -k / 2f));
            x += dot + 8 * k;

            float lw = Ui.Measure(g, it.Label, _labelFont);
            Ui.Text(g, it.Label, _labelFont, Ui.Muted, new RectangleF(x, body.Y, lw + 6 * k, bodyH));
            x += lw + 6 * k;

            float nw = Ui.Measure(g, it.Number, _numberFont);
            Ui.Text(g, it.Number, _numberFont, Ui.Ink, new RectangleF(x, body.Y, nw + 6 * k, bodyH));
            x += nw + itemGap;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _labelFont.Dispose();
            _numberFont.Dispose();
        }
        base.Dispose(disposing);
    }
}

//  Dữ liệu bàn

public sealed record TableLayoutData(
    string Id, int Seats, string Shape, bool IsOccupied, int MinutesOccupied, int Guests, PointF Center);

//  Sơ đồ sàn quán

public class FloorPlanCanvas : RetroControl
{
    // Kích thước khung sơ đồ 
    private const float RefW = 1367f;
    private const float RefH = 600f;

    private readonly record struct Metrics(float W, float H, float Sx, float Sy, float S);

    private IReadOnlyList<TableLayoutData> _tables = Array.Empty<TableLayoutData>();
    private TableLayoutData? _hover, _pressed;
    private readonly Dictionary<(string, int, FontStyle), Font> _fonts = new();
    private Bitmap? _checker;
    private int _checkerSize;

    public event EventHandler<TableLayoutData>? TableClicked;

    public FloorPlanCanvas()
    {
        BackColor = Ui.Page;
        MinimumSize = new Size(480, 260);
    }

    public void SetTables(IReadOnlyList<TableLayoutData> tables)
    {
        _tables = tables;
        _hover = _pressed = null;
        Invalidate();
    }

    // --- layout ---

    private Metrics GetMetrics()
    {
        float shadow = 5 * K;
        float w = Math.Max(10, Width - shadow), h = Math.Max(10, Height - shadow);
        float sx = w / RefW, sy = h / RefH;
        return new Metrics(w, h, sx, sy, Math.Min(sx, sy));
    }

    private static RectangleF FaceRect(TableLayoutData t, Metrics m)
    {
        (float w, float h) = t.Shape switch
        {
            "round" => (94f, 94f),
            "long" => (174f, 76f),
            _ => (129f, 86f)
        };
        w *= m.S;
        h *= m.S;
        float cx = t.Center.X * m.Sx, cy = t.Center.Y * m.Sy;
        return new RectangleF(cx - w / 2f, cy - h / 2f, w, h);
    }

    private Font F(string family, float px, FontStyle style)
    {
        px = Math.Max(6f, MathF.Round(px * 2f) / 2f);
        var key = (family, (int)(px * 2), style);
        if (!_fonts.TryGetValue(key, out var f))
        {
            f = new Font(family, px, style, GraphicsUnit.Pixel);
            _fonts[key] = f;
        }
        return f;
    }

    // --- paint ---

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(BackColor);

        var m = GetMetrics();
        float s = m.S, shadow = 5 * K, border = Math.Max(2f, 2.5f * s);
        var body = new RectangleF(0, 0, m.W, m.H);

        // bóng + nền caro
        Ui.Fill(g, new RectangleF(shadow, shadow, m.W, m.H), Ui.Ink);
        using (var tb = new TextureBrush(EnsureChecker(Math.Max(16, (int)MathF.Round(54.5f * s))), WrapMode.Tile))
            g.FillRectangle(tb, body);

        var inner = RectangleF.Inflate(body, -border, -border);
        g.SetClip(inner);

        DrawAisles(g, m, inner);
        DrawTileAccent(g, new RectangleF(inner.Left, inner.Bottom - 54.5f * s, 54.5f * s, 54.5f * s), false, s);
        DrawTileAccent(g, new RectangleF(inner.Right - 54.5f * s, inner.Top, 54.5f * s, 54.5f * s), true, s);
        DrawPlant(g, new PointF(28f * m.Sx, 475f * m.Sy), 1.24f * s, s);
        DrawPlant(g, new PointF(1294f * m.Sx, 128f * m.Sy), 0.99f * s, s);
        DrawFloorLabel(g, s);
        DrawBarCounter(g, m, s);
        DrawEntrance(g, m, inner, s);

        foreach (var t in _tables) DrawTable(g, t, m);

        g.ResetClip();
        using (var pen = new Pen(Ui.Ink, border) { Alignment = PenAlignment.Inset })
            g.DrawRectangle(pen, body.X, body.Y, body.Width, body.Height);
    }

    private Bitmap EnsureChecker(int size)
    {
        if (_checker != null && _checkerSize == size) return _checker;

        _checker?.Dispose();
        _checkerSize = size;
        var bmp = new Bitmap(size, size);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Ui.FloorCream);

        float t = size, h = size / 2f;
        void Tri(Color c, float ox, float oy, PointF a, PointF b, PointF d)
        {
            using var br = new SolidBrush(c);
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    g.FillPolygon(br, new[]
                    {
                        new PointF(a.X + ox + i * t, a.Y + oy + j * t),
                        new PointF(b.X + ox + i * t, b.Y + oy + j * t),
                        new PointF(d.X + ox + i * t, d.Y + oy + j * t)
                    });
        }

        Tri(Ui.FloorTealTint, 0, 0, new(0, t), new(h, t), new(0, h));
        Tri(Ui.FloorTealTint, 0, h, new(t, t), new(h, t), new(t, h));
        Tri(Ui.FloorRedTint, h, -h, new(t, 0), new(h, 0), new(t, h));
        Tri(Ui.FloorRedTint, -h, 0, new(0, 0), new(h, 0), new(0, h));

        _checker = bmp;
        return bmp;
    }

    // Hai đường lối đi nét đứt + chữ "LỐI ĐI"
    private void DrawAisles(Graphics g, Metrics m, RectangleF inner)
    {
        float s = m.S;
        using (var pen = new Pen(Color.FromArgb(56, 27, 27, 27), Math.Max(1.5f, 2.5f * s)) { DashPattern = new[] { 2f, 2f } })
        {
            foreach (float pct in new[] { 0.25f, 0.68f })
            {
                float x = inner.X + inner.Width * pct;
                g.DrawLine(pen, x, inner.Top, x, inner.Bottom);
            }
        }

        float wx = inner.X + inner.Width * 0.27f, ww = 67f * s;
        float top = 118f * m.Sy, bottom = 579f * m.Sy;
        using (var pen = new Pen(Color.FromArgb(71, 27, 27, 27), Math.Max(1f, 1.24f * s)) { DashPattern = new[] { 3f, 3f } })
        {
            g.DrawLine(pen, wx, top, wx + ww, top);
            g.DrawLine(pen, wx, bottom, wx + ww, bottom);
        }

        var font = F(Ui.BodyFamily, Math.Max(9f, 8.7f * s), FontStyle.Regular);
        float sp = 5f * s;
        float tw = Ui.MeasureSpaced(g, "LỐI ĐI", font, sp);
        var state = g.Save();
        g.TranslateTransform(wx + ww / 2f, (top + bottom) / 2f);
        g.RotateTransform(90);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        Ui.DrawSpaced(g, "LỐI ĐI", font, Color.FromArgb(97, 27, 27, 27), -tw / 2f, 0, sp);
        g.Restore(state);
    }

    private static void DrawTileAccent(Graphics g, RectangleF r, bool rotated, float s)
    {
        // conic-gradient: mù tạt / kem / đỏ / teal chia theo 4 tam giác
        Color top = rotated ? Ui.Red : Ui.Teal;
        Color right = rotated ? Ui.Teal : Ui.Mustard;
        Color bottom = rotated ? Ui.Mustard : Ui.Page;
        Color left = rotated ? Ui.Page : Ui.Red;
        var c = new PointF(r.X + r.Width / 2f, r.Y + r.Height / 2f);

        void Tri(Color col, PointF a, PointF b)
        {
            using var br = new SolidBrush(col);
            g.FillPolygon(br, new[] { a, b, c });
        }

        Tri(top, new(r.Left, r.Top), new(r.Right, r.Top));
        Tri(right, new(r.Right, r.Top), new(r.Right, r.Bottom));
        Tri(bottom, new(r.Right, r.Bottom), new(r.Left, r.Bottom));
        Tri(left, new(r.Left, r.Bottom), new(r.Left, r.Top));

        using var pen = new Pen(Ui.Ink, Math.Max(2f, 2.5f * s)) { Alignment = PenAlignment.Inset };
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
    }

    private static GraphicsPath LeafPath(float w, float h)
    {
        // border-radius: 70% 10% 70% 10%
        float tlx = .7f * w, tly = .7f * h, trx = .1f * w, tr_y = .1f * h;
        float brx = .7f * w, bry = .7f * h, blx = .1f * w, bly = .1f * h;
        var p = new GraphicsPath();
        p.AddLine(tlx, 0, w - trx, 0);
        p.AddArc(w - 2 * trx, 0, 2 * trx, 2 * tr_y, 270, 90);
        p.AddLine(w, tr_y, w, h - bry);
        p.AddArc(w - 2 * brx, h - 2 * bry, 2 * brx, 2 * bry, 0, 90);
        p.AddLine(w - brx, h, blx, h);
        p.AddArc(0, h - 2 * bly, 2 * blx, 2 * bly, 90, 90);
        p.AddLine(0, h - bly, 0, tly);
        p.AddArc(0, 0, 2 * tlx, 2 * tly, 180, 90);
        p.CloseFigure();
        return p;
    }

    // Chậu cây
    private static void DrawPlant(Graphics g, PointF origin, float u, float s)
    {
        float stroke = 2f;
        var leaves = new (float Left, float Top, float Angle)[] { (8, 0, -28), (16, -4, 0), (23, 0, 32) };

        using var fill = new SolidBrush(Ui.Teal);
        using var pen = new Pen(Ui.Ink, stroke) { LineJoin = LineJoin.Round };
        using var leaf = LeafPath(16, 25);

        foreach (var (left, top, angle) in leaves)
        {
            var state = g.Save();
            g.TranslateTransform(origin.X + (left + 8) * u, origin.Y + (top + 25) * u);
            g.RotateTransform(angle);
            g.ScaleTransform(u, u);
            g.TranslateTransform(-8, -25);
            g.FillPath(fill, leaf);
            g.DrawPath(pen, leaf);
            g.Restore(state);
        }

        var pot = new RectangleF(origin.X + 8 * u, origin.Y + 29 * u, 27 * u, 13 * u);
        Ui.Box(g, pot, Ui.Red, Math.Max(1.5f, 2 * u), 0);
    }

    private void DrawFloorLabel(Graphics g, float s)
    {
        var font = F(Ui.BodyFamily, Math.Max(9.5f, 10f * s), FontStyle.Bold);
        float sp = 1.9f * s;
        const string text = "KHU VỰC TRONG NHÀ";
        float tw = Ui.MeasureSpaced(g, text, font, sp);
        float padX = 10f * s, h = 27f * s;
        var r = new RectangleF(21f * s, 17f * s, tw + padX * 2, h);
        Ui.Box(g, r, Ui.Paper, Math.Max(1f, 1.24f * s), 0);
        Ui.DrawSpaced(g, text, font, Ui.Ink, r.X + padX, r.Y + h / 2f, sp);
    }

    private void DrawBarCounter(Graphics g, Metrics m, float s)
    {
        float x1 = m.W * 0.34f, x2 = m.W * 0.83f;
        var r = new RectangleF(x1, 25f * s, x2 - x1, 72f * s);
        Ui.Box(g, r, Ui.Teal, Math.Max(2f, 2.5f * s), 5f * s);

        var titleFont = F(Ui.DisplayFamily, 18.6f * s, FontStyle.Bold);
        var subFont = F(Ui.BodyFamily, Math.Max(9.5f, 10f * s), FontStyle.Regular);
        float icon = 24f * s, gap = 11f * s, sp = 1.2f * s;
        string title = "QUẦY PHA CHẾ", sub = "Nhận món tại đây";
        float tw = Ui.MeasureSpaced(g, title, titleFont, sp), sw = Ui.Measure(g, sub, subFont);
        float total = icon + gap + tw + gap + 1f + gap + sw;
        float x = r.X + (r.Width - total) / 2f, cy = r.Y + r.Height / 2f - 1f * s;

        Icons.Draw(g, IconKind.Coffee, new RectangleF(x, cy - icon / 2f, icon, icon), Ui.Paper, 1.9f);
        x += icon + gap;
        Ui.DrawSpaced(g, title, titleFont, Ui.Paper, x, cy, sp);
        x += tw + gap;

        using (var pen = new Pen(Color.FromArgb(200, 255, 255, 255), Math.Max(1f, 1.24f * s)) { DashPattern = new[] { 2f, 2f } })
            g.DrawLine(pen, x, cy - 9f * s, x, cy + 9f * s);
        x += 1f + gap;
        Ui.Text(g, sub, subFont, Color.FromArgb(178, 255, 255, 255), new RectangleF(x, cy - 12f * s, sw + 8f, 24f * s));
    }

    private void DrawEntrance(Graphics g, Metrics m, RectangleF inner, float s)
    {
        float w = 118f * s, h = 65f * s;
        var r = new RectangleF(inner.Right - w, m.H - 50f * s - h, w, h);
        Ui.Box(g, r, Ui.Mustard, Math.Max(2f, 2.5f * s), 0);

        var font = F(Ui.BodyFamily, Math.Max(10f, 10.5f * s), FontStyle.Bold);
        float icon = 21f * s, gap = 4f * s, textH = font.GetHeight(g);
        float stack = textH + gap + icon, top = r.Y + (r.Height - stack) / 2f;
        Ui.Text(g, "CỬA VÀO", font, Ui.Ink, new RectangleF(r.X, top, r.Width, textH), StringAlignment.Center);
        Icons.Draw(g, IconKind.ArrowRight, new RectangleF(r.X + (r.Width - icon) / 2f, top + textH + gap, icon, icon), Ui.Ink, 1.9f);
    }

    private void DrawTable(Graphics g, TableLayoutData t, Metrics m)
    {
        float s = m.S, sh = 5f * s, bw = Math.Max(2f, 2.5f * s);
        bool round = t.Shape == "round";
        var face0 = FaceRect(t, m);

        bool isHover = ReferenceEquals(t, _hover);
        float d = isHover && ReferenceEquals(t, _pressed) ? 5f * s : isHover ? 2.5f * s : 0f;
        var face = face0;
        face.Offset(d, d);

        // bóng cứng (cố định), thân bàn dịch chuyển khi nhấn
        var shadow = face0;
        shadow.Offset(sh, sh);
        using (var ink = new SolidBrush(Ui.Ink))
        {
            if (round) g.FillEllipse(ink, shadow); else g.FillRectangle(ink, shadow);
        }

        // mặt bàn
        Color fill = t.IsOccupied ? Ui.Red : Ui.Teal;
        using (var b = new SolidBrush(fill))
        {
            if (round) g.FillEllipse(b, face); else g.FillRectangle(b, face);
        }
        using (var pen = new Pen(Ui.Ink, bw) { Alignment = PenAlignment.Inset })
        {
            if (round) g.DrawEllipse(pen, face); else g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);
        }

        // 4 ghế 
        float cx = face.X + face.Width / 2f, cy = face.Y + face.Height / 2f;
        float sl = 22f * s, st = 10f * s;
        DrawSeat(g, new RectangleF(cx - sl / 2f, face.Top - st, sl, st), s);
        DrawSeat(g, new RectangleF(cx - sl / 2f, face.Bottom, sl, st), s);
        DrawSeat(g, new RectangleF(face.Left - st, cy - sl / 2f, st, sl), s);
        DrawSeat(g, new RectangleF(face.Right, cy - sl / 2f, st, sl), s);

        // tên bàn + trạng thái
        var idFont = F(Ui.DisplayFamily, 21f * s, FontStyle.Bold);
        float subPx = Math.Max(10f, 8.7f * s);
        var subFont = F(Ui.BodyFamily, subPx, FontStyle.Regular);
        float idH = 21f * s, subH = subPx * 1.25f, gap = 5f * s;
        float top = cy - (idH + gap + subH) / 2f;
        string sub = t.IsOccupied ? $"{t.Guests} khách" : "Còn trống nha";
        Ui.Text(g, t.Id, idFont, Color.White, new RectangleF(face.X, top, face.Width, idH), StringAlignment.Center);
        Ui.Text(g, sub, subFont, Color.FromArgb(204, 255, 255, 255), new RectangleF(face.X, top + idH + gap, face.Width, subH), StringAlignment.Center);

        if (t.IsOccupied) DrawClockBadge(g, t, face, s);
    }

    private static void DrawSeat(Graphics g, RectangleF r, float s)
    {
        using var p = Ui.RoundRect(r, 2f * s);
        using var b = new SolidBrush(Ui.Mustard);
        g.FillPath(b, p);
        float w = Math.Max(1.5f, 2.2f * s);
        using var pen = new Pen(Ui.Ink, w) { Alignment = PenAlignment.Inset };
        using var p2 = Ui.RoundRect(r, 2f * s);
        g.DrawPath(pen, p2);
    }

    private void DrawClockBadge(Graphics g, TableLayoutData t, RectangleF face, float s)
    {
        var r = new RectangleF(face.Right - 27f * s, face.Top - 16f * s, 42f * s, 21f * s);
        Ui.Box(g, r, Ui.Paper, Math.Max(1f, 1.24f * s), 2.5f * s);

        var font = F(Ui.BodyFamily, Math.Max(9.5f, 9.5f * s), FontStyle.Bold);
        string text = $"{t.MinutesOccupied}'";
        float icon = 12f * s, gap = 3f * s, tw = Ui.Measure(g, text, font);
        float x = r.X + (r.Width - (icon + gap + tw)) / 2f;
        Icons.Draw(g, IconKind.Clock, new RectangleF(x, r.Y + (r.Height - icon) / 2f, icon, icon), Ui.Ink, 2.2f);
        Ui.Text(g, text, font, Ui.Ink, new RectangleF(x + icon + gap, r.Y, tw + 6f, r.Height));
    }

    // --- mouse

    private TableLayoutData? HitTest(Point p)
    {
        var m = GetMetrics();
        for (int i = _tables.Count - 1; i >= 0; i--)
        {
            var r = FaceRect(_tables[i], m);
            r.Inflate(10f * m.S, 10f * m.S);
            if (r.Contains(p)) return _tables[i];
        }
        return null;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var t = HitTest(e.Location);
        if (!ReferenceEquals(t, _hover))
        {
            _hover = t;
            Cursor = t != null ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = _pressed = null;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            _pressed = _hover;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        var pressed = _pressed;
        _pressed = null;
        Invalidate();
        if (e.Button == MouseButtons.Left && pressed != null && ReferenceEquals(pressed, HitTest(e.Location)))
            TableClicked?.Invoke(this, pressed);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var f in _fonts.Values) f.Dispose();
            _fonts.Clear();
            _checker?.Dispose();
        }
        base.Dispose(disposing);
    }
}