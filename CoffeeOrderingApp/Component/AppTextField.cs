using CoffeeOrderingApp.Utils;
using System.Drawing.Drawing2D;

namespace CoffeeOrderingApp.Component;

public class AppTextField : UserControl
{
    public event EventHandler? ValueChanged;
    private readonly Label _label;
    private readonly Panel _inputPanel;
    private readonly TextBox _textBox;
    private bool _isFocused;

    public AppTextField(
        string label,
        string placeholder = "",
        bool isPassword = false)
    {
        const int labelHeight = 24;
        const int labelInputGap = 10;
        int inputHeight = AppTheme.Sizes.InputHeight;

        Size = new Size(
            AppTheme.Sizes.ContentWidth,
            labelHeight + labelInputGap + inputHeight
        );
        BackColor = AppTheme.Colors.Surface;

        _label = new Label
        {
            Text = label,
            Font = AppTheme.Typography.SemiBold(AppTheme.Typography.Normal),
            ForeColor = AppTheme.Colors.TextPrimary,
            Location = new Point(0, 0),
            AutoSize = true
        };

        _inputPanel = new Panel
        {
            Location = new Point(0, labelHeight + labelInputGap),
            Size = new Size(Width, inputHeight),
            BackColor = AppTheme.Colors.Surface,
            BorderStyle = BorderStyle.None,
            Cursor = Cursors.IBeam
        };

        // Vẽ đường viền tinh tế, đổi màu khi focus
        _inputPanel.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color borderColor = _isFocused ? AppTheme.Colors.Primary : AppTheme.Colors.Border;
            float borderWidth = _isFocused ? 1.5f : 1f;

            using var pen = new Pen(borderColor, borderWidth);
            e.Graphics.DrawRectangle(pen, 0, 0, _inputPanel.Width - 1, _inputPanel.Height - 1);
        };

        const int hPadding = 20;
        _textBox = new TextBox
        {
            Text = "",
            PlaceholderText = placeholder,
            Font = AppTheme.Typography.Regular(10.5f),
            ForeColor = AppTheme.Colors.TextPrimary,
            BackColor = AppTheme.Colors.Surface,
            BorderStyle = BorderStyle.None,
            Location = new Point(hPadding, 0),
            Width = Width - (hPadding * 2),
            UseSystemPasswordChar = isPassword
        };

        _textBox.TextChanged += (s, e) => ValueChanged?.Invoke(this, EventArgs.Empty);

        _inputPanel.Click += (s, e) => _textBox.Focus();

        _textBox.GotFocus += (s, e) =>
        {
            _isFocused = true;
            _inputPanel.Invalidate();
        };

        _textBox.LostFocus += (s, e) =>
        {
            _isFocused = false;
            _inputPanel.Invalidate();
        };

        _inputPanel.Controls.Add(_textBox);
        Controls.Add(_label);
        Controls.Add(_inputPanel);

        CenterTextBox();

        Resize += (s, e) =>
        {
            _inputPanel.Width = Width;
            _textBox.Width = Math.Max(10, Width - (hPadding * 2));
            CenterTextBox();
        };
    }

    private void CenterTextBox()
    {
        _textBox.Top = (_inputPanel.ClientSize.Height - _textBox.Height) / 2;
    }

    public void Clear()
    {
        _textBox.Clear();
    }

    public void FocusInput()
    {
        _textBox.Focus();
    }

    public string GetValue()
    {
        return _textBox.Text;
    }

    public void SetValue(string value)
    {
        _textBox.Text = value;
    }

    public void SetPasswordMode(bool isPassword)
    {
        _textBox.UseSystemPasswordChar = isPassword;
    }
}
