using CoffeeOrderingApp.Models.DTO;

namespace CoffeeOrderingApp.Views.ViewInterfaces;

public interface IOrderView
{
    string TableId { get; set; }
    string NoteText { get; set; }
    
    event EventHandler? BackClicked;
    event EventHandler<CategoryDto>? CategorySelected;
    event EventHandler<string>? SearchTextChanged;
    event EventHandler<ProductDto>? ProductAdded;
    event EventHandler<CartItemDto>? QuantityIncreased;
    event EventHandler<CartItemDto>? QuantityDecreased;
    event EventHandler? CartCleared;
    event EventHandler? CheckoutClicked;
    
    void SetTableInfo(string tableId, int itemCount);
    void DisplayCategories(List<CategoryDto> categories, int selectedCategoryId);
    void DisplayProducts(List<ProductDto> products);
    void DisplayCart(List<CartItemDto> items, decimal subTotal, decimal grandTotal);
    void ShowMessage(string message);
}
