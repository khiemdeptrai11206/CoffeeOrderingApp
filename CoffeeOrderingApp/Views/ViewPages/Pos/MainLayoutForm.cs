using AppQuanLyQuanCaPhe.Service;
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
    private readonly MyOrdersService _ordersService = new();
    private readonly MyOrderPage _historyPage;
    private readonly MyOrdersPresenter _historyPresenter;

    public event EventHandler? LoggedOut;

    public MainLayoutForm()
    {
        InitializeComponent();

        _tablesPage = new TablesPage();
        _tablesPresenter = new TablesPresenter(_tablesPage);
        _historyPage = new MyOrderPage();
        _historyPresenter = new MyOrdersPresenter(_historyPage, _ordersService);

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
        _tablesPage.TransferRequested += (_, _) => ShowTransferTablePage(fromHistory: false);
        _tablesPage.MergeRequested += (_, _) => ShowMergeTablesPage();
        _historyPage.MoveTableRequested += (_, _) => ShowTransferTablePage(fromHistory: true);
        _historyPresenter.CheckoutRequested += (_, order) => ShowCheckoutPage(order);
    }

    private void ShowTablesPage()
    {
        topBar.HistorySelected = false;

        _tablesPresenter.RefreshTables();
        NavigateTo(_tablesPage);
    }

    private void ShowTransferTablePage(bool fromHistory = false)
    {
        var user = UserSession.CurrentUser;
        if (user == null)
        {
            MessageBox.Show(this, "Vui lòng đăng nhập để chuyển bàn.", "Chuyển bàn",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var service = new AppQuanLyQuanCaPhe.Service.TransferTableService();
        if (!service.HasActiveServingTables(user.Id, user.Role))
        {
            MessageBox.Show(this,
                "Bạn hiện không có đơn hoặc bàn nào đang được phục vụ để chuyển bàn.",
                "Chuyển bàn",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        topBar.HistorySelected = false;
        var page = new TransferTablePage();
        var presenter = new TransferTablePresenter(page, service);
        page.Disposed += (_, _) => presenter.Dispose();
        page.BackRequested += (_, _) =>
        {
            if (fromHistory) ShowHistoryPage();
            else ShowTablesPage();
        };
        presenter.TransferCompleted += (_, _) =>
        {
            _tablesPresenter.RefreshTables();
            if (fromHistory) ShowHistoryPage();
            else ShowTablesPage();
        };
        NavigateTo(page);
    }

    private void ShowMergeTablesPage()
    {
        topBar.HistorySelected = false;
        var page = new MergeTablesPage();
        var presenter = new MergeTablesPresenter(page, new AppQuanLyQuanCaPhe.Service.MergeTablesService());
        page.Disposed += (_, _) => presenter.Dispose();
        page.BackRequested += (_, _) => ShowTablesPage();
        presenter.TableMerged += (_, table) =>
            ShowOrderPage(table, onBack: () => ShowMergeTablesPage());
        NavigateTo(page);
    }

    private void ShowOpenTablePage(TableDto table)
    {
        topBar.HistorySelected = false;
        var page = new OpenTablePage(table);
        var presenter = new OpenTablePresenter(page, table);

        presenter.BackRequested += (_, _) => ShowTablesPage();

        presenter.TableOpened += (_, openedTable) =>
        {
            ShowOrderPage(openedTable, onBack: () => ShowOpenTablePage(openedTable));
        };

        NavigateTo(page);
    }

    private void ShowOrderPage(
        TableDto table,
        List<CartItemDto>? existingCartItems = null,
        string? existingNote = null,
        Action? onBack = null)
    {
        topBar.HistorySelected = false;
        var page = new OrderPage();
        var presenter = new OrderPresenter(page, table, existingCartItems, existingNote);
        var backAction = onBack ?? ShowTablesPage;

        presenter.BackRequested += (_, _) => backAction();

        presenter.CheckoutConfirmed += (_, data) =>
            ShowConfirmOrderPage(table, data.CartItems, data.Note, backAction);

        NavigateTo(page);
    }

    private void ShowConfirmOrderPage(
        TableDto table,
        List<CartItemDto> cartItems,
        string? note,
        Action? onOrderPageBack = null)
    {
        topBar.HistorySelected = false;

        var page = new ConfirmOrderPage();
        var presenter = new ConfirmOrderPresenter(page, table, cartItems, note);

        presenter.BackRequested += (_, _) =>
            ShowOrderPage(table, presenter.CurrentCartItems.ToList(), note, onOrderPageBack);

        presenter.OrderSubmitted += (_, _) => ShowTablesPage();

        NavigateTo(page);
    }

    private void ShowCheckoutPage(MyActiveOrderDto order)
    {
        if (UserSession.CurrentUser is not { } user) return;

        var page = new CheckoutPage();
        var presenter = new CheckoutPresenter(page, _ordersService, order, user.Id);
        presenter.BackRequested += (_, _) => ShowHistoryPage();
        presenter.OrderCheckedOut += (_, _) =>
        {
            MessageBox.Show(
                this,
                "Thanh toán đơn hàng thành công!",
                "Thanh toán",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            ShowTablesPage();
        };
        page.Disposed += (_, _) => presenter.Dispose();

        NavigateTo(page);
    }

    private void ShowHistoryPage()
    {
        topBar.HistorySelected = true;
        NavigateTo(_historyPage);
        _historyPresenter.Load();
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
            AppEnum.UserRole.Admin    => "Quản lý",
            _                         => "Khách hàng"
        };
    }

    private static string GetInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "NTK";
        return words.Length == 1
            ? words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant()
            : $"{words[0][0]}{words[^1][0]}".ToUpperInvariant();
    }
}
