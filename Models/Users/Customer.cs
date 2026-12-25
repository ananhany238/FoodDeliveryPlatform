namespace FoodDeliveryPlatform.Models.Users;

public class Customer : User 
{
    public string Address { get; set; } = string.Empty;

    public Customer(int id, string name, string phone, string address)
        : base(id, name, phone)
    {
        Address = address;
    }
}
