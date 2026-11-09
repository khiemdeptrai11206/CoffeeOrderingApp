using AppQuanLyQuanCaPhe.Models.Entities;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOederView
{
    string tableId { get; set; }
    string noteText { get; set; }
    
    event EventHandler? BackClicked;
    event EventHandler<Category>? CategorySelected;
    event EventHandler<String>? SearchTextChanged;
    event EventHandler<Product>? ProductAdded;
    event EventHandler<OrderDetail>? QuantityIncreased;
    event EventHandler<OrderDetail>? QuantityDecreased;
    event EventHandler? CartCleared;
    event EventHandler? CheckoutClicked;
    
    void SetTableInfo(string tableId, int itemCount);
    void DislayCategories(List<Category> categories, int seelectCategoryId);
    void DislayProducts(List<Product> products);
    void DislayCart(List<OrderDetail> items, decimal subTotal, decimal grandTotal);
    void ShowMessage(string message);
    

}