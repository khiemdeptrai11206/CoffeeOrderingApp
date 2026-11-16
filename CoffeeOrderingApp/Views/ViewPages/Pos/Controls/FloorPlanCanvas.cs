using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.POS;

public class FloorPlanCanvas : RetroControl
{
    // Kích thước khung sơ đồ thiết kế (khớp tọa độ PositionX/PositionY trong DB)
    private const float RefW = 1367f;
    private const float RefH = 600f;

    private readonly record struct Metrics(float W, float H, float Sx, float Sy, float S);

    private IReadOnlyList<TableDto> _tables = Array.Empty<TableDto>();
    private readonly Dictionary<(string, int, FontStyle), Font> _fonts = new();
    private Image? _background;

    public event EventHandler<TableDto>? TableClicked;

    public FloorPlanCanvas()
    {
        BackColor = Ui.Page;
        MinimumSize = new Size(480, 260);
        _background = LoadBackground();
    }

    public void SetTables(IReadOnlyList<TableDto> tables)
    {
        _tables = tables;
        Invalidate();
    }

    private static Image? LoadBackground()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(
            "CoffeeOrderingApp.Resource.floorPlan.png");
        return stream == null ? null : Image.FromStream(stream);
    }

    // --- layout ---

    private Metrics GetMetrics()
    {
        float w = Math.Max(10, Width), h = Math.Max(10, Height);
        float sx = w / RefW, sy = h / RefH;
        return new Metrics(w, h, sx, sy, Math.Min(sx, sy));
    }

    private static RectangleF FaceRect(TableDto t, Metrics m)
    {
        (float w, float h) = t.Shape switch
        {
            "tròn" => (94f, 94f),
            "hcn" => (174f, 76f),
            _ => (129f, 86f)
        };
        w *= m.S;
        h *= m.S;
        float cx = (float)t.PositionX * m.Sx, cy = (float)t.PositionY * m.Sy;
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

        var m = GetMetrics();

        if (_background != null)
            g.DrawImage(_background, 0, 0, m.W, m.H);
        else
            g.Clear(BackColor);

        foreach (var t in _tables)
            DrawTable(g, t, m);
    }

    private void DrawTable(Graphics g, TableDto t, Metrics m)
    {
        float s = m.S;
        float bw = Math.Max(2.5f, 3f * s);
        var face = FaceRect(t, m);
        bool round = t.Shape == "tròn";

        // mặt bàn phẳng: teal = còn trống, đỏ = đã hết
        using (var b = new SolidBrush(t.IsOccupied ? Ui.Red : Ui.Teal))
        {
            if (round) g.FillEllipse(b, face);
            else g.FillRectangle(b, face);
        }

        // viền ngoài màu mực, vẽ inset để không lệch vùng click
        using (var pen = new Pen(Ui.Ink, bw)
        {
            Alignment = PenAlignment.Inset,
            LineJoin = LineJoin.Round
        })
        {
            if (round) g.DrawEllipse(pen, face);
            else g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);
        }

        // tên bàn + trạng thái
        var nameFont = F(Ui.DisplayFamily, 21f * s, FontStyle.Bold);
        float subPx = Math.Max(10f, 8.7f * s);
        var statusFont = F(Ui.BodyFamily, subPx, FontStyle.Regular);
        float idH = 21f * s, subH = subPx * 1.25f, gap = 5f * s;
        float cx = face.X + face.Width / 2f, cy = face.Y + face.Height / 2f;
        float top = cy - (idH + gap + subH) / 2f;
        string status = t.IsOccupied ? "Đã hết" : "Còn trống";

        Ui.Text(g, t.Name, nameFont, Color.White,
            new RectangleF(face.X, top, face.Width, idH), StringAlignment.Center);
        Ui.Text(g, status, statusFont, Color.FromArgb(204, 255, 255, 255),
            new RectangleF(face.X, top + idH + gap, face.Width, subH), StringAlignment.Center);
    }

    // --- mouse ---

    private TableDto? HitTest(Point p)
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
        Cursor = t != null ? Cursors.Hand : Cursors.Default;
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        Cursor = Cursors.Default;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            var table = HitTest(e.Location);
            if (table != null)
                TableClicked?.Invoke(this, table);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var f in _fonts.Values) f.Dispose();
            _fonts.Clear();
            _background?.Dispose();
        }
        base.Dispose(disposing);
    }
}
