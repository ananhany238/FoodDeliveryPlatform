namespace FoodDeliveryPlatform.Models.Users;

public abstract class User 
{
    public int Id { get; protected set; }
    public string Name { get; protected set; }
    public string Phone { get; protected set; }

    protected User(int id, string name, string phone)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone is required.");

        Id = id;
        Name = name.Trim();
        Phone = phone.Trim();
    }

    public override string ToString()
    {
        return $"{Id} - {Name} ({Phone})";
    }

}
