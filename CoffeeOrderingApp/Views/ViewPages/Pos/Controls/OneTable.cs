using System.Drawing.Drawing2D;
using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.POS;

public class OneTable : Panel
{
    private TableDto _table;
    public event EventHandler<TableDto>? TableClicked;

    private static readonly Color TealFill   = Color.FromArgb(31, 111, 107);  // #1F6F6B - bàn trống
    private static readonly Color RedFill    = Color.FromArgb(200, 69, 45);   // #C8452D - bàn có khách
    private static readonly Color BorderInk  = Color.FromArgb(27, 27, 27);    // #1B1B1B - viền

    private const int RoundSize  = 135;  // tròn: 135×135 (hình tròn đều)
    private const int RectW      = 240;  // hcn:  240×110 (dành cho nhóm 6 người)
    private const int RectH      = 110;
    private const int SquareSize = 130;  // vuông: 130×130 (hình vuông 1:1 chuẩn)

    public OneTable(TableDto table)
    {
        _table = table;

        Size = SizeOf(table.Shape);

        Location = new Point(
            (int)table.PositionX - Width  / 2,
            (int)table.PositionY - Height / 2
        );

        BackColor      = Color.Transparent;
        Cursor         = Cursors.Hand;
        DoubleBuffered = true;

        ApplyShapeRegion();

        Click += (_, _) => TableClicked?.Invoke(this, _table);
    }
    
    private void ApplyShapeRegion()
    {
        using var path = new GraphicsPath();
        if (_table.Shape == "tròn")
        {
            path.AddEllipse(0, 0, Width, Height);
        }
        else
        {
            path.AddRectangle(new Rectangle(0, 0, Width, Height));
        }
        Region?.Dispose();
        Region = new Region(path);
    }

    public void Refresh(TableDto table)
    {
        _table = table;
        ApplyShapeRegion();
        Invalidate();
    }


    protected override void OnPaint(PaintEventArgs e)
    {
        var g    = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool  isRound = _table.Shape == "tròn";
        bool  isBusy  = _table.IsOccupied;
        Color fill    = isBusy ? RedFill : TealFill;

        // Inset 2px để viền không bị cắt
        var rect = new Rectangle(2, 2, Width - 4, Height - 4);

        // Nền
        using var brush = new SolidBrush(fill);
        if (isRound) g.FillEllipse(brush, rect);
        else         g.FillRectangle(brush, rect);

        // Viền
        using var pen = new Pen(BorderInk, 3f);
        if (isRound) g.DrawEllipse(pen, rect);
        else         g.DrawRectangle(pen, rect);


        string line1 = _table.Name;
        string line2 = isBusy ? "Đã hết" : "Còn trống";

        using var fontName   = new Font("Georgia",   16f, FontStyle.Bold,    GraphicsUnit.Pixel);
        using var fontStatus = new Font("Segoe UI",  12f, FontStyle.Regular, GraphicsUnit.Pixel);
        using var white      = new SolidBrush(Color.White);

        var sf = new StringFormat
        {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming      = StringTrimming.None
        };

        float midY  = Height / 2f;
        float gap   = 4f;
        float name1H = fontName.GetHeight(g);
        float name2H = fontStatus.GetHeight(g);

        float totalH  = name1H + gap + name2H;
        float startY  = midY - totalH / 2f;

        g.DrawString(line1, fontName,   white, new RectangleF(0, startY, Width, name1H), sf);
        g.DrawString(line2, fontStatus, white, new RectangleF(0, startY + name1H + gap, Width, name2H), sf);

        sf.Dispose();
    }
    
    public static Size SizeOf(string? shape) => shape switch
    {
        "tròn"  => new Size(RoundSize,  RoundSize),
        "hcn"   => new Size(RectW,      RectH),
        "vuông" => new Size(SquareSize, SquareSize),
        _       => new Size(SquareSize, SquareSize)
    };
}
