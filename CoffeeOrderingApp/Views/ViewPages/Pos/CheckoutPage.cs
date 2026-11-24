using System.ComponentModel;
using System.Globalization;
using AppQuanLyQuanCaPhe.Views.ViewInterfaces;
using CoffeeOrderingApp.Models.DTO;
using static CoffeeOrderingApp.Utils.AppTheme;
using PaymentMethod = CoffeeOrderingApp.Utils.Enum.PaymentMethod;

namespace CoffeeOrderingApp.Views.POS;

public sealed partial class CheckoutPage : UserControl, ICheckoutView
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly (PaymentMethod Method, string Title, string Description)[] CheckoutMethods =
    [
        (PaymentMethod.Cash, "Tiền mặt", "Thanh toán tiền mặt trực tiếp tại bàn hoặc tại quầy"),
        (PaymentMethod.Card, "Thẻ ngân hàng", "Thanh toán qua thẻ ATM / Visa / Mastercard"),
        (PaymentMethod.BankTransfer, "Chuyển khoản", "Chuyển khoản ngân hàng hoặc quét mã VietQR")
    ];

    private PaymentMethod _paymentMethod;
    private decimal _total;

    public event EventHandler? CheckoutBackRequested;
    public event EventHandler? MemberRequested { add { } remove { } }
    public event EventHandler? PaymentRequested;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string MemberPhone => string.Empty;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PaymentMethod SelectedPaymentMethod => _paymentMethod;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal? CashReceived => _paymentMethod == PaymentMethod.Cash ? _total : null;

    public CheckoutPage()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        _backButton.Click += (_, _) => CheckoutBackRequested?.Invoke(this, EventArgs.Empty);

        for (int i = 0; i < CheckoutMethods.Length; i++)
        {
            PaymentMethod method = CheckoutMethods[i].Method;
            _methodButtons[i].Click += (_, _) => SelectMethod(method);
        }

        _finishButton.Click += (_, _) => PaymentRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ShowCheckout(MyActiveOrderDto order)
    {
        _total = order.Header.Total;
        _checkoutTitle.Text = $"Thanh toán · {order.Header.Tables}";
        _orderCode.Text = order.Header.Code;
        _orderTables.Text = order.Header.Tables;
        _orderItems.Text = $"Tạm tính ({order.Items.Sum(item => item.Quantity)} món)";
        _orderSubtotal.Text = _orderTotal.Text = Money(_total);

        _itemsGrid.Rows.Clear();
        foreach (var item in order.Items)
        {
            _itemsGrid.Rows.Add($"{item.Name} ×{item.Quantity}", Money(item.Total));
        }
        _itemsGrid.ClearSelection();

        SelectMethod(PaymentMethod.Cash);
    }

    public void ShowCheckoutMember(string message)
    {
        // Flow khách hàng tự thanh toán không yêu cầu nhập SĐT thành viên.
    }

    public void ShowPaymentError(string message) =>
        MessageBox.Show(this, message, "Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static string Money(decimal value) => value.ToString("N0", Vietnamese) + "đ";

    private void SelectMethod(PaymentMethod method)
    {
        _paymentMethod = method;

        for (int i = 0; i < _methodButtons.Length; i++)
        {
            var (itemMethod, title, description) = CheckoutMethods[i];
            bool selected = itemMethod == method;
            string prefix = selected ? "\u2713  " : "○  ";

            _methodButtons[i].Text = $"{prefix}{title}   —   {description}";
            _methodButtons[i].BackColor = selected ? Colors.TealLightBg : Colors.SurfacePaper;
            _methodButtons[i].ForeColor = selected ? Colors.TealPrimary : Colors.TextPrimary;
            _methodButtons[i].FlatAppearance.BorderColor = selected ? Colors.TealPrimary : Colors.InkBorder;
            _methodButtons[i].FlatAppearance.BorderSize = selected ? 2 : 1;
        }

        (_orderSelectedMethod.Text, _paymentNoteTitle.Text, _paymentNote.Text) = method switch
        {
            PaymentMethod.Card => (
                "Thẻ ngân hàng",
                "Thanh toán bằng Thẻ ngân hàng",
                "Bấm \"Hoàn tất thanh toán\" ở khung bên phải để xác nhận thanh toán đơn hàng bằng Thẻ."
            ),
            PaymentMethod.BankTransfer => (
                "Chuyển khoản",
                "Thanh toán bằng Chuyển khoản",
                "Bấm \"Hoàn tất thanh toán\" ở khung bên phải để xác nhận thanh toán đơn hàng qua Chuyển khoản."
            ),
            _ => (
                "Tiền mặt",
                "Thanh toán bằng Tiền mặt",
                "Bấm \"Hoàn tất thanh toán\" ở khung bên phải để xác nhận thanh toán đơn hàng bằng Tiền mặt."
            )
        };
    }
}
