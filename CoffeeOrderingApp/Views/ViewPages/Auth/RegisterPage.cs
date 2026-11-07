using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Component;
using CoffeeOrderingApp.Utils;
using System.Drawing.Drawing2D;

namespace CoffeeOrderingApp;

public partial class RegisterPage : Form, IRegisterView
{
    private readonly RegisterInput _nameField;
    private readonly RegisterInput _phoneField;
    private readonly RegisterInput _passwordField;
    private readonly CheckBox _offersCheckBox;

    public string FullName => _nameField.Value;
    public string Phone => _phoneField.Value;
    public string Password => _passwordField.Value;
    public bool ReceiveOffers => _offersCheckBox.Checked;
    public event EventHandler? RegisterClicked;

    public RegisterPage()
    {
        InitializeComponent();
        Text = "CoffeeOrderingApp - Đăng ký thành viên";
        WindowState = FormWindowState.Maximized;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = AppTheme.Colors.Surface;
        Font = AppTheme.Typography.Regular(10);

        var layout = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
            Margin = Padding.Empty, Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);
        layout.Controls.Add(new AppBrandPanel(), 0, 0);

        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        layout.Controls.Add(right, 1, 0);
        var content = new Panel {
            Size = new Size(AppTheme.Sizes.ContentWidth, 610),
            BackColor = Color.White
        };
        right.Controls.Add(content);
        right.Resize += (_, _) => content.Location = new Point(
            Math.Max(0, (right.ClientSize.Width - content.Width) / 2),
            Math.Max(0, (right.ClientSize.Height - content.Height) / 2));

        content.Controls.Add(new Label {
            Text = "Tạo tài khoản",
            Font = AppTheme.Typography.SemiBold(27),
            ForeColor = AppTheme.Colors.TextPrimary,
            Location = new Point(0, 0), Size = new Size(520, 48)
        });
        content.Controls.Add(new Label {
            Text = "Đăng ký thành viên chỉ trong một phút",
            Font = AppTheme.Typography.Regular(10),
            ForeColor = AppTheme.Colors.TextSecondary,
            Location = new Point(0, 53), Size = new Size(520, 27)
        });

        _nameField = new RegisterInput("Họ và tên", "Ví dụ: Nguyễn Văn An", "\uE77B") {
            Location = new Point(0, 102)
        };
        _phoneField = new RegisterInput("Số điện thoại", "Nhập số điện thoại", "\uE717") {
            Location = new Point(0, 202)
        };
        _passwordField = new RegisterInput("Mật khẩu", "Tối thiểu 8 ký tự", "\uE72E", true) {
            Location = new Point(0, 302)
        };
        content.Controls.Add(_nameField);
        content.Controls.Add(_phoneField);
        content.Controls.Add(_passwordField);

        _offersCheckBox = new CheckBox {
            Text = "Tôi đồng ý nhận thông tin ưu đãi từ CoffeeOrderingApp",
            Font = AppTheme.Typography.Regular(9),
            ForeColor = AppTheme.Colors.TextSecondary,
            AutoSize = true, Checked = true, Cursor = Cursors.Hand,
            Location = new Point(0, 412)
        };
        content.Controls.Add(_offersCheckBox);

        var registerButton = new AppButton("TẠO TÀI KHOẢN  →") {
            Location = new Point(0, 456)
        };
        registerButton.Click += (_, _) => RegisterClicked?.Invoke(this, EventArgs.Empty);
        content.Controls.Add(registerButton);
        AcceptButton = registerButton;

        var backLink = new LinkLabel {
            Text = "Đã có tài khoản? Đăng nhập ngay",
            Font = AppTheme.Typography.Regular(9),
            LinkColor = AppTheme.Colors.Primary,
            AutoSize = true, Location = new Point(0, 543)
        };
        backLink.LinkClicked += (_, _) => Close();
        content.Controls.Add(backLink);
    }

    public void ShowMessage(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK,
            MessageBoxIcon.Information);

    private void InitializeComponent() { }

    private sealed class RegisterInput : UserControl
    {
        private readonly TextBox _input;
        public string Value => _input.Text;

        public RegisterInput(string label, string placeholder, string icon, bool password = false)
        {
            Size = new Size(AppTheme.Sizes.ContentWidth, 84);
            BackColor = Color.White;
            Controls.Add(new Label {
                Text = label, Font = AppTheme.Typography.SemiBold(10),
                ForeColor = AppTheme.Colors.TextPrimary,
                Location = new Point(0, 0), Size = new Size(520, 22)
            });
            var border = new Panel {
                Location = new Point(0, 27), Size = new Size(520, 56),
                BackColor = Color.White
            };
            border.Paint += (_, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = new Pen(AppTheme.Colors.Border);
                using var path = new GraphicsPath();
                var rect = new Rectangle(0, 0, border.Width - 1, border.Height - 1);
                const int radius = 10;
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2,
                    radius * 2, radius * 2, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();
                e.Graphics.DrawPath(pen, path);
            };
            border.Controls.Add(new Label {
                Text = icon, Font = new Font("Segoe MDL2 Assets", 14),
                ForeColor = AppTheme.Colors.TextSecondary,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(12, 8), Size = new Size(32, 40)
            });
            _input = new TextBox {
                BorderStyle = BorderStyle.None,
                PlaceholderText = placeholder,
                UseSystemPasswordChar = password,
                Font = AppTheme.Typography.Regular(11),
                ForeColor = AppTheme.Colors.TextPrimary,
                BackColor = Color.White,
                Location = new Point(54, 17),
                Width = 445
            };
            border.Controls.Add(_input);
            border.Click += (_, _) => _input.Focus();
            Controls.Add(border);
        }
    }
}
