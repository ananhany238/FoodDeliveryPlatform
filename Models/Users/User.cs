namespace FoodDeliveryPlatform.Models.Users;

public abstract class User 
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public User(int id, string name, string phone)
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
