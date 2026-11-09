using System.ComponentModel;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Utils;
using AppQuanLyQuanCaPhe.Service;

namespace CoffeeOrderingApp;

public partial class LoginPage : Form, ILoginView
{
    // Components
    private readonly AppBrandPanel _brandPanel;
    private readonly AppTextField _phoneField;
    private readonly AppTextField _passwordField;
    private readonly AppRoleSelector _roleSelector;
    private readonly AppButton _loginButton;
    private readonly CheckBox _rememberCheckBox;

    // Implementation of ILoginView Properties
    public string Phone => _phoneField.GetValue();

    public string Password => _passwordField.GetValue();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedRole
    {
        get => _roleSelector.SelectedRole;
        set => _roleSelector.SelectRole(value);
    }

    public bool RememberMe => _rememberCheckBox.Checked;

    // Implementation of ILoginView Events
    public event EventHandler? LoginClicked;
    public event Action<string>? RoleChanged;
    public event EventHandler? ForgotPasswordClicked;
    public event EventHandler? RegisterClicked;

    public LoginPage()
    {
        InitializeComponent();

        // Khởi tạo Components
        _brandPanel = new AppBrandPanel();

        _phoneField = new AppTextField(
            "Số điện thoại",
            "Nhập số điện thoại"
        );
        _phoneField.SetValue("0900000002");

        _passwordField = new AppTextField(
            "Mật khẩu",
            "Nhập mật khẩu",
            true
        );
        _passwordField.SetValue("Staff@123");

        _roleSelector = new AppRoleSelector();
        _roleSelector.SelectRole("Nhân viên");
        _roleSelector.RoleChanged += role => RoleChanged?.Invoke(role);

        _loginButton = new AppButton("ĐĂNG NHẬP");
        _loginButton.Click += (s, e) => LoginClicked?.Invoke(this, EventArgs.Empty);

        _rememberCheckBox = new CheckBox
        {
            Text = "Ghi nhớ đăng nhập",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Cursor = Cursors.Hand,
            Checked = true
        };

        InitializeView();
    }

    private void InitializeView()
    {
        Text = "CoffeeOrderingApp - Đăng nhập";
        WindowState = FormWindowState.Maximized;
        BackColor = AppTheme.Colors.Surface;
        Font = AppTheme.Typography.Regular(10);
        FormBorderStyle = FormBorderStyle.None;
        CreateLayout();
    }

