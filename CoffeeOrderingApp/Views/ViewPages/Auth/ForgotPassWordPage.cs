using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Utils;

namespace CoffeeOrderingApp.Views.ViewPages.Auth;

public partial class ForgotPassWordPage : AuthPageBase, IForgotPasswordView
{
    private AppTextField? _phoneField;
    private TextBox[]? _otpBoxes;
    private AppTextField? _newPasswordField;
    private AppTextField? _confirmPasswordField;
    private Label? _lengthRule;
    private Label? _uppercaseRule;
    private Label? _digitRule;
    private Label? _confirmationStatus;
    private AppButton? _button;
    private string _phone = "";
    private int _step = 1;

    public string Phone => _phoneField?.GetValue() ?? _phone;
    public string Otp => _otpBoxes is null ? "" : string.Concat(_otpBoxes.Select(b => b.Text.Trim()));
    public string NewPassword => _newPasswordField?.GetValue() ?? "";
    public string ConfirmPassword => _confirmPasswordField?.GetValue() ?? "";

    public event EventHandler? CheckAccountClicked;
    public event EventHandler? VerifyOtpClicked;
    public event EventHandler? PasswordChanged;
    public event EventHandler? ResetPasswordClicked;

    public ForgotPassWordPage()
    {
        Text = "CoffeeOrderingApp - Quên mật khẩu";
        ShowStep(1);
    }

    public void ShowStep(int step)
    {
        if (step is < 1 or > 3) return;
        if (_phoneField is not null) _phone = _phoneField.GetValue().Trim();
        _step = step;
        _phoneField = null;
        _otpBoxes = null;
        _newPasswordField = null;
        _confirmPasswordField = null;
        _lengthRule = null;
        _uppercaseRule = null;
        _digitRule = null;
        _confirmationStatus = null;
        _button = null;
        ContentPanel.Controls.Clear();
        ContentPanel.Width = AppTheme.Sizes.ContentWidth;

        int y = 0;

        var title = new Label
        {
            Text = step == 1 ? "Quên mật khẩu?" : step == 2 ? "Nhập mã xác thực" : "Tạo mật khẩu mới",
            Font = AppTheme.Typography.SemiBold(27),
            ForeColor = AppTheme.Colors.TextPrimary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(title);
        y = title.Bottom + 8;

        var desc = new Label
        {
            Text = step == 1
                ? "Đừng lo, tụi mình sẽ giúp bạn lấy lại tài khoản"
                : step == 2
                    ? "Nhập mã xác thực do quản trị viên quầy cấp"
                    : "Chọn một mật khẩu an toàn và dễ nhớ với bạn",
            Font = AppTheme.Typography.Regular(10),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(desc);
        y = desc.Bottom + 30;

        if (step == 1) BuildPhone(ref y);
        else if (step == 2) BuildCode(ref y);
        else BuildPassword(ref y);

        var back = new LinkLabel
        {
            Text = step == 1 ? "← Quay lại đăng nhập" : "← Quay lại bước trước",
            LinkColor = AppTheme.Colors.Primary,
            AutoSize = true,
            Font = AppTheme.Typography.Regular(10),
            Location = new Point(0, y + 10)
        };
        back.LinkClicked += (_, _) => { if (_step == 1) RequestBackToHost(); else ShowStep(_step - 1); };
        ContentPanel.Controls.Add(back);

        ContentPanel.Size = new Size(AppTheme.Sizes.ContentWidth, back.Bottom + 16);
        CenterContent();
    }

    private void BuildPhone(ref int y)
    {
        var notice = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(ContentPanel.Width, 78),
            BackColor = AppTheme.Colors.PrimaryLight
        };
        notice.Controls.Add(new Label
        {
            Text = "☎",
            Font = AppTheme.Typography.SemiBold(18),
            ForeColor = AppTheme.Colors.Primary,
            BackColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(14, 15),
            Size = new Size(48, 48)
        });
        notice.Controls.Add(new Label
        {
            Text = "Xác minh số điện thoại",
            Font = AppTheme.Typography.SemiBold(10),
            ForeColor = AppTheme.Colors.PrimaryDark,
            Location = new Point(78, 13),
            Size = new Size(420, 25)
        });
        notice.Controls.Add(new Label
        {
            Text = "Nhập số điện thoại đã đăng ký để tìm tài khoản của bạn.",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            Location = new Point(78, 40),
            Size = new Size(430, 28)
        });
        ContentPanel.Controls.Add(notice);
        y += notice.Height + 20;

        _phoneField = new AppTextField("Số điện thoại", "Ví dụ: 090 123 4567")
        {
            Location = new Point(0, y)
        };
        _phoneField.SetValue(_phone);
        ContentPanel.Controls.Add(_phoneField);
        y += _phoneField.Height + 20;

        AddButton("TIẾP TỤC  →", ref y, (_, _) => CheckAccountClicked?.Invoke(this, EventArgs.Empty));

        var note = new Label
        {
            Text = "Không còn sử dụng số điện thoại này? Liên hệ hỗ trợ tại quầy",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true,
            Location = new Point(0, y + 10)
        };
        ContentPanel.Controls.Add(note);
    }

    private void BuildCode(ref int y)
    {
        var banner = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(ContentPanel.Width, 57),
            BackColor = Color.FromArgb(234, 247, 237)
        };
        banner.Controls.Add(new Label
        {
            Text = $"✓  Đã tìm thấy tài khoản {Mask(_phone)}. Liên hệ quầy để nhận mã.",
            ForeColor = AppTheme.Colors.Success,
            Font = AppTheme.Typography.SemiBold(9),
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 12, 0)
        });
        ContentPanel.Controls.Add(banner);
        y += banner.Height + 10;

