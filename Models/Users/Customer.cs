using System.Text.Json.Serialization;

namespace FoodDeliveryPlatform.Models.Users;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(PremiumCustomer), "premium")]
public class Customer : User
{
    private string _address = string.Empty;

    public string Address
    {
        get => _address;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Address cannot be empty.", nameof(Address));
            _address = value.Trim();
        }
    }

    public Customer(int id, string name, string phone, string address)
        : base(id, name, phone)
    {
        Address = address;
    }

    public virtual decimal ApplyDeliveryDiscount(decimal deliveryFee)
    {
        return deliveryFee;
    }
}