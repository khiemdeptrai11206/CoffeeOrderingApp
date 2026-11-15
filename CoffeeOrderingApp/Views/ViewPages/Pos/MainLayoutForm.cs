using System;
using System.Windows.Forms;
using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Utils;
using CoffeeOrderingApp.Views.ViewPages.Auth;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.POS;

/// <summary>
/// Form shell sau khi đăng nhập: TopNavBar cố định ở trên,
/// contentPanel phía dưới thay đổi nội dung theo trang.
/// </summary>
public partial class MainLayoutForm : Form
{
    private readonly List<Font> _ownedFonts = new();
    private bool _isLoggingOut;

    public event EventHandler? LoggedOut;

    // Giữ reference presenter của trang bàn để có thể Refresh
    private Presenters.POS.TablesPresenter? _tablesPresenter;

    public MainLayoutForm()
    {
        InitializeComponent();

        ApplyUserProfile();
        WireTopBar();

        // Mặc định hiển thị trang Sơ đồ bàn
        ShowTablesPage();

        FormClosed += (_, _) =>
        {
            if (!_isLoggingOut)
                Application.Exit();
        };

        Disposed += (_, _) =>
        {
            foreach (var f in _ownedFonts) f.Dispose();
            _ownedFonts.Clear();
        };
    }

    // ── Navigation helpers ────────────────────────────────────────────────────
    /// <summary>Thay nội dung panel bằng UserControl mới, dispose cái cũ.</summary>
    public void NavigateTo(UserControl page)
    {
        contentPanel.SuspendLayout();
        while (contentPanel.Controls.Count > 0)
        {
            var old = contentPanel.Controls[0];
            contentPanel.Controls.RemoveAt(0);
            old.Dispose();
        }
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        contentPanel.ResumeLayout(true);
    }

    // ── Trang Sơ đồ bàn ──────────────────────────────────────────────────────
    private void ShowTablesPage()
    {
        topBar.HistorySelected = false;

        var host = new TablesPageHost(this);
        _tablesPresenter = new Presenters.POS.TablesPresenter(host);

        // Khi người dùng logout từ bên trong (không dùng nữa vì dùng topBar)
        // nhưng vẫn forward phòng trường hợp
        _tablesPresenter.LogoutRequested += (_, _) => OnLogout();

        // Khi click vào bàn → mở trang OpenTable
        _tablesPresenter.OpenTableRequested += (_, table) => ShowOpenTablePage(table);

        NavigateTo(host);
        Text = "CoffeeOrderingApp - Sơ đồ bàn";
    }

    // ── Trang Mở bàn ─────────────────────────────────────────────────────────
    private void ShowOpenTablePage(TableDto table)
    {
        topBar.HistorySelected = false;
        var page = new OpenTablePage(table);
        var presenter = new Presenters.POS.OpenTablePresenter(page, table);

        presenter.BackRequested += (_, _) => ShowTablesPage();

        presenter.TableOpened += (_, updatedTable) =>
        {
            // Mở bàn thành công → vào trang gọi món
            ShowOrderPage(updatedTable);
        };

        NavigateTo(page);
        Text = $"CoffeeOrderingApp - Mở bàn {table.Name}";
    }

    // ── Trang Gọi món ─────────────────────────────────────────────────────────
    private void ShowOrderPage(TableDto table)
    {
        topBar.HistorySelected = false;
        var page = new OrderPage();
        var presenter = new Presenters.POS.OrderPresenter(page, table);

        presenter.BackRequested += (_, _) => ShowTablesPage();

        // Khi bấm "Kiểm tra đơn" → chuyển sang trang xác nhận (cùng shell, giữ TopNavBar)
        page.CheckoutRequested += (_, _) =>
            ShowConfirmOrderPage(table, page.CartItems.ToList(), page.NoteText);

        NavigateTo(page);
        Text = $"CoffeeOrderingApp - Gọi món bàn {table.Name}";
    }

    // ── Trang Xác nhận đơn ───────────────────────────────────────────────────
    private void ShowConfirmOrderPage(
        TableDto table,
        List<AppQuanLyQuanCaPhe.Models.Entities.OrderDetail> cartItems,
        string? note)
    {
        topBar.HistorySelected = false;

        var page = new ConfirmOrderPage(table, cartItems, note);

        // Quay lại → về trang gọi món của cùng bàn
        page.BackRequested += (_, _) => ShowOrderPage(table);

        // Thêm món khác → về trang gọi món
        page.AddMoreRequested += (_, _) => ShowOrderPage(table);

        // Lưu và gửi pha chế
        page.OrderSubmitted += (_, _) =>
        {
            MessageBox.Show(
                this,
                "Đơn hàng đã được lưu và gửi tới quầy pha chế thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            ShowTablesPage();
        };

        NavigateTo(page);
        Text = $"CoffeeOrderingApp - Xác nhận đơn bàn {table.Name}";
    }

    // ── Trang Lịch sử đơn ────────────────────────────────────────────────────
    private void ShowHistoryPage()
    {
        topBar.HistorySelected = true;
        NavigateTo(new MyOrdersPage());
        Text = "CoffeeOrderingApp - Lịch sử đơn";
    }

    // ── TopBar wiring ─────────────────────────────────────────────────────────
    private void WireTopBar()
    {
        topBar.TablesClicked  += (_, _) => ShowTablesPage();
        topBar.HistoryClicked += (_, _) => ShowHistoryPage();
        topBar.LogoutClicked  += (_, _) => OnLogout();
    }

    private void OnLogout()
    {
        // 1. Xóa session người dùng
        var authService = new AppQuanLyQuanCaPhe.Service.AuthService();
        var (success, message) = authService.logout();
        if (!success)
        {
            MessageBox.Show(this, message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Quay lại LoginPage ban đầu, nơi đã được gắn LoginPresenter.
        _isLoggingOut = true;
        LoggedOut?.Invoke(this, EventArgs.Empty);
        Close();
    }

    private void ApplyUserProfile()
    {
        var user = UserSession.CurrentUser;
        string name = user?.Name ?? "Nhân viên";

        topBar.UserName     = name;
        topBar.UserInitials = GetInitials(name);
        topBar.UserRole = user?.Role switch
        {
            AppEnum.UserRole.Manager  => "Quản lý",
            AppEnum.UserRole.Staff    => "Thu ngân",
            AppEnum.UserRole.Customer => "Khách hàng",
            _                         => "Thu ngân"
        };
    }

    private static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "NV";
        return words.Length == 1
            ? words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant()
            : $"{words[0][0]}{words[^1][0]}".ToUpperInvariant();
    }
}