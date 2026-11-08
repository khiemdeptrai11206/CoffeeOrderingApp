using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Views.POS;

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
