using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Models;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp;

public partial class LoginPage : Form
{
    // Model
    private readonly LoginModel _model;

    // Components
    private readonly AppBrandPanel _brandPanel;
    private readonly AppTextField _phoneField;
    private readonly AppTextField _passwordField;
    private readonly AppRoleSelector _roleSelector;
    private readonly AppButton _loginButton;
    private readonly CheckBox _rememberCheckBox;

    // Expose dữ liệu cho Controller
    public string Phone => _phoneField.GetValue();

    public string Password => _passwordField.GetValue();

    public string SelectedRole => _roleSelector.SelectedRole;

    public bool RememberMe => _rememberCheckBox.Checked;

    public event System.Action<string>? RoleChanged;

    // Constructor mặc định (nếu cần cho Form Designer)
    public LoginPage()
    {
        InitializeComponent();
    }

    // Constructor nhận Model của bạn
    public LoginPage(LoginModel model)
    {
        InitializeComponent();

        _model = model;

        // Khởi tạo Components
        _brandPanel = new AppBrandPanel();

        _phoneField = new AppTextField(
            "Số điện thoại",
            "Nhập số điện thoại"
        );

        _passwordField = new AppTextField(
            "Mật khẩu",
            "Nhập mật khẩu",
            true
        );

        _roleSelector = new AppRoleSelector();
        _roleSelector.RoleChanged += role =>
        {
            _model.SelectedRole = role;
            RoleChanged?.Invoke(role);
        };

        _loginButton = new AppButton(
            "ĐĂNG NHẬP"
        );

        _rememberCheckBox = new CheckBox
        {
            Text = "Ghi nhớ đăng nhập",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true
        };

        InitializeView();
    }

    private void InitializeView()
    {
        Text = "CoffeeOrderingApp - Đăng nhập";

        Size = new Size(1100, 700);

        MinimumSize = new Size(1000, 640);

        StartPosition = FormStartPosition.CenterScreen;

        WindowState = FormWindowState.Maximized;

        BackColor = AppTheme.Colors.Surface;

        Font = AppTheme.Typography.Regular(10);

        CreateLayout();

        LoadModel();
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

        // Bên trái
        _brandPanel.Margin = Padding.Empty;

        mainLayout.Controls.Add(_brandPanel, 0, 0);

        // Bên phải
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
            Size = new Size(
                contentWidth,
                AppTheme.Sizes.LoginContentHeight
            ),

            BackColor = AppTheme.Colors.Surface
        };

        parent.Controls.Add(loginPanel);

        int y = 0;

        // Tiêu đề
        Label title = new Label
        {
            Text = "Chào mừng trở lại",

            Font = AppTheme.Typography.SemiBold(
                AppTheme.Typography.Title
            ),

            ForeColor = AppTheme.Colors.TextPrimary,

            AutoSize = true,

            Location = new Point(0, y)
        };

        loginPanel.Controls.Add(title);

        y = title.Bottom + 8;

        // Mô tả
        Label subtitle = new Label
        {
            Text = "Đăng nhập để tiếp tục với CoffeeOrderingApp",

            Font = AppTheme.Typography.Regular(
                AppTheme.Typography.Small
            ),

            ForeColor = AppTheme.Colors.TextSecondary,

            AutoSize = true,

            Location = new Point(0, y)
        };

        loginPanel.Controls.Add(subtitle);

        y = subtitle.Bottom + 20;

        // Chọn vai trò
        _roleSelector.Location = new Point(0, y);

        loginPanel.Controls.Add(_roleSelector);

        y += _roleSelector.Height + 20;

        // Số điện thoại
        _phoneField.Location = new Point(0, y);

        loginPanel.Controls.Add(_phoneField);

        y += _phoneField.Height + 20;

        // Mật khẩu
        _passwordField.Location = new Point(0, y);

        loginPanel.Controls.Add(_passwordField);

        y += _passwordField.Height + 20;

        // Ghi nhớ đăng nhập
        _rememberCheckBox.Location = new Point(0, y);

        loginPanel.Controls.Add(_rememberCheckBox);

        // Quên mật khẩu (nằm cùng hàng, canh phải)
        LinkLabel forgotPassword = new LinkLabel
        {
            Text = "Quên mật khẩu?",

            Font = AppTheme.Typography.Regular(9),

            LinkColor = AppTheme.Colors.Primary,

            AutoSize = true
        };

        loginPanel.Controls.Add(forgotPassword);

        forgotPassword.Location = new Point(
            contentWidth - forgotPassword.Width,
            y + (_rememberCheckBox.Height - forgotPassword.Height) / 2
        );

        y += Math.Max(
            _rememberCheckBox.Height,
            forgotPassword.Height
        ) + 20;

        // Nút đăng nhập
        _loginButton.Location = new Point(0, y);

        loginPanel.Controls.Add(_loginButton);

        y += _loginButton.Height + 20;

        // Đăng ký (canh giữa)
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

            AutoSize = true
        };

        loginPanel.Controls.Add(registerLabel);
        loginPanel.Controls.Add(registerLink);

        int registerRowWidth =
            registerLabel.Width + 6 + registerLink.Width;

        int registerX = (contentWidth - registerRowWidth) / 2;

        registerLabel.Location = new Point(registerX, y);

        registerLink.Location = new Point(
            registerLabel.Right + 6,
            y + (registerLabel.Height - registerLink.Height) / 2
        );

        loginPanel.Height = y + Math.Max(
            registerLabel.Height,
            registerLink.Height
        );

        // Căn giữa khối đăng nhập theo cả hai chiều
        void CenterPanel(object? sender, System.EventArgs e)
        {
            loginPanel.Location = new Point(
                (parent.ClientSize.Width - loginPanel.Width) / 2,
                (parent.ClientSize.Height - loginPanel.Height) / 2
            );
        }

        parent.Resize += CenterPanel;

        CenterPanel(null, System.EventArgs.Empty);
    }

    private void LoadModel()
    {
        _phoneField.SetValue(_model.Phone);

        _passwordField.SetValue(_model.Password);

        _rememberCheckBox.Checked = _model.RememberMe;
    }
}