        AddLabel("Mã xác thực gồm 6 chữ số", ref y, AppTheme.Colors.TextSecondary, center: true);

        var boxes = new TextBox[6];
        _otpBoxes = boxes;
        int boxStartY = y;
        y += 10;
        for (int i = 0; i < 6; i++)
        {
            int index = i;
            var box = new TextBox
            {
                MaxLength = 1,
                TextAlign = HorizontalAlignment.Center,
                Font = AppTheme.Typography.SemiBold(20),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(i * 88, y),
                Size = new Size(78, 55)
            };
            box.TextChanged += (_, _) => {
                if (box.Text.Length == 1 && index < 5) boxes[index + 1].Focus();
            };
            box.KeyDown += (_, e) => {
                if (e.KeyCode == Keys.Back && box.Text.Length == 0 && index > 0)
                {
                    boxes[index - 1].Focus();
                }
            };
            boxes[i] = box;
            ContentPanel.Controls.Add(box);
        }
        y += 55 + 10;

        AddLabel("Mã được cấp tại quầy chỉ dùng một lần", ref y, AppTheme.Colors.TextSecondary, center: true);
        y += 10;

        AddButton("XÁC NHẬN MÃ  →", ref y, (_, _) => VerifyOtpClicked?.Invoke(this, EventArgs.Empty));
    }

    private void BuildPassword(ref int y)
    {
        _newPasswordField = new AppTextField("Mật khẩu mới", "Nhập mật khẩu mới", true)
        {
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_newPasswordField);
        y += _newPasswordField.Height + 10;

        _confirmPasswordField = new AppTextField("Xác nhận mật khẩu", "Nhập lại mật khẩu mới", true)
        {
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(_confirmPasswordField);
        y += _confirmPasswordField.Height + 10;

        _newPasswordField.ValueChanged += (_, _) => PasswordChanged?.Invoke(this, EventArgs.Empty);
        _confirmPasswordField.ValueChanged += (_, _) => PasswordChanged?.Invoke(this, EventArgs.Empty);

        var tips = new Panel
        {
            Location = new Point(0, y),
            Size = new Size(ContentPanel.Width, 78),
            BackColor = AppTheme.Colors.Background
        };
        tips.Controls.Add(new Label
        {
            Text = "Mật khẩu cần có:",
            Font = AppTheme.Typography.SemiBold(9),
            ForeColor = AppTheme.Colors.TextPrimary,
            Location = new Point(14, 6),
            Size = new Size(490, 20)
        });
        _lengthRule = CreateRule("Ít nhất 8 ký tự", 14, 29);
        _uppercaseRule = CreateRule("Một chữ in hoa", 265, 29);
        _digitRule = CreateRule("Một chữ số", 14, 53);
        tips.Controls.Add(_lengthRule);
        tips.Controls.Add(_uppercaseRule);
        tips.Controls.Add(_digitRule);
        ContentPanel.Controls.Add(tips);
        y += tips.Height + 10;

        _confirmationStatus = new Label
        {
            Text = "",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.Danger,
            Location = new Point(0, y),
            Size = new Size(ContentPanel.Width, 25)
        };
        ContentPanel.Controls.Add(_confirmationStatus);
        y += _confirmationStatus.Height + 10;

        AddButton("ĐẶT LẠI MẬT KHẨU  →", ref y,
            (_, _) => ResetPasswordClicked?.Invoke(this, EventArgs.Empty));

        UpdatePasswordRequirements(false, false, false, false);
    }

    private static Label CreateRule(string title, int x, int y) => new()
    {
        Text = "○  " + title,
        Font = AppTheme.Typography.Regular(9),
        ForeColor = AppTheme.Colors.TextSecondary,
        Location = new Point(x, y),
        Size = new Size(235, 22)
    };

    private void AddLabel(string text, ref int y, Color color, bool center = false)
    {
        var label = new Label
        {
            Text = text,
            Font = AppTheme.Typography.Regular(9),
            ForeColor = color,
            TextAlign = center ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft,
            AutoSize = true,
            Location = new Point(0, y)
        };
        ContentPanel.Controls.Add(label);
        y += label.Height + 5;
    }

    private void AddButton(string title, ref int y, EventHandler handler)
    {
        _button = new AppButton(title) { Location = new Point(0, y) };
        _button.Click += handler;
        ContentPanel.Controls.Add(_button);
        AcceptButton = _button;
        y += _button.Height + 10;
    }

    public void UpdatePasswordRequirements(bool minLength, bool uppercase, bool digit, bool matches)
    {
        SetRule(_lengthRule, "Ít nhất 8 ký tự", minLength);
        SetRule(_uppercaseRule, "Một chữ in hoa", uppercase);
        SetRule(_digitRule, "Một chữ số", digit);
        if (_confirmationStatus is not null)
        {
            string confirmation = ConfirmPassword;
            _confirmationStatus.Text = confirmation.Length == 0 ? "" :
                matches ? "✓  Mật khẩu xác nhận trùng khớp" : "Mật khẩu xác nhận chưa khớp";
            _confirmationStatus.ForeColor = matches ? AppTheme.Colors.Success : AppTheme.Colors.Danger;
        }
        if (_step == 3 && _button is not null)
            _button.Enabled = minLength && uppercase && digit && matches;
    }

    private static void SetRule(Label? label, string title, bool passed)
    {
        if (label is null) return;
        label.Text = (passed ? "✓  " : "○  ") + title;
        label.ForeColor = passed ? AppTheme.Colors.Success : AppTheme.Colors.TextSecondary;
    }

    public void SetLoading(bool loading)
    {
        if (_button is not null) _button.Enabled = !loading;
        Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
    }

    private static string Mask(string phone) =>
        phone.Length >= 7 ? phone[..3] + " ••• " + phone[^4..] : phone;

    public void CloseView()
    {
        RequestBackToHost();
    }
}
