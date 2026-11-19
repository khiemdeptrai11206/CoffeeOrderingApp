using CoffeeOrderingApp.Models.DTO;
using CoffeeOrderingApp.Presenters.POS;
using CoffeeOrderingApp.Utils;
using AppEnum = CoffeeOrderingApp.Utils.Enum;

namespace CoffeeOrderingApp.Views.POS;

public partial class MainLayoutForm : Form
{
    private bool _isLoggingOut;

    private readonly TablesPage _tablesPage;
    private readonly TablesPresenter _tablesPresenter;
    private readonly MyOrderPage _historyPage;
    private readonly MyOrdersPresenter _historyPresenter;

    public event EventHandler? LoggedOut;

    public MainLayoutForm()
    {
        InitializeComponent();

        _tablesPage = new TablesPage();
        _tablesPresenter = new TablesPresenter(_tablesPage);
        _historyPage = new MyOrderPage();
        _historyPresenter = new MyOrdersPresenter(_historyPage, new AppQuanLyQuanCaPhe.Service.MyOrdersService());

        ApplyUserProfile();
        WireTopBar();
        WireNavigation();

        ShowTablesPage();

        FormClosed += (_, _) =>
        {
            DisposeCachedPages();

            if (!_isLoggingOut)
                Application.Exit();
        };
    }

    public void NavigateTo(UserControl page)
    {
        contentPanel.SuspendLayout();
        while (contentPanel.Controls.Count > 0)
        {
            var old = contentPanel.Controls[0];
            contentPanel.Controls.RemoveAt(0);

            if (old != _tablesPage && old != _historyPage)
                old.Dispose();
        }
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
        contentPanel.ResumeLayout(true);
    }

    private void DisposeCachedPages()
    {
        _historyPresenter.Dispose();
        if (_tablesPage.Parent == null) _tablesPage.Dispose();
        if (_historyPage.Parent == null) _historyPage.Dispose();
    }

    private void WireNavigation()
    {
        _tablesPresenter.OpenTableRequested += (_, table) => ShowOpenTablePage(table);
        _tablesPage.TransferRequested += (_, _) => ShowTransferTablePage();
        _tablesPage.MergeRequested += (_, _) => ShowMergeTablesPage();
        _historyPage.MoveTableRequested += (_, _) => ShowTransferTablePage();
        _historyPresenter.OrderCheckedOut += (_, _) => _tablesPresenter.RefreshTables();
    }

    private void ShowTablesPage()
    {
        topBar.HistorySelected = false;

        _tablesPresenter.RefreshTables();
        NavigateTo(_tablesPage);
        Text = "CoffeeOrderingApp - Sơ đồ bàn";
    }

    private void ShowTransferTablePage()
    {
        topBar.HistorySelected = false;
        var page = new TransferTablePage();
        page.BackRequested += (_, _) => ShowTablesPage();
        NavigateTo(page);
        Text = "CoffeeOrderingApp - Chuyển bàn";
    }

    private void ShowMergeTablesPage()
    {
        topBar.HistorySelected = false;
        var page = new MergeTablesPage();
        var presenter = new Presenters.POS.MergeTablesPresenter(page, new AppQuanLyQuanCaPhe.Service.MergeTablesService());
        page.Disposed += (_, _) => presenter.Dispose();
        page.BackRequested += (_, _) => ShowTablesPage();
        NavigateTo(page);
        Text = "CoffeeOrderingApp - Gộp bàn";
    }

    private void ShowOpenTablePage(TableDto table)
    {
        topBar.HistorySelected = false;
        var page = new OpenTablePage(table);
        var presenter = new OpenTablePresenter(page, table);

        presenter.BackRequested += (_, _) => ShowTablesPage();

        presenter.TableOpened += (_, table) =>
        {
            ShowOrderPage(table);
        };

        NavigateTo(page);
    }

    private void ShowOrderPage(
        TableDto table,
        List<CartItemDto>? existingCartItems = null,
        string? existingNote = null)
    {
        topBar.HistorySelected = false;
        var page = new OrderPage();
        var presenter = new OrderPresenter(page, table, existingCartItems, existingNote);

        presenter.BackRequested += (_, _) => ShowTablesPage();

        page.CheckoutRequested += (_, _) =>
            ShowConfirmOrderPage(table, page.CartItems.ToList(), page.NoteText);

        NavigateTo(page);
    }

    private void ShowConfirmOrderPage(
        TableDto table,
        List<CartItemDto> cartItems,
        string? note,
        int? orderId = null)
    {
        topBar.HistorySelected = false;

        var orderDetails = cartItems.Select(item => new AppQuanLyQuanCaPhe.Models.Entities.OrderDetail
        {
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice
        }).ToList();

        var page = new ConfirmOrderPage(table, orderDetails, note, orderId);

        page.BackRequested += (_, _) =>
        {
            var remainingIds = orderDetails.Select(d => d.ProductId).ToHashSet();
            var updatedCart = cartItems.Where(c => remainingIds.Contains(c.ProductId)).ToList();
            ShowOrderPage(table, updatedCart, note);
        };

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

    private async void ShowHistoryPage()
    {
        topBar.HistorySelected = true;
        NavigateTo(_historyPage);
        Text = "CoffeeOrderingApp - Đơn của tôi";
        await _historyPresenter.LoadAsync();
    }

    private void WireTopBar()
    {
        topBar.TablesClicked  += (_, _) => ShowTablesPage();
        topBar.HistoryClicked += (_, _) => ShowHistoryPage();
        topBar.LogoutClicked  += (_, _) => OnLogout();
    }

    private void OnLogout()
    {
        UserSession.logout();

        _isLoggingOut = true;
        LoggedOut?.Invoke(this, EventArgs.Empty);
        Close();
    }

    private void ApplyUserProfile()
    {
        var user = UserSession.CurrentUser;
        string name = user?.Name ?? "Nhân viên";

        topBar.UserName = name;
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
