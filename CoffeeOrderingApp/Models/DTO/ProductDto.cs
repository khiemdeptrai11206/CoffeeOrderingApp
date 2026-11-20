namespace CoffeeOrderingApp.Models.DTO;

public class ProductDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Image { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
}
