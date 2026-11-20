using CoffeeOrderingApp.Models.DTO;

namespace AppQuanLyQuanCaPhe.Views.ViewInterfaces;

public interface IMyOrdersView
{
    MyOrdersPeriod SelectedPeriod { get; }
    string SearchText { get; }
    int? SelectedActiveOrderId { get; }
    event EventHandler? LoadRequested;
    event EventHandler? FilterRequested;
    event EventHandler? ActiveOrderSelected;
    event EventHandler? CheckoutRequested;
    event EventHandler? ViewClosed;
    void SetLoading(bool loading);
    void ShowUserName(string name);
    void ShowOrders(MyOrdersDto data);
    void ShowActiveOrder(MyActiveOrderDto? order);
    void SetActiveOrderVisible(bool visible);
    void ShowMessage(string message);
    void ShowLoadError(string message);
}
