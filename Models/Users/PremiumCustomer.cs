namespace FoodDeliveryPlatform.Models.Users;

public class PremiumCustomer : Customer 
{
    public decimal DiscountPercent { get; private set; }

    public PremiumCustomer(int id, string name, string phone, string address, decimal discountPercent)
        : base(id, name, phone, address)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentException("Discount percent must be between 0 and 100.");

        DiscountPercent = discountPercent;
    }

    public decimal CalculateDiscountAmount(decimal amount)
    {
        if (amount <= 0 || DiscountPercent <= 0)
            return 0m;

        return amount * (DiscountPercent / 100m);
    }
}
