using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = null!;

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public string Unit { get; set; } = "Ly";

    [Precision(18, 2)]
    public decimal PurchasePrice { get; set; }

    public int Stock { get; set; }
    public int MinimumStock { get; set; }

    public string? Image { get; set; }
    public string? Description { get; set; }
    public bool IsAvailable { get; set; }
    public int Point { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Category Category { get; set; } = null!;
    public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
    public ICollection<ProductTopping> ProductToppings { get; set; } = new List<ProductTopping>();
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}