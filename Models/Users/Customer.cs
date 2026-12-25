using FoodDeliveryPlatform.Models.Delivery;
namespace FoodDeliveryPlatform.Models.Users;

public class Customer : User 
{
    public string Address { get; private set; }
    public Location? Location { get; private set; }

    public Customer(int id, string name, string phone, string address)
        : base(id, name, phone)
    {
        Address = string.IsNullOrWhiteSpace(address) ? string.Empty : address.Trim();
    }

    public void UpdateAddress(string newAddress)
    {
        if (string.IsNullOrWhiteSpace(newAddress))
            throw new ArgumentException("Address cannot be empty.");

        Address = newAddress.Trim();
    }
    public void UpdateLocation(double latitude, double longitude)
    {
        Location = new Location(latitude, longitude, Address);
    }
}
