namespace FoodDeliveryPlatform.Models.Users;

public class PremiumCustomer : Customer 
{
    public double DiscountPercent { get; set; }

    public PremiumCustomer(int id, string name, string phone, string address, double discountPercent)
        : base(id, name, phone, address)
    {
        DiscountPercent = discountPercent;
    }
}
