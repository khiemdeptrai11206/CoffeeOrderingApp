using System.ComponentModel;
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
    private readonly AppRoleSelector _roleSelector;
    private readonly AppButton _loginButton;
    private readonly CheckBox _rememberCheckBox;

    public string Phone => _phoneField.GetValue();
    public string Password => _passwordField.GetValue();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SelectedRole
    {
        get => _roleSelector.SelectedRole;
        set => _roleSelector.SelectRole(value);
    }

    public bool RememberMe => _rememberCheckBox.Checked;

    public event EventHandler? LoginClicked;
    public event Action<string>? RoleChanged;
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

        BuildLayout();
    }

    private void BuildLayout()
    {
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

        _roleSelector.Location = new Point(0, y);
        ContentPanel.Controls.Add(_roleSelector);
        y = _roleSelector.Bottom + 24;

        _phoneField.Location = new Point(0, y);
        ContentPanel.Controls.Add(_phoneField);
        y = _phoneField.Bottom + 20;

        _passwordField.Location = new Point(0, y);
        ContentPanel.Controls.Add(_passwordField);
        y = _passwordField.Bottom + 20;

        _rememberCheckBox.Location = new Point(0, y);
        ContentPanel.Controls.Add(_rememberCheckBox);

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
        forgotPassword.Location = new Point(
            ContentPanel.Width - forgotPassword.Width,
            y + (_rememberCheckBox.Height - forgotPassword.Height) / 2
        );

        y += Math.Max(_rememberCheckBox.Height, forgotPassword.Height) + 26;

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

    public void NavigateToMain(string userRole)
    {
        Hide();
        var mainLayout = new CoffeeOrderingApp.Views.POS.MainLayoutForm();
        mainLayout.LoggedOut += (_, _) =>
        {
            ResetForm();
            Show();
            Activate();
        };
        mainLayout.Show();
    }

    private void ResetForm()
    {
        _phoneField.Clear();
        _passwordField.Clear();
        _rememberCheckBox.Checked = false;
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