    private void CreateLayout()
    {
        TableLayoutPanel mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        mainLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 48)
        );

        mainLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 52)
        );

        mainLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100)
        );

        Controls.Add(mainLayout);

        // Bên trái (Brand Panel)
        _brandPanel.Margin = Padding.Empty;
        mainLayout.Controls.Add(_brandPanel, 0, 0);

        // Bên phải (Right Panel chứa form đăng nhập)
        Panel rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = Padding.Empty,
            BackColor = AppTheme.Colors.Surface
        };

        mainLayout.Controls.Add(rightPanel, 1, 0);

        CreateLoginContent(rightPanel);
    }

    private void CreateLoginContent(Panel parent)
    {
        int contentWidth = AppTheme.Sizes.ContentWidth;

        Panel loginPanel = new Panel
        {
            Width = contentWidth,
            BackColor = AppTheme.Colors.Surface
        };

        parent.Controls.Add(loginPanel);

        int y = 0;

        // 1. Tiêu đề - Thống nhất lề trái chung với ô nhập và nút
        Label title = new Label
        {
            Text = "Chào mừng trở lại",
            Font = AppTheme.Typography.SemiBold(AppTheme.Typography.Title),
            ForeColor = AppTheme.Colors.TextPrimary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        loginPanel.Controls.Add(title);

        y = title.Bottom + 8;

        // 2. Dòng phụ - Thống nhất lề trái chung với ô nhập và nút
        Label subtitle = new Label
        {
            Text = "Đăng nhập để tiếp tục với CoffeeOrderingApp",
            Font = AppTheme.Typography.Regular(AppTheme.Typography.Small),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        loginPanel.Controls.Add(subtitle);

        y = subtitle.Bottom + 30;

        // 3. Tab chọn vai trò - Thống nhất lề trái chung
        _roleSelector.Location = new Point(0, y);
        loginPanel.Controls.Add(_roleSelector);

        y = _roleSelector.Bottom + 24;

        // 4. Số điện thoại (Nhãn + Ô nhập) - Thống nhất lề trái chung
        _phoneField.Location = new Point(0, y);
        loginPanel.Controls.Add(_phoneField);

        y = _phoneField.Bottom + 20;

        // 5. Mật khẩu (Nhãn + Ô nhập) - Thống nhất lề trái chung
        _passwordField.Location = new Point(0, y);
        loginPanel.Controls.Add(_passwordField);

        y = _passwordField.Bottom + 20;

        // 6. Ghi nhớ đăng nhập (lề trái x = 0) và Quên mật khẩu (canh phải)
        _rememberCheckBox.Location = new Point(0, y);
        loginPanel.Controls.Add(_rememberCheckBox);

        LinkLabel forgotPassword = new LinkLabel
        {
            Text = "Quên mật khẩu?",
            Font = AppTheme.Typography.Regular(9),
            LinkColor = AppTheme.Colors.Primary,
            ActiveLinkColor = AppTheme.Colors.PrimaryDark,
            AutoSize = true
        };
        forgotPassword.Click += (s, e) => ForgotPasswordClicked?.Invoke(this, EventArgs.Empty);
        loginPanel.Controls.Add(forgotPassword);

        forgotPassword.Location = new Point(
            contentWidth - forgotPassword.Width,
            y + (_rememberCheckBox.Height - forgotPassword.Height) / 2
        );

        y += Math.Max(_rememberCheckBox.Height, forgotPassword.Height) + 26;

        // 7. Nút đăng nhập - Thống nhất lề trái chung
        _loginButton.Location = new Point(0, y);
        loginPanel.Controls.Add(_loginButton);

        y = _loginButton.Bottom + 24;

        // 8. Đăng ký tài khoản (căn giữa)
        Label registerLabel = new Label
        {
            Text = "Chưa có tài khoản?",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true
        };

        LinkLabel registerLink = new LinkLabel
        {
            Text = "Đăng ký ngay",
            Font = AppTheme.Typography.SemiBold(9),
            LinkColor = AppTheme.Colors.Primary,
            ActiveLinkColor = AppTheme.Colors.PrimaryDark,
            AutoSize = true
        };
        registerLink.Click += (s, e) => RegisterClicked?.Invoke(this, EventArgs.Empty);

        loginPanel.Controls.Add(registerLabel);
        loginPanel.Controls.Add(registerLink);

        int registerRowWidth = registerLabel.Width + 6 + registerLink.Width;
        int registerX = (contentWidth - registerRowWidth) / 2;

        registerLabel.Location = new Point(registerX, y);
        registerLink.Location = new Point(
            registerLabel.Right + 6,
            y + (registerLabel.Height - registerLink.Height) / 2
        );

        loginPanel.Height = registerLabel.Bottom + 16;

        // Căn giữa khối đăng nhập theo cả hai chiều
        void CenterPanel(object? sender, EventArgs e)
        {
            int left = Math.Max(0, (parent.ClientSize.Width - loginPanel.Width) / 2);
            int top = Math.Max(0, (parent.ClientSize.Height - loginPanel.Height) / 2);
            loginPanel.Location = new Point(left, top);
        }

        parent.Resize += CenterPanel;
        CenterPanel(null, EventArgs.Empty);
    }

    // Implementation of ILoginView UI Methods
    public void ShowErrorMessage(string message)
    {
        MessageBox.Show(message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public void ShowSuccessMessage(string message)
    {
        MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void SetLoading(bool isLoading)
    {
        _loginButton.Enabled = !isLoading;
        _loginButton.Text = isLoading ? "ĐANG ĐĂNG NHẬP..." : "ĐĂNG NHẬP";
        Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
    }

    public void NavigateToMain(string userRole)
    {
        this.Hide();

        var tablesPage = new CoffeeOrderingApp.Views.POS.TablesPage();
        var tablesPresenter = new CoffeeOrderingApp.Presenters.POS.TablesPresenter(tablesPage);

        tablesPresenter.LogoutRequested += (s, e) =>
        {
            tablesPage.Hide();
            this.Show();
        };

        tablesPresenter.OpenTableRequested += (s, table) =>
        {
            tablesPage.Hide();
            var openTablePage = new CoffeeOrderingApp.Views.POS.OpenTablePage(table);
            var openTablePresenter = new CoffeeOrderingApp.Presenters.POS.OpenTablePresenter(openTablePage, table);

            openTablePresenter.BackRequested += (bs, be) =>
            {
                openTablePage.Close();
                tablesPage.Show();
            };

            openTablePresenter.TableOpened += (ts, updatedTable) =>
            {
                openTablePage.Close();
                tablesPresenter.MarkTableOccupied(updatedTable.Id, updatedTable.GuestCount);
                tablesPage.Show();
                
                using var orderPage = new CoffeeOrderingApp.Views.POS.OrderPage();
                var orderPresenter =
                    new CoffeeOrderingApp.Presenters.POS.OrderPresenter(
                        orderPage, updatedTable);

                orderPresenter.BackRequested += (_, _) => orderPage.Close();

                orderPage.ShowDialog(tablesPage);
            };

            openTablePage.FormClosed += (cs, ce) =>
            {
                if (!tablesPage.IsDisposed && !tablesPage.Visible)
                {
                    tablesPage.Show();
                }
            };

            openTablePage.Show();
        };

        tablesPage.FormClosed += (s, e) =>
        {
            if (!this.Visible)
            {
                Application.Exit();
            }
        };

        tablesPage.Show();
    }

    public void OpenForgotPasswordPage()
    {
        using var page = new ForgotPassWordPage();
        var presenter = new ForgotPasswordPresenter(
            page,
            new ForgotPasswordService(new ForgotPasswordModel()));
        page.ShowDialog(this);
    }

    public void OpenRegisterPage()
    {
        using var page = new RegisterPage();
        var presenter = new RegisterPresenter(page, new RegisterService());
        page.ShowDialog(this);
    }
}
