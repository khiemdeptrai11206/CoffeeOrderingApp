using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Views.POS;

namespace CoffeeOrderingApp.Controllers;

public class AuthController
{
    private readonly LoginModel _model;
    private readonly LoginPage _view;
    
    private TablesPage? _tablesPage;

    public AuthController()
    {
        _model = new LoginModel();
        _view = new LoginPage(_model);

        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        _view.RoleChanged += OnRoleChanged;
        _view.LoginSuccess += OnLoginSuccess; // 2. Đăng ký sự kiện Đăng nhập thành công
    }

    private void OnRoleChanged(string role)
    {
        _model.SelectedRole = role;
    }

    // 3. Sự kiện chuyển màn hình sang Sơ đồ bàn (TablesPage)
    private void OnLoginSuccess(object? sender, EventArgs e)
    {
        _view.Hide();
        
        if (_tablesPage == null || _tablesPage.IsDisposed)
        {
            _tablesPage = new TablesPage();
            // Đăng ký sự kiện Đăng xuất
            _tablesPage.LogoutRequested += OnLogoutRequested;
            // Đăng ký sự kiện Mở bàn trống (Chuyển sang OpenTablePage)
            _tablesPage.OpenTableRequested += OnOpenTableRequested;
            // Thoát ứng dụng hoàn toàn nếu người dùng ấn nút X đóng cửa sổ
            _tablesPage.FormClosed += (s, args) => Application.Exit();
        }

        _tablesPage.WindowState = FormWindowState.Maximized;
        _tablesPage.Show();
    }
    
    private void OnLogoutRequested(object? sender, EventArgs e)
    {
        _tablesPage?.Hide();
        _view.WindowState = FormWindowState.Maximized;
        _view.Show();
    }
    
    // Xử lý khi chọn bàn trống -> Chuyển sang OpenTablePage
    private void OnOpenTableRequested(object? sender, TableModel table)
    {
        _tablesPage?.Hide();

        var openTablePage = new OpenTablePage(table);
        openTablePage.WindowState = FormWindowState.Maximized;

        // Xử lý khi bấm nút "Quay lại"
        openTablePage.BackRequested += (s, e) =>
        {
            openTablePage.Close();
            _tablesPage?.Show();
        };

        // Xử lý khi xác nhận mở bàn thành công
        openTablePage.TableOpened += (s, updatedTable) =>
        {
            openTablePage.Close();
            // Quay lại Sơ đồ bàn (hoặc chuyển sang OrderPage sau này)
            _tablesPage?.Show();
        };

        openTablePage.Show();
    }

    public void Run()
    {
        Application.Run(_view);
    }
}