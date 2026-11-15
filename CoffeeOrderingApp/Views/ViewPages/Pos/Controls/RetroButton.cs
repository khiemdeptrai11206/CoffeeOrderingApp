using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

public class RetroButton : RetroControl
{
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
        set
        {
            _icon = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Ui.Quality(g);
        g.Clear(BackColor);

        float k = K, shadow = 4 * k, border = 2 * k;
        float d = 0f;
        var body = new RectangleF(d, d, Width - shadow, Height - shadow);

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
}
