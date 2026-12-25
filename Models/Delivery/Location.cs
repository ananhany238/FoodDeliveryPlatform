namespace FoodDeliveryPlatform.Models.Delivery;

public class Location
{
    private readonly double _x;
    private readonly double _y;

    public double X { get => _x; }
    public double Y { get => _y; }

    public Location(double x, double y)
    {
        _x = x;
        _y = y;
    }

    public double DistanceTo(Location other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Location cannot be null.");

        double dx = _x - other._x;
        double dy = _y - other._y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    public override string ToString()
    {
        return $"({_x}, {_y})";
    }
}