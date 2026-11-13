using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeOrderingApp.Views.POS;

public class TopNavBar : RetroControl
{
    public event EventHandler? LogoutClicked;
    public event EventHandler? TablesClicked;
    public event EventHandler? HistoryClicked;

    private readonly Font _brandFont = Ui.Body(14F, FontStyle.Bold);
    private readonly Font _navFont = Ui.Body(11F);
    private readonly Font _nameFont = Ui.Body(10.5F, FontStyle.Bold);
    private readonly Font _roleFont = Ui.Body(8F);
    private readonly Font _initialsFont = Ui.Body(10F, FontStyle.Bold);

    private RectangleF _logoutRect, _tablesRect, _historyRect;
    private bool _hoverLogout, _hoverTables, _hoverHistory;
    private bool _historySelected;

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

    [DefaultValue(false)]
    public bool HistorySelected
    {
        get => _historySelected; 
        set { 
            _historySelected = value; 
            Invalidate();
        }
    }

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
        _tablesRect = DrawNav(g, "Sơ đồ bàn", IconKind.Grid, x, h, !_historySelected, _hoverTables);
        _historyRect = DrawNav(g, "Lịch sử đơn", IconKind.Receipt, _tablesRect.Right + 8 * k, h, _historySelected, _hoverHistory);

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
        bool logout = LogoutClicked is not null && _logoutRect.Contains(e.Location);
        bool tables = TablesClicked is not null && _tablesRect.Contains(e.Location);
        bool history = HistoryClicked is not null && _historyRect.Contains(e.Location);
        if (logout != _hoverLogout || tables != _hoverTables || history != _hoverHistory)
        {
            _hoverLogout = logout;
            _hoverTables = tables;
            _hoverHistory = history;
            Cursor = logout || tables || history ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverLogout = _hoverTables = _hoverHistory = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);

        if (e.Button != MouseButtons.Left)
            return;

        if (_tablesRect.Contains(e.Location))
            TablesClicked?.Invoke(this, EventArgs.Empty);
        else if (_historyRect.Contains(e.Location))
            HistoryClicked?.Invoke(this, EventArgs.Empty);
        else if (_logoutRect.Contains(e.Location))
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
