namespace FoodDeliveryPlatform.Models.Delivery;

public class Location 
{
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string? Address { get; private set; }

    public Location(double latitude, double longitude, string? address = null)
    {
        Latitude = latitude;
        Longitude = longitude;
        Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
    }

    public double DistanceTo(Location other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other), "Target location cannot be null.");

        double deltaLat = Latitude - other.Latitude;
        double deltaLon = Longitude - other.Longitude;
        return Math.Sqrt(deltaLat * deltaLat + deltaLon * deltaLon);
    }

    public void Update(double latitude, double longitude, string? address = null)
    {
        Latitude = latitude;
        Longitude = longitude;

        if (address != null)
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim();
    }

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Address)
            ? $"({Latitude}, {Longitude})"
            : $"{Address} ({Latitude}, {Longitude})";
    }
}
