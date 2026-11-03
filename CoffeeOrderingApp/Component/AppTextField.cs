using CoffeeOrderingApp.Utils;
using System.ComponentModel;

namespace CoffeeOrderingApp.Component;

public class AppTextField : UserControl
{
    private Label _label;
    private Panel _inputPanel;
    private TextBox _textBox;

    public AppTextField(
        string label,
        string placeholder = "",
        bool isPassword = false)
    {
        const int inputTop = 28;
        const int inputBottomMargin = 12;

        Size = new Size(
            AppTheme.Sizes.ContentWidth,
            inputTop + AppTheme.Sizes.InputHeight + inputBottomMargin
            );
        BackColor = AppTheme.Colors.Surface;

        _label = new Label
        {
            Text = label,
            Font = AppTheme.Typography.SemiBold(
                AppTheme.Typography.Normal),
            ForeColor = AppTheme.Colors.TextPrimary,

            Location = new Point(0, 0),
            AutoSize = true
        };

        _inputPanel = new Panel
        {
            Location = new Point(0, inputTop),

            Size = new Size(
                Width,
                AppTheme.Sizes.InputHeight
            ),

            BackColor = AppTheme.Colors.Surface,

            BorderStyle = BorderStyle.FixedSingle
        };

        _textBox = new TextBox
        {
            Text = "",

            PlaceholderText = placeholder,

            Font = AppTheme.Typography.Regular(
                AppTheme.Typography.Normal),
            ForeColor = AppTheme.Colors.Primary,
            BackColor = AppTheme.Colors.Surface,

            BorderStyle = BorderStyle.None,

            Location = new Point(10, 0),

            Width = Width - 22,

            UseSystemPasswordChar = isPassword
        };

        _inputPanel.Controls.Add(_textBox);

        Controls.Add(_label);
        Controls.Add(_inputPanel);

        Resize += (s, e) =>
        {
            _inputPanel.Width = Width;

            _textBox.Width = Width - 22;

            CenterTextBox();
        };

        CenterTextBox();
    }

    private void CenterTextBox()
    {
        _textBox.Top =
            (_inputPanel.ClientSize.Height - _textBox.Height) / 2;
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