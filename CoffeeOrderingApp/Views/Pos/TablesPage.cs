using CoffeeOrderingApp.Models;

namespace CoffeeOrderingApp.Views.POS;


public partial class TablesPage : Form
{
    // Sự kiện yêu cầu Đăng xuất về Controller
    public event EventHandler? LogoutRequested;
    
    // Sự kiện yêu cầu Mở bàn (gửi TableModel sang AuthController)
    public event EventHandler<TableModel>? OpenTableRequested;
    
    private readonly List<TableLayoutData> _tables = new()
    {
        new("B01", 2, "round", false, 0, 0, new PointF(158, 178)),
        new("B02", 4, "rect", true, 15, 2, new PointF(312, 325)),
        new("B03", 4, "rect", false, 0, 0, new PointF(148, 482)),
        new("B04", 6, "long", true, 21, 1, new PointF(567, 201)),
        new("B05", 2, "round", false, 0, 0, new PointF(718, 210)),
        new("B06", 4, "rect", false, 0, 0, new PointF(912, 207)),
        new("B07", 4, "rect", true, 30, 1, new PointF(544, 381)),
        new("B08", 8, "long", false, 0, 0, new PointF(744, 394)),
        new("B09", 2, "round", false, 0, 0, new PointF(909, 385)),
        new("B10", 4, "rect", false, 0, 0, new PointF(1165, 187)),
        new("B11", 6, "long", true, 42, 2, new PointF(1183, 332)),
        new("B12", 4, "rect", false, 0, 0, new PointF(1124, 500))
    };

    private readonly List<Font> _ownedFonts = new();

    public TablesPage()
    {
        InitializeComponent();

        Text = "CoffeeOrderingApp - Sơ đồ bàn";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        DoubleBuffered = true;

        ApplyFonts();
        BindData();

        Disposed += (_, _) =>
        {
            foreach (var f in _ownedFonts) f.Dispose();
            _ownedFonts.Clear();
        };
    }
    
    private void ApplyFonts()
    {
        lblTitle.Font = Own(Ui.Display(24F));
        lblSubtitle.Font = Own(Ui.Body(10.5F));
    }

    private Font Own(Font font)
    {
        _ownedFonts.Add(font);
        return font;
    }

    private void BindData()
    {
        floorTabs.SetTabs(new[]
        {
            ("Tầng 1", "12 bàn"),
            ("Tầng 2", "8 bàn"),
            ("Sân thượng", "6 bàn")
        });

        // Chú thích: Bàn trống / Đang phục vụ
        int occupied = _tables.Count(t => t.IsOccupied);
        legendBox.SetCounts(_tables.Count - occupied, occupied);

        // Sơ đồ sàn
        floorCanvas.SetTables(_tables);
        floorCanvas.TableClicked += OnTableClicked;

        // Đăng xuất
        topBar.LogoutClicked += (_, _) => LogoutRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnTableClicked(object? sender, TableLayoutData data)
    {
        if (data.IsOccupied)
        {
            // Bàn đang phục vụ: Hiển thị thông tin
            MessageBox.Show(this, $"Bàn {data.Id} đang có khách ({data.MinutesOccupied} phút).", "Chi tiết bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            // Bàn trống: Khởi tạo TableModel và gửi sự kiện chuyển sang OpenTablePage
            var model = new TableModel(data.Id, data.Seats, TableStatus.Available);
            OpenTableRequested?.Invoke(this, model);
        }
    }
}