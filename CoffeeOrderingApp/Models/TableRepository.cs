using System.Drawing;

namespace CoffeeOrderingApp.Models;

public class TableRepository
{
    private readonly List<TableLayoutData> _tables = new()
    {
        new("B01", 2, "round", false, 0, 0, new PointF(158, 178)),
        new("B02", 4, "rect", true, 15, 2, new PointF(312, 325)),
        new("B03", 4, "rect", false, 0, 0, new PointF(148, 482)),
        new("B04", 6, "long", true, 21, 0, new PointF(567, 201)),
        new("B05", 2, "round", false, 0, 0, new PointF(718, 210)),
        new("B06", 4, "rect", false, 0, 0, new PointF(912, 207)),
        new("B07", 4, "rect", true, 30, 0, new PointF(544, 381)),
        new("B08", 8, "long", false, 0, 0, new PointF(744, 394)),
        new("B09", 2, "round", false, 0, 0, new PointF(909, 385)),
        new("B10", 4, "rect", false, 0, 0, new PointF(1165, 187)),
        new("B11", 6, "long", true, 42, 0, new PointF(1183, 332)),
        new("B12", 4, "rect", false, 0, 0, new PointF(1124, 500))
    };

    public IReadOnlyList<TableLayoutData> GetAll()
    {
        return _tables;
    }

    public void UpdateOccupied(string id, int guests)
    {
        int index = _tables.FindIndex(t => t.Id == id);

        if (index < 0)
            return;

        var oldTable = _tables[index];

        _tables[index] = oldTable with
        {
            IsOccupied = true,
            Guests = guests,
            MinutesOccupied = 0
        };
    }
}