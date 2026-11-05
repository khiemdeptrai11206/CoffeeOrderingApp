namespace AppQuanLyQuanCaPhe.Models.Entities;

public class Floor
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<DiningTable> Tables { get; set; } = new List<DiningTable>();
}