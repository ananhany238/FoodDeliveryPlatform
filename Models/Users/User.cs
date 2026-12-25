namespace FoodDeliveryPlatform.Models.Users;

public abstract class User
{
    private int _id;
    private string _name = string.Empty;
    private string _phone = string.Empty;

    public int Id
    {
        get => _id;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("User ID must be greater than zero.", nameof(Id));
            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.", nameof(Name));
            _name = value.Trim();
        }
    }

    public string Phone
    {
        get => _phone;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phone cannot be empty.", nameof(Phone));
            _phone = value.Trim();
        }
    }

    protected User(int id, string name, string phone)
    {
        Id = id;
        Name = name;
        Phone = phone;
    }

    public override string ToString()
    {
        return Id + " - " + Name + " (" + Phone + ")";
    }
}