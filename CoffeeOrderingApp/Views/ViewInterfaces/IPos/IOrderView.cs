using AppQuanLyQuanCaPhe.Models.Entities;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOrderView
{
    string TableId { get; set; }
    string NoteText { get; set; }
    
    event EventHandler? BackClicked;
    event EventHandler<Category>? CategorySelected;
    event EventHandler<String>? SearchTextChanged;
    event EventHandler<Product>? ProductAdded;
    event EventHandler<OrderDetail>? QuantityIncreased;
    event EventHandler<OrderDetail>? QuantityDecreased;
    event EventHandler? CartCleared;
    event EventHandler? CheckoutClicked;
    
    void SetTableInfo(string tableId, int itemCount);
    void DisplayCategories(List<Category> categories, int seelectCategoryId);
    void DisplayProducts(List<Product> products);
    void DisplayCart(List<OrderDetail> items, decimal subTotal, decimal grandTotal);
    void ShowMessage(string message);
    

}