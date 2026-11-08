using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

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
