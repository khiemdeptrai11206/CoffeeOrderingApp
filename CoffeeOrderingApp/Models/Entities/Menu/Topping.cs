using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe.Models.Entities;

public class Topping
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public string Unit { get; set; } = "Phần";

    [Precision(18, 2)]
    public decimal PurchasePrice { get; set; }

    public int Stock { get; set; }
    public int MinimumStock { get; set; }

    public bool IsAvailable { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<ProductTopping> ProductToppings { get; set; } = new List<ProductTopping>();
    public ICollection<OrderDetailTopping> OrderDetailToppings { get; set; } = new List<OrderDetailTopping>();
}