using System.Drawing;
using System.Drawing.Drawing2D;

namespace CoffeeOrderingApp.Views.POS;

public enum IconKind
{
    None,
    Coffee,
    Grid,
    Receipt,
    Logout,
    Swap,
    Merge,
    Clock,
    ArrowRight
}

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
