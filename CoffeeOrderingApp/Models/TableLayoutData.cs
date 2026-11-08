using System.Drawing;

namespace CoffeeOrderingApp.Models;

public sealed record TableLayoutData(
    string Id,
    int Seats,
    string Shape,
    bool IsOccupied,
    int MinutesOccupied,
    int Guests,
    PointF Center
);