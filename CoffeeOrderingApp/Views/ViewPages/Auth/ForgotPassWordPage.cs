using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Utils;
using System.Drawing.Drawing2D;

namespace CoffeeOrderingApp;

public partial class ForgotPassWordPage : Form, IForgotPasswordView
{
    private readonly Panel _content = new() { Size = new Size(520, 610), BackColor = Color.White };
    private AppTextField? _phoneField;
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
    public string NewPassword => _newPasswordField?.GetValue() ?? "";
    public string ConfirmPassword => _confirmPasswordField?.GetValue() ?? "";
    public event EventHandler? CheckAccountClicked;
    public event EventHandler? PasswordChanged;
    public event EventHandler? ResetPasswordClicked;

    public ForgotPassWordPage()
    {
        InitializeComponent();
        Text = "CoffeeOrderingApp - Quên mật khẩu";
        WindowState = FormWindowState.Maximized;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = AppTheme.Colors.Surface;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);
        layout.Controls.Add(new AppBrandPanel(), 0, 0);
        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        layout.Controls.Add(right, 1, 0);
        right.Controls.Add(_content);
        right.Resize += (_, _) => _content.Location = new Point(
            Math.Max(0, (right.ClientSize.Width - _content.Width) / 2),
            Math.Max(0, (right.ClientSize.Height - _content.Height) / 2));
        ShowStep(1);
    }

    public void ShowStep(int step)
    {
        if (step is < 1 or > 3) return;
        if (_phoneField is not null) _phone = _phoneField.GetValue().Trim();
        _step = step;
        _phoneField = null;
        _newPasswordField = null;
        _confirmPasswordField = null;
        _lengthRule = null;
        _uppercaseRule = null;
        _digitRule = null;
        _confirmationStatus = null;
        _button = null;
        _content.Controls.Clear();
        string[] titles = { "Quên mật khẩu?", "Nhập mã xác thực", "Tạo mật khẩu mới" };
        string[] descriptions = {
            "Đừng lo, tụi mình sẽ giúp bạn lấy lại tài khoản",
            "Nhập mã xác thực do quản trị viên quầy cấp",
            "Chọn một mật khẩu an toàn và dễ nhớ với bạn"
        };
        AddLabel(titles[step - 1], 0, 10, 520, 48, 27, AppTheme.Colors.TextPrimary, true);
        AddLabel(descriptions[step - 1], 0, 62, 520, 27, 10, AppTheme.Colors.TextSecondary);
        _content.Controls.Add(new Steps(step) { Location = new Point(0, 112), Size = new Size(520, 65) });

        if (step == 1) BuildPhone();
        else if (step == 2) BuildCode();
        else BuildPassword();

        var back = new LinkLabel {
            Text = step == 1 ? "← Quay lại đăng nhập" : "← Quay lại bước trước",
            LinkColor = AppTheme.Colors.Primary, AutoSize = true,
            Font = AppTheme.Typography.Regular(10), Location = new Point(0, 560)
        };
        back.LinkClicked += (_, _) => { if (_step == 1) Close(); else ShowStep(_step - 1); };
        _content.Controls.Add(back);
    }

    private void BuildPhone()
    {
        var notice = new Panel {
            Location = new Point(0, 197), Size = new Size(520, 78),
            BackColor = AppTheme.Colors.PrimaryLight
        };
        notice.Controls.Add(new Label {
            Text = "☎", Font = AppTheme.Typography.SemiBold(18),
            ForeColor = AppTheme.Colors.Primary, BackColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter, Location = new Point(14, 15), Size = new Size(48, 48)
        });
        notice.Controls.Add(new Label {
            Text = "Xác minh số điện thoại", Font = AppTheme.Typography.SemiBold(10),
            ForeColor = AppTheme.Colors.PrimaryDark, Location = new Point(78, 13), Size = new Size(420, 25)
        });
        notice.Controls.Add(new Label {
            Text = "Nhập số điện thoại đã đăng ký để tìm tài khoản của bạn.",
            Font = AppTheme.Typography.Regular(9), ForeColor = AppTheme.Colors.TextSecondary,
            Location = new Point(78, 40), Size = new Size(430, 28)
        });
        _content.Controls.Add(notice);
        _phoneField = new AppTextField("Số điện thoại", "Ví dụ: 090 123 4567") {
            Location = new Point(0, 303)
        };
        _phoneField.SetValue(_phone);
        _content.Controls.Add(_phoneField);
        AddButton("TIẾP TỤC  →", 414, (_, _) => CheckAccountClicked?.Invoke(this, EventArgs.Empty));
        AddLabel("Không còn sử dụng số điện thoại này? Liên hệ hỗ trợ tại quầy",
            0, 484, 520, 27, 9, AppTheme.Colors.TextSecondary, center: true);
    }

    private void BuildCode()
    {
        var banner = new Panel {
            Location = new Point(0, 197), Size = new Size(520, 57),
            BackColor = Color.FromArgb(234, 247, 237)
        };
        banner.Controls.Add(new Label {
            Text = $"✓  Đã tìm thấy tài khoản {Mask(_phone)}. Liên hệ quầy để nhận mã.",
            ForeColor = AppTheme.Colors.Success, Font = AppTheme.Typography.SemiBold(9),
            TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 12, 0)
        });
        _content.Controls.Add(banner);
        AddLabel("Mã xác thực gồm 6 chữ số", 0, 273, 520, 25, 9,
            AppTheme.Colors.TextSecondary, center: true);
        var boxes = new TextBox[6];
        for (int i = 0; i < 6; i++)
        {
            int index = i;
            var box = new TextBox {
                MaxLength = 1, TextAlign = HorizontalAlignment.Center,
                Font = AppTheme.Typography.SemiBold(20), BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(i * 88, 310), Size = new Size(78, 55)
            };
            box.TextChanged += (_, _) => {
                if (box.Text.Length == 1 && index < 5) boxes[index + 1].Focus();
            };
            boxes[i] = box;
            _content.Controls.Add(box);
        }
        AddLabel("Mã được cấp tại quầy chỉ dùng một lần", 0, 382, 520, 25,
            9, AppTheme.Colors.TextSecondary, center: true);
        AddButton("XÁC NHẬN MÃ  →", 429, (_, _) => ShowStep(3));
    }

    private void BuildPassword()
    {
        _newPasswordField = new AppTextField("Mật khẩu mới", "Nhập mật khẩu mới", true) {
            Location = new Point(0, 198)
        };
        _confirmPasswordField = new AppTextField("Xác nhận mật khẩu", "Nhập lại mật khẩu mới", true) {
            Location = new Point(0, 294)
        };
        _newPasswordField.ValueChanged += (_, _) => PasswordChanged?.Invoke(this, EventArgs.Empty);
        _confirmPasswordField.ValueChanged += (_, _) => PasswordChanged?.Invoke(this, EventArgs.Empty);
        _content.Controls.Add(_newPasswordField);
        _content.Controls.Add(_confirmPasswordField);
        var tips = new Panel {
            Location = new Point(0, 393), Size = new Size(520, 78),
            BackColor = AppTheme.Colors.Background
        };
        tips.Controls.Add(new Label {
            Text = "Mật khẩu cần có:", Font = AppTheme.Typography.SemiBold(9),
            ForeColor = AppTheme.Colors.TextPrimary,
            Location = new Point(14, 6), Size = new Size(490, 20)
        });
        _lengthRule = CreateRule("Ít nhất 8 ký tự", 14, 29);
        _uppercaseRule = CreateRule("Một chữ in hoa", 265, 29);
        _digitRule = CreateRule("Một chữ số", 14, 53);
        tips.Controls.Add(_lengthRule);
        tips.Controls.Add(_uppercaseRule);
        tips.Controls.Add(_digitRule);
        _content.Controls.Add(tips);
        _confirmationStatus = new Label {
            Text = "", Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.Danger,
            Location = new Point(0, 475), Size = new Size(520, 25)
        };
        _content.Controls.Add(_confirmationStatus);
        AddButton("ĐẶT LẠI MẬT KHẨU  →", 500,
            (_, _) => ResetPasswordClicked?.Invoke(this, EventArgs.Empty));
        UpdatePasswordRequirements(false, false, false, false);
    }

    private static Label CreateRule(string title, int x, int y) => new() {
        Text = "○  " + title, Font = AppTheme.Typography.Regular(9),
        ForeColor = AppTheme.Colors.TextSecondary,
        Location = new Point(x, y), Size = new Size(235, 22)
    };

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

    private void AddButton(string title, int y, EventHandler handler)
    {
        _button = new AppButton(title) { Location = new Point(0, y) };
        _button.Click += handler;
        _content.Controls.Add(_button);
        AcceptButton = _button;
    }

    private void AddLabel(string text, int x, int y, int width, int height,
        float size, Color color, bool bold = false, bool center = false)
    {
        _content.Controls.Add(new Label {
            Text = text, Font = bold ? AppTheme.Typography.SemiBold(size) : AppTheme.Typography.Regular(size),
            ForeColor = color, TextAlign = center ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft,
            Location = new Point(x, y), Size = new Size(width, height)
        });
    }

    private static string Mask(string phone) =>
        phone.Length >= 7 ? phone[..3] + " ••• " + phone[^4..] : phone;

    public void ShowErrorMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public void ShowSuccessMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public void SetLoading(bool loading)
    {
        if (_button is not null) _button.Enabled = !loading;
        Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
    }

    private void InitializeComponent() { }

    private sealed class Steps : Control
    {
        private readonly int _current;
        public Steps(int current) { _current = current; DoubleBuffered = true; BackColor = Color.White; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int[] xs = { 85, 260, 435 };
            using var line = new Pen(AppTheme.Colors.Border);
            g.DrawLine(line, 103, 20, 417, 20);
            string[] captions = { "Tài khoản", "Xác thực", "Mật khẩu mới" };
            for (int i = 0; i < 3; i++)
            {
                bool selected = i + 1 <= _current;
                var circle = new Rectangle(xs[i] - 17, 3, 34, 34);
                using var brush = new SolidBrush(selected ? AppTheme.Colors.Primary : Color.White);
                g.FillEllipse(brush, circle);
                if (!selected) g.DrawEllipse(line, circle);
                TextRenderer.DrawText(g, i + 1 < _current ? "✓" : (i + 1).ToString(),
                    AppTheme.Typography.SemiBold(10), circle,
                    selected ? Color.White : AppTheme.Colors.TextSecondary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, captions[i], AppTheme.Typography.Regular(9),
                    new Rectangle(xs[i] - 65, 42, 130, 21),
                    i + 1 == _current ? AppTheme.Colors.Primary : AppTheme.Colors.TextSecondary,
                    TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
