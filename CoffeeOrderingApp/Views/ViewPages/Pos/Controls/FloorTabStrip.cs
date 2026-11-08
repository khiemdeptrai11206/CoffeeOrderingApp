using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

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
