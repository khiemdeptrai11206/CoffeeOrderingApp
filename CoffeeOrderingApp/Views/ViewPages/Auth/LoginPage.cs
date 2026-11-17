using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Utils;
using AppQuanLyQuanCaPhe.Service;

namespace CoffeeOrderingApp.Views.ViewPages.Auth;

public partial class LoginPage : AuthPageBase, ILoginView
{
    private readonly AppTextField _phoneField;
    private readonly AppTextField _passwordField;
    private readonly AppButton _loginButton;

    public string Phone => _phoneField.GetValue();
    public string Password => _passwordField.GetValue();

    public event EventHandler? LoginClicked;
    public event EventHandler? ForgotPasswordClicked;
    public event EventHandler? RegisterClicked;

    public LoginPage()
    {
        Text = "CoffeeOrderingApp - Đăng nhập";

        _phoneField = new AppTextField("Số điện thoại", "Nhập số điện thoại")
        {
            Location = new Point(0, 0)
        };
        _phoneField.SetValue("0900000002");

        _passwordField = new AppTextField("Mật khẩu", "Nhập mật khẩu", true)
        {
            Location = new Point(0, 0)
        };
        _passwordField.SetValue("Staff@123");

        _loginButton = new AppButton("ĐĂNG NHẬP");
        _loginButton.Click += (s, e) => LoginClicked?.Invoke(this, EventArgs.Empty);

        BuildLayout();
    }

    private void BuildLayout()
    {
        ContentPanel.Width = AppTheme.Sizes.ContentWidth;

        int y = 0;

        var title = new Label
        {
            Text = "Chào mừng trở lại",
            Font = AppTheme.Typography.SemiBold(AppTheme.Typography.Title),
            ForeColor = AppTheme.Colors.TextPrimary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(title);
        y = title.Bottom + 8;

        var subtitle = new Label
        {
            Text = "Đăng nhập để tiếp tục với CoffeeOrderingApp",
            Font = AppTheme.Typography.Regular(AppTheme.Typography.Small),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(subtitle);
        y = subtitle.Bottom + 30;

        _phoneField.Location = new Point(0, y);
        ContentPanel.Controls.Add(_phoneField);
        y = _phoneField.Bottom + 20;

        _passwordField.Location = new Point(0, y);
        ContentPanel.Controls.Add(_passwordField);
        y = _passwordField.Bottom + 20;

        var forgotPassword = new LinkLabel
        {
            Text = "Quên mật khẩu?",
            Font = AppTheme.Typography.Regular(9),
            LinkColor = AppTheme.Colors.Primary,
            ActiveLinkColor = AppTheme.Colors.PrimaryDark,
            AutoSize = true
        };
        forgotPassword.Click += (s, e) => ForgotPasswordClicked?.Invoke(this, EventArgs.Empty);
        ContentPanel.Controls.Add(forgotPassword);
        forgotPassword.Location = new Point(ContentPanel.Width - forgotPassword.Width, y);

        y = forgotPassword.Bottom + 26;

        _loginButton.Location = new Point(0, y);
        ContentPanel.Controls.Add(_loginButton);
        y = _loginButton.Bottom + 24;

        var registerLabel = new Label
        {
            Text = "Chưa có tài khoản?",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true
        };

        var registerLink = new LinkLabel
        {
            Text = "Đăng ký ngay",
            Font = AppTheme.Typography.SemiBold(9),
            LinkColor = AppTheme.Colors.Primary,
            ActiveLinkColor = AppTheme.Colors.PrimaryDark,
            AutoSize = true
        };
        registerLink.Click += (s, e) => RegisterClicked?.Invoke(this, EventArgs.Empty);

        ContentPanel.Controls.Add(registerLabel);
        ContentPanel.Controls.Add(registerLink);

        int registerRowWidth = registerLabel.Width + 6 + registerLink.Width;
        int registerX = (ContentPanel.Width - registerRowWidth) / 2;
        registerLabel.Location = new Point(registerX, y);
        registerLink.Location = new Point(
            registerLabel.Right + 6,
            y + (registerLabel.Height - registerLink.Height) / 2
        );

        ContentPanel.Size = new Size(AppTheme.Sizes.ContentWidth, registerLabel.Bottom + 16);
        CenterContent();
    }

    public void SetLoading(bool isLoading)
    {
        _loginButton.Enabled = !isLoading;
        _loginButton.Text = isLoading ? "ĐANG ĐĂNG NHẬP..." : "ĐĂNG NHẬP";
        Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
    }

    public void NavigateToMain()
    {
        if (UserSession.CurrentUser?.Role == CoffeeOrderingApp.Utils.Enum.UserRole.Manager)
        {
            var dashboard = new CoffeeOrderingApp.Views.Admin.DashboardPage();
            var dashboardPresenter = new DashboardPresenter(dashboard, new DashboardService(), new AuthService());
            dashboard.Disposed += (_, _) => dashboardPresenter.Dispose();
            dashboard.LoggedOut += (_, _) =>
            {
                ResetForm();
                Show();
                Activate();
            };
            dashboard.Show();
            Hide();
            return;
        }

        var mainLayout = new CoffeeOrderingApp.Views.POS.MainLayoutForm();
        mainLayout.LoggedOut += (_, _) =>
        {
            ResetForm();
            Show();
            Activate();
        };
        mainLayout.Show();
        Hide();
    }

    private void ResetForm()
    {
        _phoneField.Clear();
        _passwordField.Clear();
        SetLoading(false);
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
