using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.ViewPages.Auth;

public partial class RegisterPage : AuthPageBase, IRegisterView
{
    private readonly AppTextField _nameField;
    private readonly AppTextField _phoneField;
    private readonly AppTextField _passwordField;
    private readonly CheckBox _offersCheckBox;

    public string FullName => _nameField.GetValue();
    public string Phone => _phoneField.GetValue();
    public string Password => _passwordField.GetValue();
    public bool ReceiveOffers => _offersCheckBox.Checked;

    public event EventHandler? RegisterClicked;

    public RegisterPage()
    {
        Text = "CoffeeOrderingApp - Đăng ký thành viên";

        var title = new Label
        {
            Text = "Tạo tài khoản",
            Font = AppTheme.Typography.SemiBold(27),
            ForeColor = AppTheme.Colors.TextPrimary,
            AutoSize = true,
            Location = new Point(0, 0)
        };
        ContentPanel.Controls.Add(title);

        var subtitle = new Label
        {
            Text = "Đăng ký thành viên chỉ trong một phút",
            Font = AppTheme.Typography.Regular(10),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Location = new Point(0, title.Bottom + 8)
        };
        ContentPanel.Controls.Add(subtitle);

        int y = subtitle.Bottom + 30;

        _nameField = new AppTextField("Họ và tên", "Ví dụ: Nguyễn Văn An")
        {
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_nameField);
        y = _nameField.Bottom + 20;

        _phoneField = new AppTextField("Số điện thoại", "Nhập số điện thoại")
        {
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_phoneField);
        y = _phoneField.Bottom + 20;

        _passwordField = new AppTextField("Mật khẩu", "Tối thiểu 8 ký tự", true)
        {
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_passwordField);
        y = _passwordField.Bottom + 20;

        _offersCheckBox = new CheckBox
        {
            Text = "Tôi đồng ý nhận thông tin ưu đãi từ CoffeeOrderingApp",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Checked = true,
            Cursor = Cursors.Hand,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_offersCheckBox);
        y = _offersCheckBox.Bottom + 20;

        var registerButton = new AppButton("TẠO TÀI KHOẢN  →")
        {
            Location = new Point(0, y)
        };
        registerButton.Click += (_, _) => RegisterClicked?.Invoke(this, EventArgs.Empty);
        ContentPanel.Controls.Add(registerButton);
        AcceptButton = registerButton;
        y = registerButton.Bottom + 20;

        var backLink = new LinkLabel
        {
            Text = "Đã có tài khoản? Đăng nhập ngay",
            Font = AppTheme.Typography.Regular(9),
            LinkColor = AppTheme.Colors.Primary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        backLink.LinkClicked += (_, _) => RequestBackToHost();
        ContentPanel.Controls.Add(backLink);

        ContentPanel.Size = new Size(AppTheme.Sizes.ContentWidth, backLink.Bottom + 16);
        CenterContent();
    }

    public void CloseView()
    {
        RequestBackToHost();
    }
}
