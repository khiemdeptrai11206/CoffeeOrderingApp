using System.ComponentModel;
using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using static CoffeeOrderingApp.Utils.AppTheme;
using PaymentMethod = CoffeeOrderingApp.Utils.Enum.PaymentMethod;

namespace CoffeeOrderingApp.Views.POS;

public sealed class CheckoutPage : UserControl, ICheckoutView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private TextBox _memberPhone = null!;
    private Label _memberStatus = null!;
    private TextBox _cashInput = null!;
    private Label _change = null!;
    private Label _checkoutTitle = null!;
    private Label _orderCode = null!;
    private Label _orderTables = null!;
    private Label _orderItems = null!;
    private Label _orderSubtotal = null!;
    private Label _orderTotal = null!;
    private TableLayoutPanel _cashPanel = null!;
    private Label _paymentNote = null!;
    private Button[] _methodButtons = null!;
    private static readonly PaymentMethod[] CheckoutMethods =
        [PaymentMethod.Cash, PaymentMethod.Card, PaymentMethod.BankTransfer];
    private PaymentMethod _paymentMethod;
    private decimal _total;

    public event EventHandler? CheckoutBackRequested;
    public event EventHandler? MemberRequested;
    public event EventHandler? PaymentRequested;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string MemberPhone => _memberPhone.Text.Trim();

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PaymentMethod SelectedPaymentMethod => _paymentMethod;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal? CashReceived
    {
        get
        {
            var input = _cashInput.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(input, @"\A(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)\z"))
                return null;
            var digits = input.Replace(".", "");
            return decimal.TryParse(digits, System.Globalization.NumberStyles.None,
                Vietnamese, out var amount) ? amount : null;
        }
    }

    public CheckoutPage()
    {
        InitializeCheckout();
    }

    public void ShowCheckout(MyActiveOrderDto order)
    {
        _total = order.Header.Total;
        _checkoutTitle.Text = $"Thanh toán · {order.Header.Tables}";
        _orderCode.Text = order.Header.Code;
        _orderTables.Text = order.Header.Tables;
        _orderItems.Text = $"{order.Items.Sum(item => item.Quantity)} món";
        _orderSubtotal.Text = _orderTotal.Text = Money(_total);
        _memberPhone.Clear();
        _cashInput.Clear();
        SelectMethod(PaymentMethod.Cash);

    }

    public void ShowCheckoutMember(string message) => _memberStatus.Text = message;

    public void ShowPaymentError(string message) =>
        MessageBox.Show(this, message, "Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void InitializeCheckout()
    {
        var checkoutPanel = new Panel
        {
            Dock = DockStyle.Fill, AutoScroll = true, BackColor = Colors.CreamBg,
            Padding = new Padding(24)
        };

        var layout = Rows(CommandsHeight, 438);
        layout.Dock = DockStyle.Top;
        layout.Height = CommandsHeight + 438;
        layout.MinimumSize = new Size(730, 0);
        checkoutPanel.Controls.Add(layout);

        var heading = Columns(52);
        var back = CheckoutButton("←");
        back.AccessibleName = "Quay lại đơn của tôi";
        back.Margin = new Padding(0, 8, 8, 20);
        back.Click += (_, _) => CheckoutBackRequested?.Invoke(this, EventArgs.Empty);
        heading.Controls.Add(back, 0, 0);
        var headingText = Rows(39, 25);
        _checkoutTitle = CheckoutLabel("", Typography.Display(21));
        headingText.Controls.Add(_checkoutTitle, 0, 0);
        headingText.Controls.Add(CheckoutLabel("Kiểm tra và hoàn tất thanh toán"), 0, 1);
        heading.Controls.Add(headingText, 1, 0);
        layout.Controls.Add(heading, 0, 0);

        var body = Columns(310, fixedLast: true);
        layout.Controls.Add(body, 0, 1);
        var payment = Rows(36, 42, 30, 30, 68, 160);
        StyleCard(payment);
        payment.Margin = new Padding(0, 0, 16, 0);
        body.Controls.Add(payment, 0, 0);

        payment.Controls.Add(CheckoutLabel("Ưu đãi & thành viên", Typography.Display(14)), 0, 0);
        var member = Columns(100, fixedLast: true);
        _memberPhone = new TextBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Font = Typography.Regular(11), PlaceholderText = "Nhập SĐT thành viên",
            AccessibleName = "Số điện thoại thành viên", MaxLength = 20
        };
        _memberStatus = CheckoutLabel("");
        _memberPhone.TextChanged += (_, _) => ShowCheckoutMember("");
        member.Controls.Add(_memberPhone, 0, 0);
        var apply = CheckoutButton("Áp dụng");
        apply.Click += (_, _) => MemberRequested?.Invoke(this, EventArgs.Empty);
        member.Controls.Add(apply, 1, 0);
        payment.Controls.Add(member, 0, 1);
        payment.Controls.Add(_memberStatus, 0, 2);
        payment.Controls.Add(CheckoutLabel("Phương thức thanh toán"), 0, 3);

        var choices = EqualColumns(3);
        _methodButtons = [CheckoutButton("Tiền mặt"), CheckoutButton("Thẻ"), CheckoutButton("Chuyển khoản")];
        for (int i = 0; i < CheckoutMethods.Length; i++)
        {
            PaymentMethod method = CheckoutMethods[i];
            _methodButtons[i].Click += (_, _) => SelectMethod(method);
            choices.Controls.Add(_methodButtons[i], i, 0);
        }
        payment.Controls.Add(choices, 0, 4);

        _cashPanel = Rows(26, 33, 32, 33);
        _cashPanel.BackColor = Colors.TipBackground;
        _cashPanel.BorderStyle = BorderStyle.FixedSingle;
        _cashPanel.Padding = new Padding(12);
        _cashPanel.Controls.Add(CheckoutLabel("Khách đưa"), 0, 0);
        _cashInput = new TextBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right, TextAlign = HorizontalAlignment.Right,
            Font = Typography.SemiBold(12), AccessibleName = "Tiền khách đưa",
            PlaceholderText = "Nhập số tiền", MaxLength = 24
        };
        _cashInput.TextChanged += (_, _) => UpdateChange();
        _cashInput.Leave += (_, _) =>
        {
            if (CashReceived is decimal cash) _cashInput.Text = cash.ToString("N0", Vietnamese);
        };
        _cashPanel.Controls.Add(_cashInput, 0, 1);
        var quick = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        foreach (int amount in new[] { 500_000, 200_000, 100_000 })
        {
            var preset = CheckoutButton(Money(amount));
            preset.Dock = DockStyle.None;
            preset.AutoSize = true;
            preset.Click += (_, _) => _cashInput.Text = amount.ToString("N0", Vietnamese);
            quick.Controls.Add(preset);
        }
        _cashPanel.Controls.Add(quick, 0, 2);
        var changeRow = EqualColumns(2);
        changeRow.Controls.Add(CheckoutLabel("Tiền thừa trả khách"), 0, 0);
        _change = CheckoutLabel("", Typography.SemiBold(12), right: true);
        changeRow.Controls.Add(_change, 1, 0);
        _cashPanel.Controls.Add(changeRow, 0, 3);
        var paymentDetails = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        paymentDetails.Controls.Add(_cashPanel);
        _paymentNote = CheckoutLabel("");
        paymentDetails.Controls.Add(_paymentNote);
        payment.Controls.Add(paymentDetails, 0, 5);

        var summary = Rows(38, 29, 29, 29, 56, 43);
        StyleCard(summary);
        summary.Dock = DockStyle.Top;
        summary.Height = 260;
        summary.Controls.Add(CheckoutLabel("Thông tin thanh toán", Typography.Display(13)), 0, 0);
        _orderCode = AddSummaryLine(summary, 1, CheckoutLabel("Đơn hàng"));
        _orderTables = AddSummaryLine(summary, 2, CheckoutLabel("Bàn"));
        _orderItems = CheckoutLabel("");
        _orderSubtotal = AddSummaryLine(summary, 3, _orderItems);
        _orderTotal = AddSummaryLine(summary, 4, CheckoutLabel("Khách cần trả"), true);

        var finish = CheckoutButton("Hoàn tất thanh toán");
        finish.BackColor = Colors.TealPrimary;
        finish.ForeColor = Color.White;
        finish.Click += (_, _) => PaymentRequested?.Invoke(this, EventArgs.Empty);
        summary.Controls.Add(finish, 0, 5);
        body.Controls.Add(summary, 1, 0);
        Controls.Add(checkoutPanel);
    }

    private const int CommandsHeight = 76;

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    private void SelectMethod(PaymentMethod method)
    {
        _paymentMethod = method;
        _cashPanel.Visible = method == PaymentMethod.Cash;
        _paymentNote.Visible = method != PaymentMethod.Cash;
        _paymentNote.Text = method == PaymentMethod.BankTransfer
            ? "Kiểm tra đã nhận tiền chuyển khoản trước khi xác nhận."
            : "Kiểm tra giao dịch thẻ đã thành công trước khi xác nhận.";
        for (int i = 0; i < _methodButtons.Length; i++)
        {
            bool selected = CheckoutMethods[i] == method;
            _methodButtons[i].BackColor = selected ? Colors.TealLightBg : Colors.SurfacePaper;
            _methodButtons[i].ForeColor = selected ? Colors.TealPrimary : Colors.TextPrimary;
        }
        UpdateChange();
    }

    private void UpdateChange()
    {
        decimal change = Math.Max(0, (CashReceived ?? 0) - _total);
        _change.Text = Money(change);
        _change.ForeColor = Colors.TealPrimary;
    }

    private static Label AddSummaryLine(TableLayoutPanel summary, int index, Label caption, bool isTotal = false)
    {
        var line = EqualColumns(2);
        line.Controls.Add(caption, 0, 0);
        var value = CheckoutLabel("", Typography.SemiBold(isTotal ? 17 : 10), right: true);
        if (isTotal) value.ForeColor = Colors.TealPrimary;
        line.Controls.Add(value, 1, 0);
        summary.Controls.Add(line, 0, index);
        return value;
    }

    private static TableLayoutPanel Rows(params int[] heights)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = heights.Length, Margin = Padding.Empty };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in heights) panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        return panel;
    }

    private static TableLayoutPanel Columns(int fixedWidth, bool fixedLast = false)
    {
        var panel = EqualColumns(2);
        panel.ColumnStyles[fixedLast ? 1 : 0] = new ColumnStyle(SizeType.Absolute, fixedWidth);
        return panel;
    }

    private static TableLayoutPanel EqualColumns(int count)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = count, RowCount = 1, Margin = Padding.Empty };
        for (int i = 0; i < count; i++) panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / count));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return panel;
    }

    private static void StyleCard(TableLayoutPanel panel)
    {
        panel.Padding = new Padding(16);
        panel.BackColor = Colors.SurfacePaper;
        panel.BorderStyle = BorderStyle.FixedSingle;
    }

    private static Label CheckoutLabel(string text, Font? font = null, bool right = false) => new()
    {
        Text = text, Dock = DockStyle.Fill, AutoEllipsis = true, ForeColor = Colors.TextPrimary,
        TextAlign = right ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
        Font = font ?? Typography.Regular(10)
    };

    private static Button CheckoutButton(string text)
    {
        var button = new Button
        {
            Text = text, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
            BackColor = Colors.SurfacePaper, ForeColor = Colors.TextPrimary, Font = Typography.SemiBold(10)
        };
        button.FlatAppearance.BorderColor = Colors.InkBorder;
        return button;
    }
}
