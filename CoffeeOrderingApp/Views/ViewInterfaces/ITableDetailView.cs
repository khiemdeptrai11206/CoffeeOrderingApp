namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface ITableDetailView
{
    void DisplayTableInfo(string tableName, string status, string openTime, string guestCount, string duration);
    
    void BindOrderItems(object dataSource);
    
    void DisplayTotalAmount(string subtotal, string discount, string total);
    
    event EventHandler AddMoreItemClicked;
    event EventHandler CancelItemClicked;
    event EventHandler CheckoutClicked;
    event EventHandler TransferTableClicked;
    event EventHandler MergeTableClicked;
    event EventHandler BackClicked;

    
    void ShowErrorMessage(string message);
    void ShowSuccessMessage(string message);
    void SetLoading(bool isLoading);
}