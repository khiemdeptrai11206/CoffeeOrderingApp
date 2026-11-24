using CoffeeOrderingApp.Models.DTO;
using PaymentMethod = CoffeeOrderingApp.Utils.Enum.PaymentMethod;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface ICheckoutView
{
    event EventHandler? CheckoutBackRequested;
    event EventHandler? MemberRequested;
    event EventHandler? PaymentRequested;

    string MemberPhone { get; }
    PaymentMethod SelectedPaymentMethod { get; }
    decimal? CashReceived { get; }

    void ShowCheckout(MyActiveOrderDto order);
    void ShowCheckoutMember(string message);
    void ShowPaymentError(string message);
}
