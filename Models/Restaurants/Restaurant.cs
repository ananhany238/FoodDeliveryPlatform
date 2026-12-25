using FoodDeliveryPlatform.Models.Delivery;

namespace FoodDeliveryPlatform.Models.Restaurants;

public class Restaurant
{
    private int _id;
    private string _name = string.Empty;
    private string _address = string.Empty;
    private Menu _menu = new Menu();

    public Location? Location { get; private set; }

    public int Id
    {
        get { return _id; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Restaurant ID must be greater than zero.", nameof(Id));
            }
            _id = value;
        }
    }

    public string Name
    {
        get { return _name; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Restaurant name cannot be empty.", nameof(Name));
            }
            _name = value.Trim();
        }
    }

    public string Address
    {
        get { return _address; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Restaurant address cannot be empty.", nameof(Address));
            }
            _address = value.Trim();
        }
    }

    public Menu Menu
    {
        get { return _menu; }
    }

    public Restaurant(int id, string name, string address)
    {
        Id = id;
        Name = name;
        Address = address;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public void UpdateAddress(string newAddress)
    {
        Address = newAddress;
    }


    public void UpdateLocation(double latitude, double longitude)
    {
        Location = new Location(latitude, longitude, Address);
    }



    public override string ToString()
    {
        return Id + " - " + Name + " (" + Address + ")";
    }


}