namespace FoodDeliveryPlatform.Models.Restaurants;

public class Extra
{
    private int _id;
    private string _name = string.Empty;
    private decimal _price;

    public int Id
    {
        get { return _id; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Extra ID must be greater than zero.", nameof(Id));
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
                throw new ArgumentException("Extra name cannot be empty.", nameof(Name));
            }
            _name = value.Trim();
        }
    }

    public decimal Price
    {
        get { return _price; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Extra price cannot be negative.", nameof(Price));
            }
            _price = value;
        }
    }

    public Extra(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public void UpdatePrice(decimal newPrice)
    {
        Price = newPrice;
    }

    public override string ToString()
    {
        return $"{Name} (+{Price:0.00})";
    }
}