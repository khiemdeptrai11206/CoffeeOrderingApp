using System.Drawing;
using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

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
